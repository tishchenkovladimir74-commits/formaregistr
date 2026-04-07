using Microsoft.Data.Sqlite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace formaregistr
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer, true);
            label1.BackColor = Color.Transparent;
            label1.Parent = this;

            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.Parent = this;

            textBox1.Enter += (s, e) =>
            {
                if (textBox1.Text == "Введите имя")
                {
                    textBox1.Text = "";
                    textBox1.ForeColor = Color.Black;
                }
            };

            textBox1.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    textBox1.Text = "Введите имя";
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





        }
        public static bool AuthenticateUser(string login, string password)
        {
            using (var connection = new SqliteConnection("Data Source=users.db"))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM Users WHERE Login = @login AND Password = @password;";
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);

                long count = (long)command.ExecuteScalar();
                return count > 0;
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ((Form4)this.ParentForm).ShowFormInPanel(new Form2());

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            if (AuthenticateUser(login, password))
            {

                ((Form4)this.ParentForm).ShowFormInPanel(new Form3());

            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
    }
}