using SportClubManagement;
using SportClubManagement.Data;
using SportClubManagement.Forms;
using OfficeOpenXml;

namespace SportClubManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Создаем контекст базы данных
            var dbContext = new DatabaseContext();

            // Форма авторизации
            using var loginForm = new LoginForm(dbContext);

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // Главная форма
                using var mainForm = new MainForm(
                    dbContext,
                    loginForm.UserRole,
                    loginForm.UserId);

                Application.Run(mainForm);
            }
        }
    }
}