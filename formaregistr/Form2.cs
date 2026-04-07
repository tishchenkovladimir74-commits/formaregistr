using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Data.Sqlite;

namespace formaregistr
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            textBox4.MaxLength = 20;
            // Инициализация базы данных и таблицы
            InitializeDatabase();

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);

            label1.BackColor = Color.Transparent;
            label1.Parent = this;
            label2.BackColor = Color.Transparent;
            label2.Parent = this;
            label3.BackColor = Color.Transparent;
            label3.Parent = this;
            label4.BackColor = Color.Transparent;
            label4.Parent = this;
            label5.BackColor = Color.Transparent;
            label5.Parent = this;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.Parent = this;

            textBox1.Enter += (s, e) =>
            {
                if (textBox1.Text == "Введите логин")
                {
                    textBox1.Text = "";
                    textBox1.ForeColor = Color.Black;
                }
            };

            textBox1.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    textBox1.Text = "Введите логин";
                    textBox1.ForeColor = Color.Gray;
                }
            };

            textBox2.Enter += (s, e) =>
            {
                if (textBox2.Text == "Введите пароль")
                {
                    textBox2.Text = "";
                    textBox2.ForeColor = Color.Black;
                }
            };

            textBox2.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    textBox2.Text = "Введите пароль";
                    textBox2.ForeColor = Color.Gray;
                }
            };


            textBox3.Enter += (s, e) =>
            {
                if (textBox3.Text == "Введите пароль еще раз")
                {
                    textBox3.Text = "";
                    textBox3.ForeColor = Color.Black;
                }
            };

            textBox3.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    textBox3.Text = "Введите пароль еще раз";
                    textBox3.ForeColor = Color.Gray;
                }
            };

            textBox4.Enter += (s, e) =>
            {
                if (textBox4.Text == "Введите почту")
                {
                    textBox4.Text = "";
                    textBox4.ForeColor = Color.Black;
                }
            };

            textBox4.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    textBox4.Text = "Введите почту";
                    textBox4.ForeColor = Color.Gray;
                }
            };
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection("Data Source=users.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Login TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL,
                Email TEXT
            );";
                command.ExecuteNonQuery();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.LightBlue,
                Color.DarkBlue,
                90))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ((Form4)this.ParentForm).ShowFormInPanel(new Form1());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;
            string confirmPassword = textBox3.Text;
            string email = textBox4.Text;

            // Проверка длины почты
            if (email.Length > 20)
            {
                MessageBox.Show("Длина почты не должна превышать 20 символов");
                return;
            }

            // Проверка, что почта введена
            if (string.IsNullOrWhiteSpace(email) || email == "Введите почту")
            {
                MessageBox.Show("Пожалуйста, введите почту");
                return;
            }

            // Проверка запрещённых символов в почте
            string invalidChars = "_*/-"; // список запрещённых символов
            foreach (char ch in invalidChars)
            {
                if (email.Contains(ch))
                {
                    MessageBox.Show($"Почта не должна содержать символ '{ch}'");
                    return;
                }
            }

            // Проверка правильности почты
            if (!email.Contains("@") || !email.EndsWith("gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Пожалуйста, введите корректную почту вида example@gmail.com");
                return;
            }

            // Проверка совпадения паролей
            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            // Регистрация пользователя
            bool success = RegisterUser(login, password, email);
            if (success)
            {
                ((Form4)this.ParentForm).ShowFormInPanel(new Form1());
            }
            else
            {
                MessageBox.Show("Ошибка регистрации (возможно, логин уже существует)");
            }
        }

        // Метод для добавления пользователя
        public static bool RegisterUser(string login, string password, string email)
        {
            using (var connection = new SqliteConnection("Data Source=users.db"))
            {
                connection.Open();

                // Проверка, есть ли уже такой логин
                var checkCommand = connection.CreateCommand();
                checkCommand.CommandText = "SELECT COUNT(*) FROM Users WHERE Login = @login;";
                checkCommand.Parameters.AddWithValue("@login", login);

                long count = Convert.ToInt64(checkCommand.ExecuteScalar());

                if (count > 0)
                {
                    // Логин уже занят
                    return false;
                }

                // Вставка нового пользователя
                var insertCommand = connection.CreateCommand();
                insertCommand.CommandText = "INSERT INTO Users (Login, Password, Email) VALUES (@login, @password, @email);";
                insertCommand.Parameters.AddWithValue("@login", login);
                insertCommand.Parameters.AddWithValue("@password", password);
                insertCommand.Parameters.AddWithValue("@email", email);
                try
                {
                    insertCommand.ExecuteNonQuery();
                    return true; // успешно зарегистрировались
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }
    }
}