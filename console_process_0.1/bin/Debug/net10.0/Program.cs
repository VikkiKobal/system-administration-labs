using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinApi;

namespace console_test {
    internal class Program {
        static void Main(string[] args)
        {
            STARTUPINFOA si = new STARTUPINFOA();
            si.cb = Marshal.SizeOf(si);
            // ProcessInformation pi;
            // var result = WinApiFuncs.CreateProcess(null, "console_process_0.1.exe a1 a2 125 3.14", intPtr.Zero, intPtr.Zero, true, 
            // WinApiFuncs.CREATE_NEW_CONSOLE, intPtr.Zero, null, ref si, out pi);
            var pi = WinApiFuncs.CreateProcess("console_process_0.1.exe a1 a2 125 3.14", WinApiFuncs.CREATE_NEW_CONSOLE);
            if (pi.hProcess != WinApiFunc.INVALID_HANDLE_VALUE) 
            {
                Console.WriteLine("Process created successfully");
                WinApiFuncs.CloseHandle(pi.hThread);
                Console.WriteLine("Process Enter to exit");
                Console.ReadLine();
                WinApiFuncs.TerminateProcess(pi.hProcess, 0);
                WinApiFuncs.CloseHandle(pi.hProcess);
            } 
            else 
            {
                Console.WriteLine("Process creation failed");
                Console.ReadLine();
            }
        } 
    } 
} 