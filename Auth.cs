using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Test
{
    public partial class Auth : Form
    {
        static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DemoExam;Integrated Security=True";

        public Auth()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text;
            string password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT TOP 1 [Роль сотрудника] AS Role, Фамилия AS FirstName, Имя AS SecondName, Отчество AS MiddleName
                    FROM Пользователи WHERE [Логин] = @login AND [Пароль] = @password";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", login);

                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                Session.user = new User()
                                {
                                    role = ParseRole(Convert.ToString(r["Role"])),
                                    FirstName = Convert.ToString(r["FirstName"]),
                                    SecondName = Convert.ToString(r["SecondName"]),
                                    MiddleName = Convert.ToString(r["MiddleName"])
                                };

                                new Products().Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль!", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } 
        }

        private User.Role ParseRole(string role)
        {
            switch (role)
            {
                case "Авторизированный клиент":
                    return User.Role.User;
                case "Администратор":
                    return User.Role.Admin;
                case "Менеджер":
                    return User.Role.Manager;
                default:
                    return User.Role.Ghost;
            }
        }

        private void buttonGuest_Click(object sender, EventArgs e)
        {
            Session.user = new User()
            {
                role = User.Role.Ghost,
            };

            new Products().Show();
            this.Hide();
        }
    }
}
