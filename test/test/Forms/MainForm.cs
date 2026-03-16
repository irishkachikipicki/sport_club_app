using SportClubManagement.Data;
using SportClubManagement.Services;
using System.Data;

namespace SportClubManagement.Forms
{
    public partial class MainForm : Form
    {
        private readonly DatabaseContext _dbContext;
        private readonly string _userRole;
        private readonly int _userId;
        private readonly ExcelExportService _excelExportService;

        private bool _clubsLoaded = false;
        private bool _hallsLoaded = false;
        private bool _trainersLoaded = false;
        private bool _clubsForManageLoaded = false;

        public MainForm(DatabaseContext dbContext, string userRole, int userId)
        {
            InitializeComponent();
            _dbContext = dbContext;
            _userRole = userRole;
            _userId = userId;
            _excelExportService = new ExcelExportService();

            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;

            buttonExport.Click += buttonExport_Click;
            buttonSearch.Click += buttonSearch_Click;
            buttonSignUp.Click += buttonSignUp_Click;
            buttonCreateTraining.Click += buttonCreateTraining_Click;
            buttonCancelTraining.Click += buttonCancelTraining_Click;

            comboBoxClubManage.SelectedIndexChanged += comboBoxClubManage_SelectedIndexChanged;
            comboBoxClub.SelectedIndexChanged += comboBoxClub_SelectedIndexChanged;
            comboBoxHallSearch.SelectedIndexChanged += comboBoxHallSearch_SelectedIndexChanged;

            InitializeForm();
        }

        private void InitializeForm()
        {
            Text = $"{_dbContext.GetApplicationName()} - {_userRole}";

            if (_userRole == "Admin")
            {
                SetupAdminTabs();
            }
            else
            {
                SetupClientTabs();
            }
        }

        private void SetupAdminTabs()
        {
            tabControl1.TabPages.Remove(tabPageMyTrainings);
            tabControl1.TabPages.Remove(tabPageSearchTrainings);

            if (tabControl1.TabPages.Count > 0)
            {
                tabControl1.SelectedTab = tabControl1.TabPages[0];
                LoadDataForCurrentTab();
            }
        }

        private void SetupClientTabs()
        {
            tabControl1.TabPages.Remove(tabPageManageTrainings);
            tabControl1.TabPages.Remove(tabPageClubs);
            tabControl1.TabPages.Remove(tabPageAudit);

            if (tabControl1.TabPages.Count > 0)
            {
                tabControl1.SelectedTab = tabControl1.TabPages[0];
                LoadDataForCurrentTab();
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataForCurrentTab();
        }

        private void LoadDataForCurrentTab()
        {
            if (tabControl1.SelectedTab == null) return;

            string tabName = tabControl1.SelectedTab.Name;

            switch (tabName)
            {
                case "tabPageMyTrainings":
                    LoadMyTrainings();
                    break;
                case "tabPageSearchTrainings":
                    LoadSearchTrainingsTab();
                    break;
                case "tabPageManageTrainings":
                    LoadManageTrainingsTab();
                    break;
                case "tabPageClubs":
                    LoadClubs();
                    break;
                case "tabPageAudit":
                    LoadAuditLog();
                    break;
            }
        }

        private void LoadMyTrainings()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT training_name, datetime_start, datetime_end, hall_name, club_name, club_address, trainer_info FROM GetUpcomingClientTrainings(@client_id, 30)",
                    (Npgsql.NpgsqlConnection)connection);

                cmd.Parameters.AddWithValue("@client_id", _userId);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                RenameColumns(dataTable);

                dataGridView1.DataSource = dataTable;
                dataGridView1.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тренировок: {ex.Message}");
            }
        }

        private void RenameColumns(System.Data.DataTable dataTable)
        {
            foreach (System.Data.DataColumn column in dataTable.Columns)
            {
                switch (column.ColumnName)
                {
                    case "id_train":
                        column.ColumnName = "ID тренировки";
                        break;
                    case "name_train":
                        column.ColumnName = "Название тренировки";
                        break;
                    case "datetime_start":
                        column.ColumnName = "Дата и время начала";
                        break;
                    case "datetime_end":
                        column.ColumnName = "Дата и время окончания";
                        break;
                    case "name_hall":
                        column.ColumnName = "Название зала";
                        break;
                    case "name_club":
                        column.ColumnName = "Название клуба";
                        break;
                    case "trainer_name":
                        column.ColumnName = "Тренер";
                        break;
                    case "available_slots":
                        column.ColumnName = "Свободные места";
                        break;
                    case "max_participants":
                        column.ColumnName = "Макс. участников";
                        break;
                    case "current_participants":
                        column.ColumnName = "Текущих участников";
                        break;
                    case "training_name":
                        column.ColumnName = "Название тренировки";
                        break;
                    case "hall_name":
                        column.ColumnName = "Название зала";
                        break;
                    case "club_name":
                        column.ColumnName = "Название клуба";
                        break;
                    case "club_address":
                        column.ColumnName = "Адрес клуба";
                        break;
                    case "trainer_info":
                        column.ColumnName = "Тренер";
                        break;
                    case "trainer_full_name":
                        column.ColumnName = "Тренер";
                        break;
                    case "id_trainer":
                        column.ColumnName = "ID тренера";
                        break;
                    case "full_name":
                        column.ColumnName = "ФИО тренера";
                        break;
                    case "specialization":
                        column.ColumnName = "Специализация";
                        break;
                    case "experience":
                        column.ColumnName = "Опыт (лет)";
                        break;
                    case "id_club":
                        column.ColumnName = "ID клуба";
                        break;
                    case "adres":
                        column.ColumnName = "Адрес";
                        break;
                    case "time_open":
                        column.ColumnName = "Время открытия";
                        break;
                    case "time_close":
                        column.ColumnName = "Время закрытия";
                        break;
                    case "fio":
                        column.ColumnName = "ФИО клиента";
                        break;
                    case "action_time":
                        column.ColumnName = "Время действия";
                        break;
                    case "vmestimost":
                        column.ColumnName = "Вместимость";
                        break;
                    case "id_hall":
                        column.ColumnName = "ID зала";
                        break;
                }
            }
        }

        private void LoadSearchTrainingsTab()
        {
            if (!_clubsLoaded)
            {
                LoadClubsToComboBox();
                _clubsLoaded = true;
            }

            LoadHallsForSearchClub();
            LoadAvailableTrainings();
        }

        private void LoadClubsToComboBox()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT id_club, name_club FROM sport_club ORDER BY name_club",
                    (Npgsql.NpgsqlConnection)connection);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                dataTable.Columns["id_club"].ColumnName = "ID клуба";
                dataTable.Columns["name_club"].ColumnName = "Название клуба";

                var newRow = dataTable.NewRow();
                newRow["ID клуба"] = 0;
                newRow["Название клуба"] = "Все клубы";
                dataTable.Rows.InsertAt(newRow, 0);

                comboBoxClub.DataSource = dataTable;
                comboBoxClub.DisplayMember = "Название клуба";
                comboBoxClub.ValueMember = "ID клуба";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клубов: {ex.Message}");
                comboBoxClub.Items.Clear();
                comboBoxClub.Items.Add("Ошибка загрузки");
            }
        }

        private void comboBoxClub_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHallsForSearchClub();
            LoadAvailableTrainings();
        }

        private void LoadHallsForSearchClub()
        {
            if (comboBoxClub.SelectedValue == null) return;

            try
            {
                int clubId;
                if (comboBoxClub.SelectedValue is DataRowView rowView)
                {
                    clubId = Convert.ToInt32(rowView["ID клуба"]);
                }
                else
                {
                    clubId = Convert.ToInt32(comboBoxClub.SelectedValue);
                }

                if (clubId == 0)
                {
                    var emptyTable = new System.Data.DataTable();
                    emptyTable.Columns.Add("ID зала", typeof(int));
                    emptyTable.Columns.Add("Название зала", typeof(string));

                    var allHallsRow = emptyTable.NewRow();
                    allHallsRow["ID зала"] = 0;
                    allHallsRow["Название зала"] = "Все залы";
                    emptyTable.Rows.Add(allHallsRow);

                    comboBoxHallSearch.DataSource = emptyTable;
                    comboBoxHallSearch.DisplayMember = "Название зала";
                    comboBoxHallSearch.ValueMember = "ID зала";
                    comboBoxHallSearch.Enabled = false;
                    return;
                }

                LoadHallsForSearch(clubId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения ID клуба: {ex.Message}");
            }
        }

        private void LoadHallsForSearch(int clubId)
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT id_hall, name_hall FROM halls WHERE id_club = @clubId ORDER BY name_hall",
                    (Npgsql.NpgsqlConnection)connection);

                cmd.Parameters.AddWithValue("@clubId", clubId);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                if (dataTable.Rows.Count > 0)
                {
                    dataTable.Columns["id_hall"].ColumnName = "ID зала";
                    dataTable.Columns["name_hall"].ColumnName = "Название зала";

                    var allHallsRow = dataTable.NewRow();
                    allHallsRow["ID зала"] = 0;
                    allHallsRow["Название зала"] = "Все залы";
                    dataTable.Rows.InsertAt(allHallsRow, 0);

                    comboBoxHallSearch.DataSource = dataTable;
                    comboBoxHallSearch.DisplayMember = "Название зала";
                    comboBoxHallSearch.ValueMember = "ID зала";
                    comboBoxHallSearch.Enabled = true;
                }
                else
                {
                    comboBoxHallSearch.DataSource = null;
                    comboBoxHallSearch.Items.Clear();
                    comboBoxHallSearch.Items.Add("Нет доступных залов");
                    comboBoxHallSearch.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки залов: {ex.Message}");
                comboBoxHallSearch.Items.Clear();
                comboBoxHallSearch.Items.Add("Ошибка загрузки");
                comboBoxHallSearch.Enabled = false;
            }
        }

        private void comboBoxHallSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAvailableTrainings();
        }

        private void LoadAvailableTrainings()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                int clubId = 0;
                if (comboBoxClub.SelectedValue != null)
                {
                    if (comboBoxClub.SelectedValue is DataRowView rowView)
                    {
                        clubId = Convert.ToInt32(rowView["ID клуба"]);
                    }
                    else
                    {
                        clubId = Convert.ToInt32(comboBoxClub.SelectedValue);
                    }
                }

                int hallId = 0;
                if (comboBoxHallSearch.SelectedValue != null && comboBoxHallSearch.Enabled)
                {
                    if (comboBoxHallSearch.SelectedValue is DataRowView rowView)
                    {
                        hallId = Convert.ToInt32(rowView["ID зала"]);
                    }
                    else
                    {
                        hallId = Convert.ToInt32(comboBoxHallSearch.SelectedValue);
                    }
                }

                DateTime searchDate = dateTimePickerSearchDate.Value.Date;

                string query = "SELECT id_train, name_train, datetime_start, datetime_end, name_hall, name_club, trainer_name FROM get_available_trainings(@date, @club_id, @hall_id)";

                var cmd = new Npgsql.NpgsqlCommand(query, (Npgsql.NpgsqlConnection)connection);
                cmd.Parameters.AddWithValue("@date", searchDate);
                cmd.Parameters.AddWithValue("@club_id", clubId);
                cmd.Parameters.AddWithValue("@hall_id", hallId);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                RenameColumns(dataTable);

                dataGridViewAvailableTrainings.DataSource = dataTable;
                dataGridViewAvailableTrainings.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки доступных тренировок: {ex.Message}");
            }
        }

        private void LoadManageTrainingsTab()
        {
            if (!_clubsForManageLoaded)
            {
                LoadClubsForManage();
                _clubsForManageLoaded = true;
            }

            if (!_trainersLoaded)
            {
                LoadTrainersToComboBox();
                _trainersLoaded = true;
            }

            LoadAllTrainings();
        }

        private void LoadClubsForManage()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT id_club, name_club FROM sport_club ORDER BY name_club",
                    (Npgsql.NpgsqlConnection)connection);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                dataTable.Columns["id_club"].ColumnName = "ID клуба";
                dataTable.Columns["name_club"].ColumnName = "Название клуба";

                comboBoxClubManage.DataSource = dataTable;
                comboBoxClubManage.DisplayMember = "Название клуба";
                comboBoxClubManage.ValueMember = "ID клуба";

                if (comboBoxClubManage.Items.Count > 0 && comboBoxClubManage.SelectedValue != null)
                {
                    LoadHallsForSelectedClub();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клубов: {ex.Message}");
                comboBoxClubManage.Items.Clear();
                comboBoxClubManage.Items.Add("Ошибка загрузки");
            }
        }

        private void comboBoxClubManage_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHallsForSelectedClub();
        }

        private void LoadHallsForSelectedClub()
        {
            if (comboBoxClubManage.SelectedValue == null) return;

            try
            {
                int clubId;
                if (comboBoxClubManage.SelectedValue is DataRowView rowView)
                {
                    clubId = Convert.ToInt32(rowView["ID клуба"]);
                }
                else
                {
                    clubId = Convert.ToInt32(comboBoxClubManage.SelectedValue);
                }

                LoadHallsForClub(clubId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения ID клуба: {ex.Message}");
            }
        }

        private void LoadHallsForClub(int clubId)
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT id_hall, name_hall FROM halls WHERE id_club = @clubId ORDER BY name_hall",
                    (Npgsql.NpgsqlConnection)connection);

                cmd.Parameters.AddWithValue("@clubId", clubId);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                if (dataTable.Rows.Count > 0)
                {
                    dataTable.Columns["id_hall"].ColumnName = "ID зала";
                    dataTable.Columns["name_hall"].ColumnName = "Название зала";

                    comboBoxHall.DataSource = dataTable;
                    comboBoxHall.DisplayMember = "Название зала";
                    comboBoxHall.ValueMember = "ID зала";
                }
                else
                {
                    comboBoxHall.DataSource = null;
                    comboBoxHall.Items.Clear();
                    comboBoxHall.Items.Add("Нет доступных залов");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки залов: {ex.Message}");
                comboBoxHall.Items.Clear();
                comboBoxHall.Items.Add("Ошибка загрузки");
            }
        }

        private void LoadTrainersToComboBox()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();
                string query = "SELECT * FROM get_trainers_for_combobox()";

                var cmd = new Npgsql.NpgsqlCommand(query, (Npgsql.NpgsqlConnection)connection);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                RenameColumns(dataTable);

                comboBoxTrainer.DataSource = dataTable;
                comboBoxTrainer.DisplayMember = "ФИО тренера";
                comboBoxTrainer.ValueMember = "ID тренера";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тренеров: {ex.Message}");
                comboBoxTrainer.DataSource = null;
                comboBoxTrainer.Items.Clear();
                comboBoxTrainer.Items.Add("Ошибка загрузки");
            }
        }

        private void LoadAllTrainings(int pageNumber = 1, int pageSize = 50)
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                int offset = (pageNumber - 1) * pageSize;

                string query = "SELECT id_train, name_train, name_club, name_hall, trainer_name, datetime_start, datetime_end FROM get_trainings_paginated(@offset, @limit)";

                var cmd = new Npgsql.NpgsqlCommand(query, (Npgsql.NpgsqlConnection)connection);
                cmd.Parameters.AddWithValue("@offset", offset);
                cmd.Parameters.AddWithValue("@limit", pageSize);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                RenameColumns(dataTable);

                dataGridViewAllTrainings.DataSource = dataTable;
                dataGridViewAllTrainings.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тренировок: {ex.Message}");
            }
        }

        private void LoadClubs()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT * FROM sport_club ORDER BY name_club",
                    (Npgsql.NpgsqlConnection)connection);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                RenameColumns(dataTable);

                dataGridViewClubs.DataSource = dataTable;
                dataGridViewClubs.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клубов: {ex.Message}");
            }
        }

        private void LoadAuditLog()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT * FROM get_audit_log_with_details()",
                    (Npgsql.NpgsqlConnection)connection);

                var adapter = new Npgsql.NpgsqlDataAdapter(cmd);
                var dataTable = new System.Data.DataTable();
                adapter.Fill(dataTable);

                RenameColumns(dataTable);

                dataGridViewAudit.DataSource = dataTable;
                dataGridViewAudit.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки аудита: {ex.Message}");
            }
        }

        [Obsolete]
        private void buttonExport_Click(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource is System.Data.DataTable dataTable)
            {
                try
                {
                    if (_excelExportService.ExportToExcel(dataTable, "Мои_тренировки", out string fullPath))
                    {
                        MessageBox.Show($"Данные экспортированы в файл:\n{fullPath}",
                            "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Нет данных для экспорта",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            LoadAvailableTrainings();
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            if (dataGridViewAvailableTrainings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тренировку для записи",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = dataGridViewAvailableTrainings.SelectedRows[0];
                int trainingId = Convert.ToInt32(selectedRow.Cells["ID тренировки"].Value);

                using var connection = _dbContext.CreateConnection();
                connection.Open();

                var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT * FROM RegisterClientForTraining(@client_id, @training_id)",
                    (Npgsql.NpgsqlConnection)connection);

                cmd.Parameters.AddWithValue("@client_id", _userId);
                cmd.Parameters.AddWithValue("@training_id", trainingId);

                bool result = (bool)cmd.ExecuteScalar();

                if (result)
                {
                    MessageBox.Show("Вы успешно записались на тренировку!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAvailableTrainings();
                }
                else
                {
                    MessageBox.Show("Не удалось записаться на тренировку. Возможно, нет свободных мест.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка записи на тренировку: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCreateTraining_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTrainingName.Text))
            {
                MessageBox.Show("Введите название тренировки", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxClubManage.SelectedValue == null)
            {
                MessageBox.Show("Выберите клуб", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxHall.SelectedValue == null || comboBoxTrainer.SelectedValue == null)
            {
                MessageBox.Show("Выберите зал и тренера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var connection = _dbContext.CreateConnection();
                connection.Open();

                int hallId;
                if (comboBoxHall.SelectedValue is DataRowView hallRowView)
                {
                    hallId = Convert.ToInt32(hallRowView["ID зала"]);
                }
                else
                {
                    hallId = Convert.ToInt32(comboBoxHall.SelectedValue);
                }

                int trainerId;
                if (comboBoxTrainer.SelectedValue is DataRowView trainerRowView)
                {
                    trainerId = Convert.ToInt32(trainerRowView["ID тренера"]);
                }
                else
                {
                    trainerId = Convert.ToInt32(comboBoxTrainer.SelectedValue);
                }

                var cmd = new Npgsql.NpgsqlCommand(
                    "INSERT INTO train (name_train, id_hall, id_trainer, datetime_start, datetime_end) " +
                    "VALUES (@name, @hall_id, @trainer_id, @start_time, @end_time)",
                    (Npgsql.NpgsqlConnection)connection);

                cmd.Parameters.AddWithValue("@name", textBoxTrainingName.Text);
                cmd.Parameters.AddWithValue("@hall_id", hallId);
                cmd.Parameters.AddWithValue("@trainer_id", trainerId);
                cmd.Parameters.AddWithValue("@start_time", dateTimePickerStart.Value);
                cmd.Parameters.AddWithValue("@end_time", dateTimePickerEnd.Value);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Тренировка успешно создана!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBoxTrainingName.Clear();
                    LoadAllTrainings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания тренировки: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancelTraining_Click(object sender, EventArgs e)
        {
            if (dataGridViewAllTrainings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тренировку для отмены",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите отменить выбранную тренировку?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var selectedRow = dataGridViewAllTrainings.SelectedRows[0];
                    int trainingId = Convert.ToInt32(selectedRow.Cells["ID тренировки"].Value);

                    using var connection = _dbContext.CreateConnection();
                    connection.Open();

                    var cmd = new Npgsql.NpgsqlCommand(
                        "DELETE FROM train WHERE id_train = @id",
                        (Npgsql.NpgsqlConnection)connection);

                    cmd.Parameters.AddWithValue("@id", trainingId);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Тренировка успешно отменена!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAllTrainings();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка отмены тренировки: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}