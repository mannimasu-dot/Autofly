using System.Diagnostics;

namespace AutoFly
{
    internal static partial class AutoFlyPrg
    {
        // Pro Windows-Sitzung nur eine Instanz: Zwei Programme würden gleichzeitig dieselben Steuerbefehle an den Simulator senden.
        private const string SingleInstanceMutexName = @"Local\AutoFly.MainWindow.SingleInstance";

        private const int ShowWindowRestore = 9;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            using var singleInstance = new Mutex(true, SingleInstanceMutexName, out bool isFirstInstance);
            if (!isFirstInstance)
            {
                ActivateRunningInstance();
                return;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new AutoflyMain());
        }

        /// <summary>Holt das Fenster der bereits laufenden Instanz in den Vordergrund (auch aus der Minimierung).</summary>
        private static void ActivateRunningInstance()
        {
            using Process current = Process.GetCurrentProcess();
            foreach (Process other in Process.GetProcessesByName(current.ProcessName))
            {
                using (other)
                {
                    if (other.Id == current.Id || other.MainWindowHandle == IntPtr.Zero)
                        continue;
                    if (IsIconic(other.MainWindowHandle))
                        _ = ShowWindow(other.MainWindowHandle, ShowWindowRestore);
                    _ = SetForegroundWindow(other.MainWindowHandle);
                    return;
                }
            }
        }

        [System.Runtime.InteropServices.LibraryImport("user32.dll")]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static partial bool IsIconic(IntPtr window);

        [System.Runtime.InteropServices.LibraryImport("user32.dll")]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static partial bool ShowWindow(IntPtr window, int command);

        [System.Runtime.InteropServices.LibraryImport("user32.dll")]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static partial bool SetForegroundWindow(IntPtr window);
    }
}