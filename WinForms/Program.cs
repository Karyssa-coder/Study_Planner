using WinForms;

namespace WindowForms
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

            while (true)
            {
                string user;

                using (LogIn login = new LogIn())
                {
                    // Closing the login window without logging in exits the program
                    if (login.ShowDialog() != DialogResult.OK)
                        return;

                    user = login.LoggedInUser;
                }

                // When the dashboard closes (Log Out confirmed), the loop shows the login again
                using (StudyPlanner dashboard = new StudyPlanner(user))
                {
                    dashboard.ShowDialog();
                }
            }
        }
    }

}