namespace ATZCRM
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // 1. M? k?t n?i
            if (ConnectDatabase.OpenConnection())
            {
                // 2. Ch?y Form n?u k?t n?i thành công
                Application.Run(new DangNhap());
            }

            // 3. ?óng k?t n?i khi ?ng d?ng k?t thúc
            ConnectDatabase.CloseConnection();
        }
    }
}