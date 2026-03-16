namespace SportClubManagement.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPageMyTrainings = new TabPage();
            buttonExport = new Button();
            dataGridView1 = new DataGridView();
            tabPageSearchTrainings = new TabPage();
            comboBoxHallSearch = new ComboBox();
            label4 = new Label();
            dateTimePickerSearchDate = new DateTimePicker();
            comboBoxClub = new ComboBox();
            label5 = new Label();
            buttonSearch = new Button();
            dataGridViewAvailableTrainings = new DataGridView();
            buttonSignUp = new Button();
            tabPageManageTrainings = new TabPage();
            label2 = new Label();
            comboBoxClubManage = new ComboBox();
            label1 = new Label();
            buttonCancelTraining = new Button();
            buttonCreateTraining = new Button();
            label9 = new Label();
            comboBoxTrainer = new ComboBox();
            label8 = new Label();
            comboBoxHall = new ComboBox();
            label7 = new Label();
            textBoxTrainingName = new TextBox();
            label6 = new Label();
            dateTimePickerEnd = new DateTimePicker();
            dateTimePickerStart = new DateTimePicker();
            dataGridViewAllTrainings = new DataGridView();
            tabPageClubs = new TabPage();
            dataGridViewClubs = new DataGridView();
            tabPageAudit = new TabPage();
            dataGridViewAudit = new DataGridView();
            label3 = new Label();
            tabControl1.SuspendLayout();
            tabPageMyTrainings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPageSearchTrainings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAvailableTrainings).BeginInit();
            tabPageManageTrainings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAllTrainings).BeginInit();
            tabPageClubs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClubs).BeginInit();
            tabPageAudit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAudit).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageMyTrainings);
            tabControl1.Controls.Add(tabPageSearchTrainings);
            tabControl1.Controls.Add(tabPageManageTrainings);
            tabControl1.Controls.Add(tabPageClubs);
            tabControl1.Controls.Add(tabPageAudit);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(884, 561);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPageMyTrainings
            // 
            tabPageMyTrainings.Controls.Add(buttonExport);
            tabPageMyTrainings.Controls.Add(dataGridView1);
            tabPageMyTrainings.Location = new Point(4, 24);
            tabPageMyTrainings.Name = "tabPageMyTrainings";
            tabPageMyTrainings.Padding = new Padding(3);
            tabPageMyTrainings.Size = new Size(876, 533);
            tabPageMyTrainings.TabIndex = 0;
            tabPageMyTrainings.Text = "Мои тренировки";
            tabPageMyTrainings.UseVisualStyleBackColor = true;
            // 
            // buttonExport
            // 
            buttonExport.Location = new Point(20, 490);
            buttonExport.Name = "buttonExport";
            buttonExport.Size = new Size(150, 30);
            buttonExport.TabIndex = 1;
            buttonExport.Text = "Экспорт в Excel";
            buttonExport.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(20, 20);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(830, 460);
            dataGridView1.TabIndex = 0;
            // 
            // tabPageSearchTrainings
            // 
            tabPageSearchTrainings.Controls.Add(label3);
            tabPageSearchTrainings.Controls.Add(comboBoxHallSearch);
            tabPageSearchTrainings.Controls.Add(label4);
            tabPageSearchTrainings.Controls.Add(dateTimePickerSearchDate);
            tabPageSearchTrainings.Controls.Add(comboBoxClub);
            tabPageSearchTrainings.Controls.Add(label5);
            tabPageSearchTrainings.Controls.Add(buttonSearch);
            tabPageSearchTrainings.Controls.Add(dataGridViewAvailableTrainings);
            tabPageSearchTrainings.Controls.Add(buttonSignUp);
            tabPageSearchTrainings.Location = new Point(4, 24);
            tabPageSearchTrainings.Name = "tabPageSearchTrainings";
            tabPageSearchTrainings.Padding = new Padding(3);
            tabPageSearchTrainings.Size = new Size(876, 533);
            tabPageSearchTrainings.TabIndex = 1;
            tabPageSearchTrainings.Text = "Поиск тренировок";
            tabPageSearchTrainings.UseVisualStyleBackColor = true;
            // 
            // comboBoxHallSearch
            // 
            comboBoxHallSearch.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxHallSearch.FormattingEnabled = true;
            comboBoxHallSearch.Location = new Point(338, 20);
            comboBoxHallSearch.Name = "comboBoxHallSearch";
            comboBoxHallSearch.Size = new Size(150, 23);
            comboBoxHallSearch.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(526, 25);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 9;
            label4.Text = "Дата";
            // 
            // dateTimePickerSearchDate
            // 
            dateTimePickerSearchDate.Format = DateTimePickerFormat.Short;
            dateTimePickerSearchDate.Location = new Point(577, 21);
            dateTimePickerSearchDate.Name = "dateTimePickerSearchDate";
            dateTimePickerSearchDate.Size = new Size(150, 23);
            dateTimePickerSearchDate.TabIndex = 8;
            // 
            // comboBoxClub
            // 
            comboBoxClub.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxClub.FormattingEnabled = true;
            comboBoxClub.Location = new Point(80, 20);
            comboBoxClub.Name = "comboBoxClub";
            comboBoxClub.Size = new Size(150, 23);
            comboBoxClub.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 25);
            label5.Name = "label5";
            label5.Size = new Size(34, 15);
            label5.TabIndex = 6;
            label5.Text = "Клуб";
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(750, 21);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(100, 25);
            buttonSearch.TabIndex = 5;
            buttonSearch.Text = "Поиск";
            buttonSearch.UseVisualStyleBackColor = true;
            // 
            // dataGridViewAvailableTrainings
            // 
            dataGridViewAvailableTrainings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAvailableTrainings.Location = new Point(20, 60);
            dataGridViewAvailableTrainings.Name = "dataGridViewAvailableTrainings";
            dataGridViewAvailableTrainings.Size = new Size(830, 400);
            dataGridViewAvailableTrainings.TabIndex = 4;
            // 
            // buttonSignUp
            // 
            buttonSignUp.Location = new Point(20, 490);
            buttonSignUp.Name = "buttonSignUp";
            buttonSignUp.Size = new Size(150, 30);
            buttonSignUp.TabIndex = 3;
            buttonSignUp.Text = "Записаться";
            buttonSignUp.UseVisualStyleBackColor = true;
            // 
            // tabPageManageTrainings
            // 
            tabPageManageTrainings.Controls.Add(label2);
            tabPageManageTrainings.Controls.Add(comboBoxClubManage);
            tabPageManageTrainings.Controls.Add(label1);
            tabPageManageTrainings.Controls.Add(buttonCancelTraining);
            tabPageManageTrainings.Controls.Add(buttonCreateTraining);
            tabPageManageTrainings.Controls.Add(label9);
            tabPageManageTrainings.Controls.Add(comboBoxTrainer);
            tabPageManageTrainings.Controls.Add(label8);
            tabPageManageTrainings.Controls.Add(comboBoxHall);
            tabPageManageTrainings.Controls.Add(label7);
            tabPageManageTrainings.Controls.Add(textBoxTrainingName);
            tabPageManageTrainings.Controls.Add(label6);
            tabPageManageTrainings.Controls.Add(dateTimePickerEnd);
            tabPageManageTrainings.Controls.Add(dateTimePickerStart);
            tabPageManageTrainings.Controls.Add(dataGridViewAllTrainings);
            tabPageManageTrainings.Location = new Point(4, 24);
            tabPageManageTrainings.Name = "tabPageManageTrainings";
            tabPageManageTrainings.Padding = new Padding(3);
            tabPageManageTrainings.Size = new Size(876, 533);
            tabPageManageTrainings.TabIndex = 2;
            tabPageManageTrainings.Text = "Управление тренировками";
            tabPageManageTrainings.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 60);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 14;
            label2.Text = "Спорт. клуб";
            // 
            // comboBoxClubManage
            // 
            comboBoxClubManage.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxClubManage.FormattingEnabled = true;
            comboBoxClubManage.Location = new Point(82, 57);
            comboBoxClubManage.Name = "comboBoxClubManage";
            comboBoxClubManage.Size = new Size(200, 23);
            comboBoxClubManage.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(311, 95);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 12;
            label1.Text = "Конец";
            // 
            // buttonCancelTraining
            // 
            buttonCancelTraining.BackColor = Color.LightCoral;
            buttonCancelTraining.Location = new Point(661, 85);
            buttonCancelTraining.Name = "buttonCancelTraining";
            buttonCancelTraining.Size = new Size(150, 30);
            buttonCancelTraining.TabIndex = 11;
            buttonCancelTraining.Text = "Отменить тренировку";
            buttonCancelTraining.UseVisualStyleBackColor = false;
            // 
            // buttonCreateTraining
            // 
            buttonCreateTraining.BackColor = Color.LightGreen;
            buttonCreateTraining.Location = new Point(661, 20);
            buttonCreateTraining.Name = "buttonCreateTraining";
            buttonCreateTraining.Size = new Size(150, 30);
            buttonCreateTraining.TabIndex = 10;
            buttonCreateTraining.Text = "Создать тренировку";
            buttonCreateTraining.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(311, 25);
            label9.Name = "label9";
            label9.Size = new Size(46, 15);
            label9.TabIndex = 9;
            label9.Text = "Тренер";
            // 
            // comboBoxTrainer
            // 
            comboBoxTrainer.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTrainer.FormattingEnabled = true;
            comboBoxTrainer.Location = new Point(366, 20);
            comboBoxTrainer.Name = "comboBoxTrainer";
            comboBoxTrainer.Size = new Size(200, 23);
            comboBoxTrainer.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 95);
            label8.Name = "label8";
            label8.Size = new Size(27, 15);
            label8.TabIndex = 7;
            label8.Text = "Зал";
            // 
            // comboBoxHall
            // 
            comboBoxHall.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxHall.FormattingEnabled = true;
            comboBoxHall.Location = new Point(82, 90);
            comboBoxHall.Name = "comboBoxHall";
            comboBoxHall.Size = new Size(200, 23);
            comboBoxHall.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 25);
            label7.Name = "label7";
            label7.Size = new Size(59, 15);
            label7.TabIndex = 5;
            label7.Text = "Название";
            // 
            // textBoxTrainingName
            // 
            textBoxTrainingName.Location = new Point(82, 22);
            textBoxTrainingName.Name = "textBoxTrainingName";
            textBoxTrainingName.Size = new Size(200, 23);
            textBoxTrainingName.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(311, 60);
            label6.Name = "label6";
            label6.Size = new Size(49, 15);
            label6.TabIndex = 3;
            label6.Text = "Начало";
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePickerEnd.Format = DateTimePickerFormat.Custom;
            dateTimePickerEnd.Location = new Point(366, 92);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(200, 23);
            dateTimePickerEnd.TabIndex = 2;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePickerStart.Format = DateTimePickerFormat.Custom;
            dateTimePickerStart.Location = new Point(366, 57);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(200, 23);
            dateTimePickerStart.TabIndex = 1;
            // 
            // dataGridViewAllTrainings
            // 
            dataGridViewAllTrainings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAllTrainings.Location = new Point(20, 129);
            dataGridViewAllTrainings.Name = "dataGridViewAllTrainings";
            dataGridViewAllTrainings.Size = new Size(848, 391);
            dataGridViewAllTrainings.TabIndex = 0;
            // 
            // tabPageClubs
            // 
            tabPageClubs.Controls.Add(dataGridViewClubs);
            tabPageClubs.Location = new Point(4, 24);
            tabPageClubs.Name = "tabPageClubs";
            tabPageClubs.Padding = new Padding(3);
            tabPageClubs.Size = new Size(876, 533);
            tabPageClubs.TabIndex = 3;
            tabPageClubs.Text = "Клубы";
            tabPageClubs.UseVisualStyleBackColor = true;
            // 
            // dataGridViewClubs
            // 
            dataGridViewClubs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewClubs.Dock = DockStyle.Fill;
            dataGridViewClubs.Location = new Point(3, 3);
            dataGridViewClubs.Name = "dataGridViewClubs";
            dataGridViewClubs.Size = new Size(870, 527);
            dataGridViewClubs.TabIndex = 0;
            // 
            // tabPageAudit
            // 
            tabPageAudit.Controls.Add(dataGridViewAudit);
            tabPageAudit.Location = new Point(4, 24);
            tabPageAudit.Name = "tabPageAudit";
            tabPageAudit.Padding = new Padding(3);
            tabPageAudit.Size = new Size(876, 533);
            tabPageAudit.TabIndex = 4;
            tabPageAudit.Text = "Аудит";
            tabPageAudit.UseVisualStyleBackColor = true;
            // 
            // dataGridViewAudit
            // 
            dataGridViewAudit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAudit.Dock = DockStyle.Fill;
            dataGridViewAudit.Location = new Point(3, 3);
            dataGridViewAudit.Name = "dataGridViewAudit";
            dataGridViewAudit.Size = new Size(870, 527);
            dataGridViewAudit.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(287, 25);
            label3.Name = "label3";
            label3.Size = new Size(27, 15);
            label3.TabIndex = 11;
            label3.Text = "Зал";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(tabControl1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление спортивными клубами";
            tabControl1.ResumeLayout(false);
            tabPageMyTrainings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPageSearchTrainings.ResumeLayout(false);
            tabPageSearchTrainings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAvailableTrainings).EndInit();
            tabPageManageTrainings.ResumeLayout(false);
            tabPageManageTrainings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAllTrainings).EndInit();
            tabPageClubs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewClubs).EndInit();
            tabPageAudit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewAudit).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPageMyTrainings;
        private TabPage tabPageSearchTrainings;
        private TabPage tabPageManageTrainings;
        private TabPage tabPageClubs;
        private TabPage tabPageAudit;
        private DataGridView dataGridView1;
        private Button buttonExport;
        private DataGridView dataGridViewAvailableTrainings;
        private Button buttonSignUp;
        private Button buttonSearch;
        private ComboBox comboBoxClub;
        private Label label5;
        private DateTimePicker dateTimePickerSearchDate;
        private Label label4;
        private DataGridView dataGridViewAllTrainings;
        private DateTimePicker dateTimePickerStart;
        private DateTimePicker dateTimePickerEnd;
        private Label label6;
        private TextBox textBoxTrainingName;
        private Label label7;
        private Label label8;
        private ComboBox comboBoxHall;
        private Label label9;
        private ComboBox comboBoxTrainer;
        private Button buttonCreateTraining;
        private Button buttonCancelTraining;
        private DataGridView dataGridViewClubs;
        private DataGridView dataGridViewAudit;
        private Label label1;
        private ComboBox comboBoxClubManage;
        private Label label2;
        private ComboBox comboBoxHallSearch;
        private Label label3;
    }
}