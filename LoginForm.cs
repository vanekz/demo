using MySql.Data.MySqlClient;
using System.Runtime.InteropServices.Marshalling;

namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        int Attempts = 3;

        PictureBox? clicked = null;

        Bitmap[] images = new Bitmap[4];

        PictureBox[] captcha = new PictureBox[4];

        public LoginForm()
        {
            InitializeComponent();

            captcha[0] = pictureBox1;
            captcha[1] = pictureBox2;
            captcha[2] = pictureBox3;
            captcha[3] = pictureBox4;

            for (int i = 0; i < 4; i++)
            {
                images[i] = (Bitmap)Bitmap.FromFile($"./{i + 1}.png");
                images[i].Tag = i + 1;
                captcha[i].Tag = i + 1;
            }

            shuffle();

        }


        void shuffle()
        {
            Random.Shared.Shuffle(images);
            for (int i = 0; i < 4; i++)
            {
                captcha[i].Image = images[i];
            }

        }


        //ХАХАХАХАХАХААХАХАХ
        bool checkCaptcha()
        {

            for (int i = 0; i < 4; i++)
            {

                if ((int)captcha[i].Tag != (int)captcha[i].Image.Tag) return false;
            }
            return true;
        }

        private void buttonAuth_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxLogin.Text) || string.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Поля Логин и Пароль обязательны для заполнения");
                return;
            }

            MySqlConnectionStringBuilder mySqlConnectionStringBuilder = new MySqlConnectionStringBuilder();
            mySqlConnectionStringBuilder.Port = 3306;
            mySqlConnectionStringBuilder.Server = "127.0.0.1";
            mySqlConnectionStringBuilder.UserID = "root";
            mySqlConnectionStringBuilder.Password = "root";
            mySqlConnectionStringBuilder.Database = "demodemo";

            bool isInvalidUser = false;

            if (!checkCaptcha())
            {
                isInvalidUser = true;
            }

            if (!isInvalidUser)
            {

                using (MySqlConnection conn = new MySqlConnection(mySqlConnectionStringBuilder.ToString()))
                {
                    conn.Open();

                    using (MySqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT * FROM users WHERE login = @login AND password = @password;";

                        cmd.Parameters.AddWithValue("@password", textBoxPassword.Text);
                        cmd.Parameters.AddWithValue("@login", textBoxLogin.Text);

                        using (var reader = cmd.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                int isBlocked = (System.SByte)reader["is_blocked"];

                                if (isBlocked > 0)
                                {
                                    MessageBox.Show("Вы заблокированы, обратитесь к системному администратору");
                                    return;
                                }

                                MessageBox.Show("Вы успешно авторизовались!");
                                MainForm mainForm = new(textBoxLogin.Text, (System.SByte)reader["is_admin"] == 1 ? true : false);

                                conn.Close();

                                this.Hide();
                                mainForm.ShowDialog();
                                this.Close();
                                return;
                            }

                            else
                            {
                                isInvalidUser = true;
                            }
                        }
                    }
                }
            }

            if (isInvalidUser)
            {
                Attempts--;

                if (Attempts <= 0)
                {
                    using (MySqlConnection conn = new MySqlConnection(mySqlConnectionStringBuilder.ToString()))
                    {
                        conn.Open();

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = "UPDATE users SET is_blocked = 1 WHERE login = @login;";
                            cmd.Parameters.AddWithValue("@login", textBoxLogin.Text);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Вы заблокированы, обратитесь к системному администратору");
                            return;
                        }
                    }
                }

                MessageBox.Show($"Вы ввели неверный логин или пароль, либо неправильно собрали капчу. Осталось попыток: {Attempts}");
                shuffle();
                return;
            }
        }

        private void captcha_click(object sender, EventArgs e)
        {
            PictureBox s = (PictureBox)sender;
            if (clicked == null)
            {

                clicked = (PictureBox)sender;
                clicked.BackColor = SystemColors.ControlDark;
                return;
            }
            Image buffer = ((PictureBox)sender).Image;

            s.Image = clicked.Image;

            clicked.Image = buffer;
            clicked.BackColor = SystemColors.ActiveBorder;
            clicked = null;
        }
    }
}
