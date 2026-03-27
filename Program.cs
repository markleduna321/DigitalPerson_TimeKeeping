namespace BiometricApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Enable legacy BinaryFormatter usage for compatibility with DigitalPersona controls.
            // Must be set before any of those assemblies are loaded.
            System.AppContext.SetSwitch("Switch.System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // ensure local database exists
            BiometricApp.Data.Database.EnsureDatabase();

            // preload sample host so persisted templates are loaded before UI starts
            try
            {
                var _ = SampleHost.Instance;
            }
            catch { }

            Application.Run(new TimeKeeping());
        }
    }
}