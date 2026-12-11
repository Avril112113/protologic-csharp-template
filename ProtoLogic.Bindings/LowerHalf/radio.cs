// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


public static partial class Radio {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radio_tx")]
	public static partial void RadioTx(ulong message, float range);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radio_rx_filter")]
	public static partial void RadioRxFilter(ulong filter, ulong mask);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radio_rx")]
	public static partial int RadioRx(ref ulong addr, int len);

}
