namespace Khata
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // START WITH frmWelcome (change to frmMain if you want to test it directly)
            // For now, we start with frmMain since frmWelcome is not created yet
            Application.Run(new frmMain());
        }
    }
}
