using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinApi;

namespace console_process_0.2 {
    internal class Program {
        static void Main(string[] args)
        {
        
        STARTUPINFOA si = new STARTUPINFOA();
        si.cb = Marshal.SizeOf(si);
        si.fillAttribute = (uint)(14+16*1); // Yellow on Blue background
        si.dwX = 200;
        si.dwY = 200;
        si.flags = WinApiFuncs.STARTF_USEFILLATTRIBUTE;
        si.flags = WinApiFuncs.STARTF_USEPOSITION;
        ProcessInformation pi;
        pi = WinApiFuncs.CreateProcess("console_test.exe a1 a2 a3", WinApiFuncs.CREATE_NEW_CONSOLE);
        if(pi.hProcess != WinApiFuncs.INVALID_HANDLE_VALUE)
        {
            WinApiFuncs.CloseHandle(pi.hThread);
            Console.WriteLine("Child process started successfully");
            WinApiFuncs.WaitForSingleObject(pi.hProcess, 10000);
            if (r == WinApiFuncs.WAIT_TIMEOUT)
            { 
                Console.WriteLine("Terminate process");
                WinApiFuncs.TerminateProcess(pi.hProcess, 0);
            }
            Console.WriteLine("Child process finished successfully");
            WinApiFuncs.CloseHandle(pi.hProcess);
        }
        else {
            Console.WriteLine("Error create process");
        } 
        Console.ReadLine();
    } 
} 
}