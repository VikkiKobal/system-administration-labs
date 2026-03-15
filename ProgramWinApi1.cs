using WinApi;
namespace ConsoleProcessWinApi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var pr = WinApiFuncs.CreateProcess("Test\\ConsoleTestMS a1 a2 a3", WinApiFuncs.CREATE_NEW_CONSOLE);
            if (pr.hProcess == WinApiFuncs.INVALID_HANDLE_VALUE)
            {
                Console.WriteLine("Error: {0}", WinApiFuncs.GetLastError());
                Console.ReadLine();
                return;
            }
            Console.WriteLine("Process started.");
            WinApiFuncs.CloseHandle(pr.hThread);
            var ret = WinApiFuncs.WaitForSingleObject(pr.hProcess, 10 * 1000);
            if (ret == WinApiFuncs.WAIT_OBJECT_0)
            {
                Console.WriteLine("Process stopped by owner.");
            }
            else
            {
                Console.WriteLine("Process terminate manualy.");
                WinApiFuncs.TerminateProcess(pr.hProcess, 0);
            }
            WinApiFuncs.CloseHandle(pr.hProcess);
            Console.ReadLine();
        }
    }
}
