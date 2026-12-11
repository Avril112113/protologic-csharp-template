# This file is 100% AI generated...


import csv
import math
import re
import time
from collections import deque
from enum import IntEnum
from pathlib import Path

import numpy as np
from foxglove_schemas_protobuf.Color_pb2 import Color
from foxglove_schemas_protobuf.LinePrimitive_pb2 import LinePrimitive
from foxglove_schemas_protobuf.Point3_pb2 import Point3
from foxglove_schemas_protobuf.Pose_pb2 import Pose
from foxglove_schemas_protobuf.Quaternion_pb2 import Quaternion
from foxglove_schemas_protobuf.SceneUpdate_pb2 import SceneUpdate
from foxglove_schemas_protobuf.Vector3_pb2 import Vector3
from google.protobuf.descriptor_pb2 import FileDescriptorSet
from google.protobuf.duration_pb2 import Duration
from google.protobuf.timestamp_pb2 import Timestamp
from mcap.writer import CompressionType, Writer

INPUT_CSV = Path("sim/radar.csv")
OUTPUT_MCAP = Path("sim/radar.mcap")
BASE_SCALE_RATIO = 0.016
TRAIL_FRAMES = 10
FRAME_STRIDE = 2
SHOW_MAIN_RADAR_RAYS = True
SHOW_MISSILE_RADAR_RAYS = True
SHOW_BG_RAYS = True
MISSILE_RAY_NEAREST_ONLY = False

class EntityTypes(IntEnum):
    Unknown = -1
    SpaceBattleShip = 0
    SpaceHulk = 1
    Missile = 2
    NuclearShell = 3
    Explosion = 4
    Asteroid = 5
    VictoryMarker = 6
    FlakShell = 7
    APShell = 8

TYPE_MAP = {
    **{e.name.lower(): int(e) for e in EntityTypes},
    "ship": 0, "battleship": 0, "warship": 0, "cruiser": 0, "destroyer": 0, "frigate": 0,
    "hulk": 1, "wreck": 1, "derelict": 1,
    "torpedo": 2, "rocket": 2,
    "nuke": 3, "nuclearshell": 3,
    "blast": 4,
    "rock": 5, "meteor": 5,
    "victory": 6, "marker": 6,
    "flak": 7,
    "ap": 8, "shell": 8,
}
NO_TRAIL = {EntityTypes.Asteroid, EntityTypes.Explosion, EntityTypes.VictoryMarker}
BACKGROUND_RAYS = {EntityTypes.Asteroid, EntityTypes.SpaceHulk}

def parse_type_col(raw_col: list[str]) -> np.ndarray:
    out = np.full(len(raw_col), -1, dtype=np.int32)
    for i, val in enumerate(raw_col):
        if not val:
            continue
        v = val.strip()
        if not v:
            continue
        try:
            out[i] = int(float(v))
        except ValueError:
            key = re.sub(r"[^a-z0-9]", "", v.rsplit(".", 1)[-1].lower())
            out[i] = TYPE_MAP.get(key, -1)
    return out

def parse_float_col(raw_col: list[str], default: float = np.nan) -> np.ndarray:
    out = np.full(len(raw_col), default, dtype=np.float64)
    for i, val in enumerate(raw_col):
        if val:
            try:
                out[i] = float(val)
            except ValueError:
                pass
    return out

def load_simulation_data():
    with INPUT_CSV.open("r", newline="", encoding="utf-8") as f:
        reader = csv.reader(f)
        headers = next(reader, [])
        if not headers:
            raise ValueError("Empty CSV")
        ts_idx = headers.index("timestamp")
        rows = []
        for r_i, row in enumerate(reader):
            if FRAME_STRIDE > 1 and (r_i % FRAME_STRIDE) != 0:
                continue
            if len(row) > ts_idx and row[ts_idx]:
                try:
                    float(row[ts_idx])
                    rows.append(row)
                except ValueError:
                    pass

    rows.sort(key=lambda r: float(r[ts_idx]))
    n_rows = len(rows)
    cols = [[r[c] if c < len(r) else "" for r in rows] for c in range(len(headers))]
    del rows
    col_map = {h: i for i, h in enumerate(headers)}

    ts_ms = parse_float_col(cols[ts_idx], 0.0)
    if n_rows > 0:
        ts_ms -= ts_ms[0]
    dt_ms = np.append(np.maximum(1.0, np.diff(ts_ms)), 100.0) if n_rows > 1 else np.array([100.0])

    def get_xyz(prefix):
        ix, iy, iz = col_map.get(f"{prefix}/x"), col_map.get(f"{prefix}/y"), col_map.get(f"{prefix}/z")
        if ix is None or iy is None or iz is None:
            return None
        return parse_float_col(cols[ix]), parse_float_col(cols[iy]), parse_float_col(cols[iz])

    def_sig = np.full(n_rows, 0.5)
    def_type = np.full(n_rows, -1, dtype=np.int32)
    contact_obs, inferred_types = {}, {}
    active_mask = np.zeros(n_rows, dtype=bool)
    all_x, all_y, all_z = [], [], []

    for h in headers:
        if (m := re.match(r"^(-?\d+)/(-?\d+)/x$", h)):
            cid_str, vid = m.group(1), m.group(2)
            prefix = f"{cid_str}/{vid}"
            xyz = get_xyz(prefix)
            if xyz is None:
                continue
            xa, ya, za = xyz
            v = ~(np.isnan(xa) | np.isnan(ya) | np.isnan(za))
            if np.any(v):
                active_mask |= v
                all_x.append(xa[v]); all_y.append(ya[v]); all_z.append(za[v])

            isig = col_map.get(f"{prefix}/signal_strength")
            sa = np.clip(parse_float_col(cols[isig], 0.5), 0.0, 1.0) if isig is not None else def_sig
            itype = col_map.get(f"{prefix}/type")
            if itype is not None:
                ta = parse_type_col(cols[itype])
                valid_t = ta[ta != -1]
                if len(valid_t) > 0 and cid_str not in inferred_types:
                    inferred_types[cid_str] = int(valid_t[0])
            else:
                ta = def_type

            contact_obs.setdefault(cid_str, []).append((vid, xa, ya, za, sa, ta))

    vids = sorted({m.group(1) for h in headers if (m := re.match(r"^radar/(-?\d+)/x$", h))})
    ship_radars, missile_radars = [], []

    for vid in vids:
        xyz = get_xyz(f"radar/{vid}")
        if xyz is None:
            continue
        xa, ya, za = xyz
        v = ~(np.isnan(xa) | np.isnan(ya) | np.isnan(za))
        if np.any(v):
            all_x.append(xa[v]); all_y.append(ya[v]); all_z.append(za[v])

        itype = col_map.get(f"radar/{vid}/type")
        vtype = int(EntityTypes.SpaceBattleShip)
        if itype is not None:
            parsed = parse_type_col(cols[itype])
            valid = parsed[parsed != -1]
            vtype = int(valid[0]) if len(valid) > 0 else inferred_types.get(vid, vtype)
        elif vid in inferred_types:
            vtype = inferred_types[vid]
        (missile_radars if vtype == EntityTypes.Missile else ship_radars).append((vid, xa, ya, za))

    del cols
    span = max(
        float(np.ptp(np.concatenate(all_x))) if all_x else 1.0,
        float(np.ptp(np.concatenate(all_y))) if all_y else 1.0,
        float(np.ptp(np.concatenate(all_z))) if all_z else 1.0,
        1.0,
    )
    s = span * BASE_SCALE_RATIO
    active_idx = np.flatnonzero(active_mask)
    if len(active_idx) > 0:
        print(
            f"Active t = {ts_ms[active_idx[0]]/1000:.2f}s..{ts_ms[active_idx[-1]]/1000:.2f}s | "
            f"{len(contact_obs)} contacts, {len(ship_radars)} ship radars, {len(missile_radars)} missile radars"
        )
    return ts_ms, dt_ms, s, ship_radars, missile_radars, contact_obs

def main():
    t0 = time.perf_counter()
    ts_ms, dt_ms, s, ship_radars, missile_radars, contact_obs = load_simulation_data()
    n_rows = len(ts_ms)

    shapes = {
        0: ("cubes", Vector3(x=s*2.8, y=s*1.2, z=s*0.9)),       # SpaceBattleShip
        1: ("cubes", Vector3(x=s*3.6, y=s*3.6, z=s*2.6)),       # SpaceHulk
        2: ("cylinders", Vector3(x=s*0.50, y=s*0.50, z=s*0.80)),# Missile
        3: ("cylinders", Vector3(x=s*0.85, y=s*0.85, z=s*1.2)), # NuclearShell
        4: ("spheres", Vector3(x=s*2.8, y=s*2.8, z=s*2.8)),     # Explosion
        5: ("spheres", Vector3(x=s*0.9, y=s*0.9, z=s*0.9)),     # Asteroid
        6: ("cylinders", Vector3(x=s*0.55, y=s*0.55, z=s*3.6)), # VictoryMarker
        7: ("cubes", Vector3(x=s*0.55, y=s*0.55, z=s*0.55)),    # FlakShell
        8: ("cylinders", Vector3(x=s*0.45, y=s*0.45, z=s*0.9)), # APShell
    }
    def_shape = ("cubes", Vector3(x=s*1.6, y=s*1.1, z=s*0.8))
    dim_radar = Vector3(x=s*2.2, y=s*1.6, z=s*1.1)
    dim_mradar = Vector3(x=s*0.55, y=s*0.55, z=s*0.85)
    dim_ghost = Vector3(x=s*1.5, y=s*1.5, z=s*1.5)

    c_radar = Color(r=0.1, g=0.85, b=1.0, a=1.0)
    c_mray = Color(r=0.15, g=0.95, b=1.0, a=0.75)
    c_bg_ray = Color(r=0.50, g=0.55, b=0.60, a=0.28)
    c_mradar = Color(r=1.0, g=0.65, b=0.05, a=1.0)
    c_sray = Color(r=1.0, g=0.65, b=0.05, a=0.80)
    c_ghost = Color(r=1.0, g=0.9, b=0.2, a=0.35)
    c_solid = [Color(r=1.0 - i/20.0, g=i/20.0, b=0.15, a=1.0) for i in range(21)]
    c_alpha = [Color(r=1.0 - i/20.0, g=i/20.0, b=0.15, a=0.45) for i in range(21)]
    c_trail = [Color(r=1.0 - i/20.0, g=i/20.0, b=0.15, a=0.65) for i in range(21)]

    s_trails = {vid: deque(maxlen=TRAIL_FRAMES) for vid, *_ in ship_radars}
    m_trails = {vid: deque(maxlen=TRAIL_FRAMES) for vid, *_ in missile_radars}
    trails = {cid_str: deque(maxlen=TRAIL_FRAMES) for cid_str in contact_obs}
    last_seen = {}
    GHOST_PERSIST_MS = 4000.0
    isnan = math.isnan
    LINE_LIST = LinePrimitive.LINE_LIST
    LINE_STRIP = LinePrimitive.LINE_STRIP
    unit_q = Quaternion(x=0.0, y=0.0, z=0.0, w=1.0)
    identity_pose = Pose(orientation=unit_q)

    with OUTPUT_MCAP.open("wb") as f:
        writer = Writer(f, compression=CompressionType.LZ4)
        writer.start()
        fds = FileDescriptorSet()
        SceneUpdate.DESCRIPTOR.file.CopyToProto(fds.file.add())
        sid = writer.register_schema(name="foxglove.SceneUpdate", encoding="protobuf", data=fds.SerializeToString())
        cid = writer.register_channel(schema_id=sid, topic="/entities_3d", message_encoding="protobuf")

        max_t_ns = round(float(ts_ms[-1]) * 1_000_000.0) if n_rows > 0 else 0
        scene = SceneUpdate()

        def add_batched_lines(ent_id, pts, color, thickness, ts, life):
            if pts:
                ent = scene.entities.add(timestamp=ts, frame_id="world", id=ent_id, lifetime=life)
                ent.lines.add(type=LINE_LIST, pose=identity_pose, thickness=thickness, scale_invariant=False, color=color, points=pts)

        for idx in range(n_rows):
            cur_ms = float(ts_ms[idx])
            t_ns = round(cur_ms * 1_000_000_000.0)
            ts = Timestamp(seconds=t_ns // 1_000_000_000, nanos=t_ns % 1_000_000_000)
            d_ns = max(0, min(max(500_000_000, round(dt_ms[idx] * 2_000_000.0)), max_t_ns - t_ns))
            life = Duration(seconds=d_ns // 1_000_000_000, nanos=d_ns % 1_000_000_000)
            scene.ClearField("entities")

            ship_pts, msl_pts, bg_pts = [], [], []
            active_ships, active_missiles = {}, {}

            for vid, rxa, rya, rza in ship_radars:
                rx, ry, rz = float(rxa[idx]), float(rya[idx]), float(rza[idx])
                if isnan(rx) or isnan(ry) or isnan(rz):
                    s_trails[vid].clear()
                    continue
                active_ships[vid] = Point3(x=rx, y=ry, z=rz)
                ent = scene.entities.add(timestamp=ts, frame_id="world", id=f"r_ship_{vid}", lifetime=life)
                ent.cubes.add(pose=Pose(position=Vector3(x=rx, y=ry, z=rz), orientation=unit_q), size=dim_radar, color=c_radar)
                if TRAIL_FRAMES > 0:
                    sh = s_trails[vid]
                    sh.append(Point3(x=rx, y=ry, z=rz))
                    if len(sh) > 1:
                        ent.lines.add(type=LINE_STRIP, pose=identity_pose, thickness=s*0.16, color=c_mray, points=list(sh))

            for vid, mxa, mya, mza in missile_radars:
                mx, my, mz = float(mxa[idx]), float(mya[idx]), float(mza[idx])
                if isnan(mx) or isnan(my) or isnan(mz):
                    m_trails[vid].clear()
                    continue
                active_missiles[vid] = (mx, my, mz, Point3(x=mx, y=my, z=mz))
                ent = scene.entities.add(timestamp=ts, frame_id="world", id=f"r_msl_{vid}", lifetime=life)
                ent.cylinders.add(pose=Pose(position=Vector3(x=mx, y=my, z=mz), orientation=unit_q), size=dim_mradar, bottom_scale=1.0, top_scale=1.0, color=c_mradar)
                if TRAIL_FRAMES > 0:
                    mh = m_trails[vid]
                    mh.append(Point3(x=mx, y=my, z=mz))
                    if len(mh) > 1:
                        ent.lines.add(type=LINE_STRIP, pose=identity_pose, thickness=s*0.14, color=c_sray, points=list(mh))

            missile_targets = {vid: [] for vid in active_missiles}

            for cid_str, obs_list in contact_obs.items():
                best_obs = None
                detectors = []
                for vid, xa, ya, za, sa, ta in obs_list:
                    xv, yv, zv = float(xa[idx]), float(ya[idx]), float(za[idx])
                    if isnan(xv) or isnan(yv) or isnan(zv):
                        continue
                    sig, et = float(sa[idx]), int(ta[idx])
                    detectors.append((vid, xv, yv, zv, et))
                    if best_obs is None or sig > best_obs[3]:
                        best_obs = (xv, yv, zv, sig, et)

                if best_obs is None:
                    if cid_str in last_seen:
                        seen_ms, gx, gy, gz = last_seen[cid_str]
                        if 0 < (cur_ms - seen_ms) <= GHOST_PERSIST_MS:
                            ge = scene.entities.add(timestamp=ts, frame_id="world", id=f"ghost_{cid_str}", lifetime=life)
                            ge.spheres.add(pose=Pose(position=Vector3(x=gx, y=gy, z=gz), orientation=unit_q), size=dim_ghost, color=c_ghost)
                        else:
                            del last_seen[cid_str]
                            trails[cid_str].clear()
                    continue

                xv, yv, zv, sig, et = best_obs
                si = int(sig * 20.0 + 0.5)
                if et not in BACKGROUND_RAYS:
                    last_seen[cid_str] = (cur_ms, xv, yv, zv)

                ent = scene.entities.add(timestamp=ts, frame_id="world", id=f"c_{cid_str}", lifetime=life)
                pf, pd_dim = shapes.get(et, def_shape)
                pose_obj = Pose(position=Vector3(x=xv, y=yv, z=zv), orientation=unit_q)
                col_obj = c_alpha[si] if et == 4 else c_solid[si]
                if pf == "cylinders":
                    ent.cylinders.add(pose=pose_obj, size=pd_dim, bottom_scale=1.0, top_scale=1.0, color=col_obj)
                else:
                    getattr(ent, pf).add(pose=pose_obj, size=pd_dim, color=col_obj)

                if TRAIL_FRAMES > 0 and et not in NO_TRAIL:
                    h = trails[cid_str]
                    h.append(Point3(x=xv, y=yv, z=zv))
                    if len(h) > 1:
                        ent.lines.add(type=LINE_STRIP, pose=identity_pose, thickness=s*0.14, color=c_trail[si], points=list(h))

                for det_vid, dx, dy, dz, det_et in detectors:
                    if det_vid in active_ships and SHOW_MAIN_RADAR_RAYS:
                        if det_et in BACKGROUND_RAYS:
                            if SHOW_BG_RAYS:
                                bg_pts.extend((active_ships[det_vid], Point3(x=dx, y=dy, z=dz)))
                        else:
                            ship_pts.extend((active_ships[det_vid], Point3(x=dx, y=dy, z=dz)))
                    elif det_vid in active_missiles and SHOW_MISSILE_RADAR_RAYS:
                        if det_et in BACKGROUND_RAYS:
                            if SHOW_BG_RAYS:
                                bg_pts.extend((active_missiles[det_vid][3], Point3(x=dx, y=dy, z=dz)))
                        else:
                            missile_targets[det_vid].append((dx, dy, dz))

            if SHOW_MISSILE_RADAR_RAYS:
                for vid, (mx, my, mz, m_pt) in active_missiles.items():
                    t_list = missile_targets[vid]
                    if t_list:
                        sel = [min(t_list, key=lambda t: (t[0]-mx)**2 + (t[1]-my)**2 + (t[2]-mz)**2)] if MISSILE_RAY_NEAREST_ONLY else t_list
                        for tx, ty, tz in sel:
                            msl_pts.extend((m_pt, Point3(x=tx, y=ty, z=tz)))

            add_batched_lines("rays_ship", ship_pts, c_mray, s*0.12, ts, life)
            add_batched_lines("rays_msl", msl_pts, c_sray, s*0.12, ts, life)
            add_batched_lines("rays_bg", bg_pts, c_bg_ray, s*0.08, ts, life)

            writer.add_message(channel_id=cid, log_time=t_ns, publish_time=t_ns, data=scene.SerializeToString())

        writer.finish()
        print(f"Finished writing {OUTPUT_MCAP} in {time.perf_counter() - t0:.2f}s total")

if __name__ == "__main__":
    main()
