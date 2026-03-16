using Npgsql;
using System.Data;
using System.Configuration;

namespace SportClubManagement.Data
{
    public class DatabaseContext
    {
        private readonly string _connectionString;

        public DatabaseContext()
        {
            // Получаем строку подключения из конфигурации
            _connectionString = ConfigurationManager.ConnectionStrings["SportClubConnection"]?.ConnectionString
                ?? ConfigurationManager.AppSettings["ConnectionString"]
                ?? "Host=localhost;Port=5432;Database=Coursevik;Username=postgres;Password=1234";
        }

        public IDbConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        // Методы для получения настроек
        public string GetAdminUsername() =>
            ConfigurationManager.AppSettings["AdminUsername"] ?? "admin";

        public string GetAdminPassword() =>
            ConfigurationManager.AppSettings["AdminPassword"] ?? "admin123";

        public string GetApplicationName() =>
            ConfigurationManager.AppSettings["ApplicationName"] ?? "Управление спортивными клубами";

        public string GetExportPath() =>
            ConfigurationManager.AppSettings["ExportPath"] ??
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    }
}