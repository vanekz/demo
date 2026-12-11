namespace WinFormsApp1
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxLogin = new TextBox();
            labelTextAuth = new Label();
            labelLogin = new Label();
            label1 = new Label();
            textBoxPassword = new TextBox();
            buttonAuth = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // textBoxLogin
            // 
            textBoxLogin.BackColor = SystemColors.ScrollBar;
            textBoxLogin.Location = new Point(158, 128);
            textBoxLogin.Name = "textBoxLogin";
            textBoxLogin.Size = new Size(130, 23);
            textBoxLogin.TabIndex = 1;
            // 
            // labelTextAuth
            // 
            labelTextAuth.AutoSize = true;
            labelTextAuth.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelTextAuth.Location = new Point(91, 38);
            labelTextAuth.Name = "labelTextAuth";
            labelTextAuth.Size = new Size(191, 40);
            labelTextAuth.TabIndex = 2;
            labelTextAuth.Text = "Авторизация";
            // 
            // labelLogin
            // 
            labelLogin.AutoSize = true;
            labelLogin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelLogin.Location = new Point(84, 129);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(47, 17);
            labelLogin.TabIndex = 3;
            labelLogin.Text = "Логин:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(84, 166);
            label1.Name = "label1";
            label1.Size = new Size(57, 17);
            label1.TabIndex = 5;
            label1.Text = "Пароль:";
            // 
            // textBoxPassword
            // 
            textBoxPassword.BackColor = SystemColors.ScrollBar;
            textBoxPassword.Location = new Point(158, 165);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(130, 23);
            textBoxPassword.TabIndex = 4;
            // 
            // buttonAuth
            // 
            buttonAuth.BackColor = SystemColors.MenuBar;
            buttonAuth.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonAuth.Location = new Point(105, 335);
            buttonAuth.Name = "buttonAuth";
            buttonAuth.Size = new Size(163, 34);
            buttonAuth.TabIndex = 7;
            buttonAuth.Text = "Авторизация";
            buttonAuth.UseVisualStyleBackColor = false;
            buttonAuth.Click += buttonAuth_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(136, 220);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Tag = "1";
            pictureBox1.Click += captcha_click;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Location = new Point(186, 220);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            pictureBox2.Tag = "2";
            pictureBox2.Click += captcha_click;
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            pictureBox4.Location = new Point(186, 270);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(50, 50);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            pictureBox4.Tag = "4";
            pictureBox4.Click += captcha_click;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Location = new Point(136, 270);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(50, 50);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            pictureBox3.Tag = "3";
            pictureBox3.Click += captcha_click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(372, 403);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(buttonAuth);
            Controls.Add(label1);
            Controls.Add(textBoxPassword);
            Controls.Add(labelLogin);
            Controls.Add(labelTextAuth);
            Controls.Add(textBoxLogin);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " Авторизация";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBoxLogin;
        private Label labelTextAuth;
        private Label labelLogin;
        private Label label1;
        private TextBox textBoxPassword;
        private Button buttonAuth;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
    }
}
