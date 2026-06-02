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
    public partial class Orders : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DemoExam;Integrated Security=True";
        public Orders()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Products().Show();
            this.Close();
        }
        private void buttonAddOrder_Click(object sender, EventArgs e)
        {
            OrderEdit orderEdit = new OrderEdit();
            orderEdit.ShowDialog();

            OrdersList();
        }

        private void Orders_Load(object sender, EventArgs e)
        {
            OrdersList();
        }

        public void OrdersList()
        {
            flowLayoutPanelOrders.Controls.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT   
                         Заказы.[Номер заказа] AS orderId,  Позиция.[id позиции] AS positionId, CONVERT(varchar(10), Заказы.[Дата заказа]) AS dateOrder, CONVERT(varchar(10), Заказы.[Дата доставки]) AS dateDelivery, 
                         [Пункты выдачи].Индекс AS [index], [Пункты выдачи].Город AS city, [Пункты выдачи].Улица AS street, 
                         [Пункты выдачи].Дом AS house, Заказы.[Статус заказа] AS status, Товар.Артикул AS article
                         FROM Заказы INNER JOIN
                         [Пункты выдачи] ON Заказы.[Адрес пункта выдачи] = [Пункты выдачи].[id пункта] INNER JOIN
                         Позиция ON Заказы.[Номер заказа] = Позиция.[Id заказа] INNER JOIN
                         Товар ON Позиция.[Id товара] = Товар.[id товара]";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                OrderItem item = new OrderItem();
                                item.SetOrderData(Convert.ToInt32(r["positionId"]), Convert.ToString(r["article"]), Convert.ToString(r["status"]),
                                (Convert.ToString(r["index"]) + " " + Convert.ToString(r["city"]) + " " + Convert.ToString(r["street"]) + " " + Convert.ToString(r["house"])),
                                Convert.ToString(r["dateOrder"]), Convert.ToString(r["dateDelivery"]));

                                flowLayoutPanelOrders.Controls.Add(item);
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
    }
}
