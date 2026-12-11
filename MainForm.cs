using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        bool isAdmin = false;

        List<User> users = new();

        public MainForm(string login, bool isAdmin)
        {
            InitializeComponent();
            this.isAdmin = isAdmin;



            dataGridView1.Visible = isAdmin;
            textBoxLogin.Visible = isAdmin;
            checkBoxBlock.Visible = isAdmin;
            checkBoxAdmin.Visible = isAdmin;
            labelLoginText.Visible = isAdmin;
            labelPasswordText.Visible = isAdmin;
            textBoxPassword.Visible = isAdmin;
            buttonAdd.Visible = isAdmin;
            buttonUpdate.Visible = isAdmin;
            buttonRemove.Visible = isAdmin;

            this.Text = isAdmin ? "Админ-панель" : "Приложение";

            update();
        }

        void update()
        {
            MySqlConnectionStringBuilder mySqlConnectionStringBuilder = new MySqlConnectionStringBuilder();
            mySqlConnectionStringBuilder.Port = 3306;
            mySqlConnectionStringBuilder.Server = "127.0.0.1";
            mySqlConnectionStringBuilder.UserID = "root";
            mySqlConnectionStringBuilder.Password = "root";
            mySqlConnectionStringBuilder.Database = "demodemo";

            using (MySqlConnection conn = new MySqlConnection(mySqlConnectionStringBuilder.ToString()))
            {
                conn.Open();
                dataGridView1.DataSource = null;
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM users;";

                    using (var reader = cmd.ExecuteReader())
                    {
                        //very shit
                        users.Clear();


                        while (reader.Read())
                        {
                            users.Add(new User { userId = (int)reader["user_id"], isAdmin = (SByte)reader["is_admin"] == 1 ? true : false, isBlocked = (SByte)reader["is_blocked"] == 1 ? true : false, login = reader["login"].ToString(), password = reader["password"].ToString() });
                        }
                    }

                    dataGridView1.DataSource = users;

                }
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnectionStringBuilder mySqlConnectionStringBuilder = new MySqlConnectionStringBuilder();
                mySqlConnectionStringBuilder.Port = 3306;
                mySqlConnectionStringBuilder.Server = "127.0.0.1";
                mySqlConnectionStringBuilder.UserID = "root";
                mySqlConnectionStringBuilder.Password = "root";
                mySqlConnectionStringBuilder.Database = "demodemo";

                using (MySqlConnection conn = new MySqlConnection(mySqlConnectionStringBuilder.ToString()))
                {
                    conn.Open();

                    using (MySqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO users (login, password, is_admin, is_blocked) VALUES (@login, @password, @is_admin, @is_blocked)";

                        cmd.Parameters.AddWithValue("@login", textBoxLogin.Text);
                        cmd.Parameters.AddWithValue("@password", textBoxPassword.Text);
                        cmd.Parameters.AddWithValue("@is_admin", checkBoxAdmin.Checked == true ? 1 : 0);
                        cmd.Parameters.AddWithValue("@is_blocked", checkBoxBlock.Checked == true ? 1 : 0);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Пользователь {textBoxLogin.Text} добавлен", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                update();
            }
            catch { }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {

            try
            {
                MySqlConnectionStringBuilder mySqlConnectionStringBuilder = new MySqlConnectionStringBuilder();
                mySqlConnectionStringBuilder.Port = 3306;
                mySqlConnectionStringBuilder.Server = "127.0.0.1";
                mySqlConnectionStringBuilder.UserID = "root";
                mySqlConnectionStringBuilder.Password = "root";
                mySqlConnectionStringBuilder.Database = "demodemo";
                User user = dataGridView1.SelectedRows[0].DataBoundItem as User;
                using (MySqlConnection conn = new MySqlConnection(mySqlConnectionStringBuilder.ToString()))
                {
                    conn.Open();

                    using (MySqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "UPDATE users SET login = @login, password = @password, is_admin = @is_admin, is_blocked = @is_blocked WHERE user_id = @user_id";

                        cmd.Parameters.AddWithValue("@login", textBoxLogin.Text);
                        cmd.Parameters.AddWithValue("@password", textBoxPassword.Text);
                        cmd.Parameters.AddWithValue("@is_admin", checkBoxAdmin.Checked == true ? 1 : 0);
                        cmd.Parameters.AddWithValue("@is_blocked", checkBoxBlock.Checked == true ? 1 : 0);
                        cmd.Parameters.AddWithValue("@user_id", user.userId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Пользователь {user.login} обновлен", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                update();
            }
            catch { }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                User user = dataGridView1.SelectedRows[0].DataBoundItem as User;
                textBoxLogin.Text = user.login;
                textBoxPassword.Text = user.password;
                checkBoxAdmin.Checked = user.isAdmin;
                checkBoxBlock.Checked = user.isBlocked;
            }
            catch { }

        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnectionStringBuilder mySqlConnectionStringBuilder = new MySqlConnectionStringBuilder();
                mySqlConnectionStringBuilder.Port = 3306;
                mySqlConnectionStringBuilder.Server = "127.0.0.1";
                mySqlConnectionStringBuilder.UserID = "root";
                mySqlConnectionStringBuilder.Password = "root";
                mySqlConnectionStringBuilder.Database = "demodemo";
                User user = dataGridView1.SelectedRows[0].DataBoundItem as User;
                using (MySqlConnection conn = new MySqlConnection(mySqlConnectionStringBuilder.ToString()))
                {
                    conn.Open();

                    using (MySqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM users WHERE user_id = @user_id";

                        
                        cmd.Parameters.AddWithValue("@user_id", user.userId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Пользователь {user.login} удален", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                update();
            }
            catch { }
        }
    }
}
