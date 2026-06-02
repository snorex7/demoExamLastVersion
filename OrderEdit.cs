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
    public partial class OrderEdit : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DemoExam;Integrated Security=True";
        private int orderId = -1;
        private List<int> addressList = new List<int>();

        public OrderEdit(int orderId)
        {
            InitializeComponent();

            this.orderId = orderId;
            
            LoadComboBoxStatus();
            LoadComboBoxAddress();

            LoadData();
        }
        public OrderEdit()
        {
            InitializeComponent();

            LoadComboBoxStatus();
            LoadComboBoxAddress();
        }

        private void LoadComboBoxStatus()
        {
            comboBoxStatus.Items.Clear();
            comboBoxStatus.Items.Add("Новый");
            comboBoxStatus.Items.Add("Завершен");

            comboBoxStatus.SelectedIndex = 0;
        }

        private void LoadComboBoxAddress()
        {
            comboBoxAddress.Items.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT [id пункта] AS punktId, Индекс AS [index], Город AS city, Улица AS street, Дом AS house
                    FROM [Пункты выдачи]";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {

                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                comboBoxAddress.Items.Add(Convert.ToString(r["index"]) + " " + Convert.ToString(r["city"]) + " "
                                    + Convert.ToString(r["street"]) + " " + Convert.ToString(r["house"]));

                                addressList.Add(Convert.ToInt32(r["punktId"]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void LoadData()
        {
            try
            {
                using(SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT Позиция.Артикул AS article, Заказы.[Дата заказа] AS dateOrder, Заказы.[Дата доставки] AS dateDelivery, 
                         Заказы.[Статус заказа] AS status, [Пункты выдачи].Индекс AS [index], [Пункты выдачи].Город AS city, 
                         [Пункты выдачи].Улица AS street, [Пункты выдачи].Дом AS house
                         FROM Позиция INNER JOIN
                         Заказы ON Позиция.[Id заказа] = Заказы.[Номер заказа] INNER JOIN
                         [Пункты выдачи] ON Заказы.[Адрес пункта выдачи] = [Пункты выдачи].[id пункта] WHERE Позиция.[id позиции] = @orderId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@orderId", orderId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                textBoxArticle.Text = Convert.ToString(r["article"]).Trim();
                                comboBoxStatus.SelectedItem = Convert.ToString(r["status"]); 
                                dateTimePickerOrder.Text = Convert.ToString(r["dateOrder"]);
                                dateTimePickerDelivery.Text = Convert.ToString(r["dateDelivery"]);
                                comboBoxAddress.SelectedItem = $"{r["index"]} {r["city"]} {r["street"]} {r["house"]}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!Check())
                return;

            string message;
            if (orderId == -1)
                message = "добавить заказ";
            else
                message = "изменить заказ";

            DialogResult messageBox = MessageBox.Show($"Вы уверены что хотите {message}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (messageBox == DialogResult.No)
            {
                return;
            }

            if (orderId == -1)
                InsertOrder();
            else
                UpdateOrder();
        }

        private void UpdateOrder()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sqlOrder = @"Update [Заказы] Set [Дата заказа] = @dateOrder, [Дата доставки] = @dateDelivery, 
                    [Статус заказа] = @status, [Адрес пункта выдачи] = @address Where [Номер заказа] = (SELECT [id заказа] FROM [Позиция] where [id позиции] = @orderId)";

                    using (SqlCommand cmd = new SqlCommand(sqlOrder, conn))
                    {
                        cmd.Parameters.AddWithValue("@orderId", orderId);
                        cmd.Parameters.AddWithValue("@dateOrder", Convert.ToDateTime(dateTimePickerOrder.Text));
                        cmd.Parameters.AddWithValue("@dateDelivery", Convert.ToDateTime(dateTimePickerDelivery.Text));
                        cmd.Parameters.AddWithValue("@address", addressList[comboBoxAddress.SelectedIndex]);
                        cmd.Parameters.AddWithValue("@status", comboBoxStatus.SelectedItem.ToString());

                        cmd.ExecuteNonQuery();
                        
                    }

                    string sqlPosition = @"Update [Позиция] SET [Артикул] = @article where [id позиции] = @orderId";

                    using (SqlCommand cmd = new SqlCommand(sqlPosition, conn))
                    {
                        cmd.Parameters.AddWithValue("@orderId", orderId);
                        cmd.Parameters.AddWithValue("@article", textBoxArticle.Text);

                        cmd.ExecuteNonQuery();
                    }

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertOrder()
        {
            try
            {
                int newId = 0;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"insert into [Заказы] ([Дата заказа], [Дата доставки], [Адрес пункта выдачи], [Статус заказа]) Output inserted.[Номер заказа] Values (@dateOrder, @dateDelivery, @address, @status)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dateOrder", Convert.ToDateTime(dateTimePickerOrder.Text));
                        cmd.Parameters.AddWithValue("@dateDelivery", Convert.ToDateTime(dateTimePickerDelivery.Text));
                        cmd.Parameters.AddWithValue("@address", addressList[comboBoxAddress.SelectedIndex]);
                        cmd.Parameters.AddWithValue("@status", comboBoxStatus.SelectedItem.ToString());

                        newId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    string sql2 = @"insert into [Позиция] ([id заказа], [Артикул], [Количество]) Values (@newId, @article, 1)";
                    using (SqlCommand cmd = new SqlCommand(sql2, conn))
                    {
                        cmd.Parameters.AddWithValue("@newId", newId);
                        cmd.Parameters.AddWithValue("@article", Convert.ToString(textBoxArticle.Text));

                        cmd.ExecuteNonQuery();
                    }

                    this.Close( );  
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool Check()
        {
            if (string.IsNullOrEmpty(textBoxArticle.Text))
            {
                MessageBox.Show("Введите артикул", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(comboBoxStatus.Text))
            {
                MessageBox.Show("Выберите статус", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(comboBoxAddress.Text))
            {
                MessageBox.Show("Выберите адрес", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(dateTimePickerOrder.Text))
            {
                MessageBox.Show("Введите дату заказа", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(dateTimePickerDelivery.Text))
            {
                MessageBox.Show("Введите дату доставки", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
