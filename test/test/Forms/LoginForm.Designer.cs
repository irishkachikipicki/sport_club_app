namespace SportClubManagement.Forms
{
    partial class LoginForm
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
            radioButtonAdmin = new RadioButton();
            radioButtonClient = new RadioButton();
            groupBoxAdmin = new GroupBox();
            label2 = new Label();
            textBoxAdminLogin = new TextBox();
            label1 = new Label();
            textBoxAdminPassword = new TextBox();
            groupBoxClient = new GroupBox();
            label3 = new Label();
            textBoxClientPhone = new TextBox();
            buttonLogin = new Button();
            buttonCancel = new Button();
            groupBoxAdmin.SuspendLayout();
            groupBoxClient.SuspendLayout();
            SuspendLayout();
            // 
            // radioButtonAdmin
            // 
            radioButtonAdmin.AutoSize = true;
            radioButtonAdmin.Checked = true;
            radioButtonAdmin.Location = new Point(20, 20);
            radioButtonAdmin.Name = "radioButtonAdmin";
            radioButtonAdmin.Size = new Size(113, 19);
            radioButtonAdmin.TabIndex = 0;
            radioButtonAdmin.TabStop = true;
            radioButtonAdmin.Text = "Администратор";
            radioButtonAdmin.UseVisualStyleBackColor = true;
            radioButtonAdmin.CheckedChanged += radioButtonAdmin_CheckedChanged;
            // 
            // radioButtonClient
            // 
            radioButtonClient.AutoSize = true;
            radioButtonClient.Location = new Point(20, 45);
            radioButtonClient.Name = "radioButtonClient";
            radioButtonClient.Size = new Size(64, 19);
            radioButtonClient.TabIndex = 1;
            radioButtonClient.Text = "Клиент";
            radioButtonClient.UseVisualStyleBackColor = true;
            radioButtonClient.CheckedChanged += radioButtonClient_CheckedChanged;
            // 
            // groupBoxAdmin
            // 
            groupBoxAdmin.Controls.Add(label2);
            groupBoxAdmin.Controls.Add(textBoxAdminLogin);
            groupBoxAdmin.Controls.Add(label1);
            groupBoxAdmin.Controls.Add(textBoxAdminPassword);
            groupBoxAdmin.Location = new Point(20, 80);
            groupBoxAdmin.Name = "groupBoxAdmin";
            groupBoxAdmin.Size = new Size(340, 100);
            groupBoxAdmin.TabIndex = 2;
            groupBoxAdmin.TabStop = false;
            groupBoxAdmin.Text = "Данные администратора";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 3;
            label2.Text = "Пароль";
            // 
            // textBoxAdminLogin
            // 
            textBoxAdminLogin.Location = new Point(120, 25);
            textBoxAdminLogin.Name = "textBoxAdminLogin";
            textBoxAdminLogin.Size = new Size(200, 23);
            textBoxAdminLogin.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 28);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 2;
            label1.Text = "Логин";
            // 
            // textBoxAdminPassword
            // 
            textBoxAdminPassword.Location = new Point(120, 57);
            textBoxAdminPassword.Name = "textBoxAdminPassword";
            textBoxAdminPassword.PasswordChar = '*';
            textBoxAdminPassword.Size = new Size(200, 23);
            textBoxAdminPassword.TabIndex = 1;
            // 
            // groupBoxClient
            // 
            groupBoxClient.Controls.Add(label3);
            groupBoxClient.Controls.Add(textBoxClientPhone);
            groupBoxClient.Location = new Point(20, 80);
            groupBoxClient.Name = "groupBoxClient";
            groupBoxClient.Size = new Size(340, 100);
            groupBoxClient.TabIndex = 3;
            groupBoxClient.TabStop = false;
            groupBoxClient.Text = "Данные клиента";
            groupBoxClient.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 40);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 1;
            label3.Text = "Телефон";
            // 
            // textBoxClientPhone
            // 
            textBoxClientPhone.Location = new Point(120, 37);
            textBoxClientPhone.Name = "textBoxClientPhone";
            textBoxClientPhone.Size = new Size(200, 23);
            textBoxClientPhone.TabIndex = 0;
            // 
            // buttonLogin
            // 
            buttonLogin.Location = new Point(180, 190);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(85, 30);
            buttonLogin.TabIndex = 4;
            buttonLogin.Text = "Войти";
            buttonLogin.UseVisualStyleBackColor = true;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(275, 190);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(85, 30);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 241);
            Controls.Add(buttonCancel);
            Controls.Add(buttonLogin);
            Controls.Add(groupBoxClient);
            Controls.Add(groupBoxAdmin);
            Controls.Add(radioButtonClient);
            Controls.Add(radioButtonAdmin);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Авторизация";
            groupBoxAdmin.ResumeLayout(false);
            groupBoxAdmin.PerformLayout();
            groupBoxClient.ResumeLayout(false);
            groupBoxClient.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radioButtonAdmin;
        private RadioButton radioButtonClient;
        private GroupBox groupBoxAdmin;
        private Label label2;
        private TextBox textBoxAdminLogin;
        private Label label1;
        private TextBox textBoxAdminPassword;
        private GroupBox groupBoxClient;
        private Label label3;
        private TextBox textBoxClientPhone;
        private Button buttonLogin;
        private Button buttonCancel;
    }
}