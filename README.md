# C# based Protologic fleet template

Building the project runs a python script, found at [./tools/patch-wasi-module.py](./tools/patch-wasi-module.py)  
This means **Python 3 is required!**, but shouldn't need anything beyond the standard library.  

AI written readme, showing how much of a mess it took to get this working; [README-AI.md](README-AI.md)  
AI was used to build the base C# -> WASM and to reduce C#'s default memory reservation to fit within Protologic's 20MB limit.  

The bindings are generated from https://github.com/Avril112113/protologic_bgen

Protologic Sim and Viewer can be found at; https://github.com/Protologic/Release
