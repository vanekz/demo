namespace WinFormsApp1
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
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            userIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            loginDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            passwordDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            isBlockedDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            isAdminDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            usersBindingSource = new BindingSource(components);
            textBoxLogin = new TextBox();
            checkBoxBlock = new CheckBox();
            checkBoxAdmin = new CheckBox();
            labelLoginText = new Label();
            labelPasswordText = new Label();
            textBoxPassword = new TextBox();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonRemove = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)usersBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { userIdDataGridViewTextBoxColumn, loginDataGridViewTextBoxColumn, passwordDataGridViewTextBoxColumn, isBlockedDataGridViewCheckBoxColumn, isAdminDataGridViewCheckBoxColumn });
            dataGridView1.DataSource = usersBindingSource;
            dataGridView1.Dock = DockStyle.Left;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(544, 450);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // userIdDataGridViewTextBoxColumn
            // 
            userIdDataGridViewTextBoxColumn.DataPropertyName = "userId";
            userIdDataGridViewTextBoxColumn.HeaderText = "ID";
            userIdDataGridViewTextBoxColumn.Name = "userIdDataGridViewTextBoxColumn";
            userIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // loginDataGridViewTextBoxColumn
            // 
            loginDataGridViewTextBoxColumn.DataPropertyName = "login";
            loginDataGridViewTextBoxColumn.HeaderText = "Логин";
            loginDataGridViewTextBoxColumn.Name = "loginDataGridViewTextBoxColumn";
            loginDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // passwordDataGridViewTextBoxColumn
            // 
            passwordDataGridViewTextBoxColumn.DataPropertyName = "password";
            passwordDataGridViewTextBoxColumn.HeaderText = "Пароль";
            passwordDataGridViewTextBoxColumn.Name = "passwordDataGridViewTextBoxColumn";
            passwordDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // isBlockedDataGridViewCheckBoxColumn
            // 
            isBlockedDataGridViewCheckBoxColumn.DataPropertyName = "isBlocked";
            isBlockedDataGridViewCheckBoxColumn.HeaderText = "Блокировка";
            isBlockedDataGridViewCheckBoxColumn.Name = "isBlockedDataGridViewCheckBoxColumn";
            isBlockedDataGridViewCheckBoxColumn.ReadOnly = true;
            isBlockedDataGridViewCheckBoxColumn.Resizable = DataGridViewTriState.True;
            // 
            // isAdminDataGridViewCheckBoxColumn
            // 
            isAdminDataGridViewCheckBoxColumn.DataPropertyName = "isAdmin";
            isAdminDataGridViewCheckBoxColumn.HeaderText = "Администратор";
            isAdminDataGridViewCheckBoxColumn.Name = "isAdminDataGridViewCheckBoxColumn";
            isAdminDataGridViewCheckBoxColumn.ReadOnly = true;
            // 
            // usersBindingSource
            // 
            usersBindingSource.DataSource = typeof(User);
            // 
            // textBoxLogin
            // 
            textBoxLogin.BackColor = SystemColors.ScrollBar;
            textBoxLogin.Location = new Point(674, 115);
            textBoxLogin.Name = "textBoxLogin";
            textBoxLogin.Size = new Size(100, 23);
            textBoxLogin.TabIndex = 2;
            // 
            // checkBoxBlock
            // 
            checkBoxBlock.AutoSize = true;
            checkBoxBlock.Location = new Point(621, 184);
            checkBoxBlock.Name = "checkBoxBlock";
            checkBoxBlock.Size = new Size(92, 19);
            checkBoxBlock.TabIndex = 3;
            checkBoxBlock.Text = "Блокировка";
            checkBoxBlock.UseVisualStyleBackColor = true;
            // 
            // checkBoxAdmin
            // 
            checkBoxAdmin.AutoSize = true;
            checkBoxAdmin.Location = new Point(621, 209);
            checkBoxAdmin.Name = "checkBoxAdmin";
            checkBoxAdmin.Size = new Size(113, 19);
            checkBoxAdmin.TabIndex = 4;
            checkBoxAdmin.Text = "Администратор";
            checkBoxAdmin.UseVisualStyleBackColor = true;
            // 
            // labelLoginText
            // 
            labelLoginText.AutoSize = true;
            labelLoginText.Location = new Point(621, 118);
            labelLoginText.Name = "labelLoginText";
            labelLoginText.Size = new Size(41, 15);
            labelLoginText.TabIndex = 5;
            labelLoginText.Text = "Логин";
            // 
            // labelPasswordText
            // 
            labelPasswordText.AutoSize = true;
            labelPasswordText.Location = new Point(621, 147);
            labelPasswordText.Name = "labelPasswordText";
            labelPasswordText.Size = new Size(49, 15);
            labelPasswordText.TabIndex = 6;
            labelPasswordText.Text = "Пароль";
            // 
            // textBoxPassword
            // 
            textBoxPassword.BackColor = SystemColors.ScrollBar;
            textBoxPassword.Location = new Point(674, 144);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(100, 23);
            textBoxPassword.TabIndex = 7;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = SystemColors.MenuBar;
            buttonAdd.Location = new Point(569, 267);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(75, 23);
            buttonAdd.TabIndex = 8;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.BackColor = SystemColors.MenuBar;
            buttonUpdate.Location = new Point(647, 267);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(75, 23);
            buttonUpdate.TabIndex = 9;
            buttonUpdate.Text = "Обновить";
            buttonUpdate.UseVisualStyleBackColor = false;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonRemove
            // 
            buttonRemove.BackColor = SystemColors.MenuBar;
            buttonRemove.Location = new Point(728, 267);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(75, 23);
            buttonRemove.TabIndex = 10;
            buttonRemove.Text = "Удалить";
            buttonRemove.UseVisualStyleBackColor = false;
            buttonRemove.Click += buttonRemove_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(834, 450);
            Controls.Add(buttonRemove);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxPassword);
            Controls.Add(labelPasswordText);
            Controls.Add(labelLoginText);
            Controls.Add(checkBoxAdmin);
            Controls.Add(checkBoxBlock);
            Controls.Add(textBoxLogin);
            Controls.Add(dataGridView1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Приложение";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)usersBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn userIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn loginDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn passwordDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn isBlockedDataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn isAdminDataGridViewCheckBoxColumn;
        private BindingSource usersBindingSource;
        private TextBox textBoxLogin;
        private CheckBox checkBoxBlock;
        private CheckBox checkBoxAdmin;
        private Label labelLoginText;
        private Label labelPasswordText;
        private TextBox textBoxPassword;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonRemove;
    }
}