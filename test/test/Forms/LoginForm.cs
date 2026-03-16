using SportClubManagement.Data;

namespace SportClubManagement.Forms
{
    public partial class LoginForm : Form
    {
        private readonly DatabaseContext _dbContext;

        public string UserRole { get; private set; } = string.Empty;
        public int UserId { get; private set; }

        public LoginForm(DatabaseContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;

            groupBoxClient.Visible = false;
            this.Text = _dbContext.GetApplicationName() + " - Авторизация";
        }

        private void radioButtonAdmin_CheckedChanged(object sender, EventArgs e)
        {
            groupBoxAdmin.Visible = radioButtonAdmin.Checked;
            groupBoxClient.Visible = !radioButtonAdmin.Checked;
        }

        private void radioButtonClient_CheckedChanged(object sender, EventArgs e)
        {
            groupBoxClient.Visible = radioButtonClient.Checked;
            groupBoxAdmin.Visible = !radioButtonClient.Checked;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (radioButtonAdmin.Checked)
                {
                    AuthenticateAdmin();
                }
                else if (radioButtonClient.Checked)
                {
                    AuthenticateClient();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AuthenticateAdmin()
        {
            var adminUsername = _dbContext.GetAdminUsername();
            var adminPassword = _dbContext.GetAdminPassword();

            if (textBoxAdminLogin.Text == adminUsername &&
                textBoxAdminPassword.Text == adminPassword)
            {
                UserRole = "Admin";
                UserId = 0;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль администратора",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AuthenticateClient()
        {
            string phone = textBoxClientPhone.Text.Trim();

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Введите номер телефона", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var connection = _dbContext.CreateConnection();
            connection.Open();

            using var cmd = new Npgsql.NpgsqlCommand(
                "SELECT id_person FROM person WHERE phone = @phone",
                (Npgsql.NpgsqlConnection)connection);

            cmd.Parameters.AddWithValue("@phone", phone);

            var result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                UserRole = "Client";
                UserId = Convert.ToInt32(result);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Клиент с таким номером телефона не найден",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}