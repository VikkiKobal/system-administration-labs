using WinApi;

/* 1. Запустити два процеси, якщо протягом 5 секунд один з них завершиться, 
то з`ясувати який і завершити другий процес. Інакше, якщо протягом 5 секунд вони обидва не завершилися, то завершити їх обох. 
2. Запустити 2 процеси, якщо протягом 5 секунд завершиться перший процес, тоді через 6 секунд завершити другий, інакше через 10 секунд завершити усі */

internal class Program {
        static void Main(string[] args)
        {
            var pr = WinApiFuncs.CreateProcess("console_test.exe a1 a2 a3", WinApiFuncs.CREATE_NEW_CONSOLE);
            if (pr.hProcess == WinApiFuncs.INVALID_HANDLE_VALUE)
            {
                Console.WriteLine("Error: {0}", WinApiFuncs.GetLastError());
                Console.ReadLine();
                return;
            }
            var pr2 = WinApiFuncs.CreateProcess("console_test.exe b1 b2", WinApiFuncs.CREATE_NEW_CONSOLE);
            if (pr2.hProcess == WinApiFuncs.INVALID_HANDLE_VALUE)
            {
                WinApiFuncs.TerminateProcess(pr.hProcess, 0);
                WinApiFuncs.CloseHandle(pr.hProcess);
                Console.WriteLine("Error: {0}", WinApiFuncs.GetLastError());
                Console.ReadLine();
                return;
            }
            IntPtr[] pp = [pr.hProcess, pr2.hProcess];
            Console.WriteLine("Processes started.");
            WinApiFuncs.CloseHandle(pr.hThread);
            WinApiFuncs.CloseHandle(pr2.hThread);
           var ret = WinApiFuncs.WaitForMultipleObjects(2, pp, false, 5 * 1000); //WinApiFuncs.INFINITE
            if (ret == WinApiFuncs.WAIT_OBJECT_0)
            {
                Console.WriteLine("First process finished.");
                WinApiFuncs.TerminateProcess(pr2.hProcess, 0);
            }
            else if (ret == WinApiFuncs.WAIT_OBJECT_0 + 1)
            {
                Console.WriteLine("Second process finished.");
                WinApiFuncs.TerminateProcess(pr.hProcess, 0);
            }
            else if (ret == WinApiFuncs.WAIT_TIMEOUT)
            {
                Console.WriteLine("Timeout. Terminating both processes.");
                WinApiFuncs.TerminateProcess(pr.hProcess, 0);
                WinApiFuncs.TerminateProcess(pr2.hProcess, 0);
            }

            WinApiFuncs.CloseHandle(pr.hProcess);
            WinApiFuncs.CloseHandle(pr2.hProcess);

            Console.ReadLine();
        }
    }