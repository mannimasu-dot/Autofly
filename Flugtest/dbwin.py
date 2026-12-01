import ctypes, ctypes.wintypes as wt, sys, time
k = ctypes.windll.kernel32
k.CreateEventW.restype = wt.HANDLE
k.CreateFileMappingW.restype = wt.HANDLE
k.MapViewOfFile.restype = ctypes.c_void_p
k.CreateFileMappingW.argtypes = [wt.HANDLE, ctypes.c_void_p, wt.DWORD, wt.DWORD, wt.DWORD, wt.LPCWSTR]
k.MapViewOfFile.argtypes = [wt.HANDLE, wt.DWORD, wt.DWORD, wt.DWORD, ctypes.c_size_t]
k.CreateEventW.argtypes = [ctypes.c_void_p, wt.BOOL, wt.BOOL, wt.LPCWSTR]
k.SetEvent.argtypes = [wt.HANDLE]
k.WaitForSingleObject.argtypes = [wt.HANDLE, wt.DWORD]
ready = k.CreateEventW(None, False, False, "DBWIN_BUFFER_READY")
data = k.CreateEventW(None, False, False, "DBWIN_DATA_READY")
m = k.CreateFileMappingW(wt.HANDLE(-1), None, 4, 0, 4096, "DBWIN_BUFFER")
p = k.MapViewOfFile(m, 4, 0, 0, 4096)
out = open(sys.argv[1], "w", encoding="utf-8")
end = time.time() + float(sys.argv[2])
k.SetEvent(ready)
while time.time() < end:
    if k.WaitForSingleObject(data, 500) == 0:
        pid = ctypes.c_uint32.from_address(p).value
        msg = ctypes.string_at(p + 4).decode("utf-8", "replace").rstrip()
        out.write(f"{pid}\t{msg}\n"); out.flush()
        k.SetEvent(ready)
