using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using WinApi;

Console.WriteLine(Environment.CurrentDirectory);
STARTUPINFOA si = new();
si.cb = Marshal.SizeOf(si);
ProcessInformation pi = WinApiFuncs.CreateProcess("Prg\\ChildApp.exe a1 a2 a3", WinApiFuncs.CREATE_NEW_CONSOLE);
if(pi.hProcess != WinApiFuncs.INVALID_HANDLE_VALUE)
{
    Console.WriteLine("Process started.");
    WinApiFuncs.CloseHandle(pi.hThread);
    WinApiFuncs.WaitForSingleObject(pi.hProcess, WinApiFuncs.INFINITE);
    Console.WriteLine("Process finished.");
    WinApiFuncs.CloseHandle(pi.hProcess);
}else
{
    Console.WriteLine($"Error create process: {Marshal.GetLastWin32Error()}");
}
Console.ReadLine();
