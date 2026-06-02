using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using demoA;

namespace Test
{
    public partial class Products : Form
    {
        static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DemoExam;Integrated Security=True";
        private bool edit = false;

        public Products()
        {
            InitializeComponent();
        }

        private void Products_Load(object sender, EventArgs e)
        {
            if (Session.user.role == User.Role.Ghost)
            {
                labelUser.Text = "Гость";
            }
            else
            {
                labelUser.Text = $"Пользователь: {Session.user.FirstName} {Session.user.SecondName} {Session.user.MiddleName}";
            }
            if (Session.user.role == User.Role.Admin)
            {
                btnAddProduct.Visible = true;
                btnOrders.Visible = true;
            }
            if (Session.user.role == User.Role.Manager)
            {
                btnOrders.Visible = true;
            }

            SetupFilters();
            LoadRemain();
            LoadSuppliers();
            ProductsList();
        }

        public void ProductsList()
        {
            flowLayoutPanelProducts.Controls.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    StringBuilder sql = new StringBuilder();

                    sql.Append(@"SELECT [id товара] AS productId, Артикул AS article, 
                            [Наименование товара] AS name, [Единица измерения] AS unit, Цена AS price, Поставщик AS supplier, 
                            Производитель AS manufacturer, [Категория товара] AS category, 
                            [Действующая скидка] AS discount, [Кол-во на складе] AS count, [Описание товара] AS description, [Фото] as photo FROM Товар WHERE 1 = 1");

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;

                        if (edit)
                        {
                            EditSuppliers(sql, cmd);
                            EditSearch(sql, cmd);
                            EditRemain(sql);
                        }

                        cmd.CommandText = sql.ToString();

                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                ProductItem item = new ProductItem();

                                item.SetProductData(Convert.ToInt32(r["productId"]), Convert.ToString(r["article"]), Convert.ToString(r["name"]), Convert.ToString(r["category"]), Convert.ToString(r["description"]),
                                    Convert.ToString(r["supplier"]), Convert.ToString(r["manufacturer"]), Convert.ToDecimal(r["price"]), Convert.ToDecimal(r["discount"]), Convert.ToString(r["unit"]), Convert.ToInt32(r["count"]), Convert.ToString(r["photo"]));

                                flowLayoutPanelProducts.Controls.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupFilters()
        {
            if (Session.user.role == User.Role.Ghost || Session.user.role == User.Role.User)
            {
                comboBoxSupplier.Enabled = false;
                comboBoxRemain.Enabled = false;
                textBoxSearch.Enabled = false;
                textBoxSearch.Text = "Недоступно";
                return;
            }
            else 
            {
                edit = true;
            }
        }

        private void ChangeFilter(object sender, EventArgs e)
        {
            if(!edit)
                return;

            ProductsList();
        }

        private void EditRemain(StringBuilder sql)
        {
            string selected = comboBoxRemain.SelectedItem.ToString();

            if(selected == "По возрастанию")
            {
                sql.Append(@" ORDER BY [Кол-во на складе]");
            } else if(selected == "По убыванию")
            {
                sql.Append(@" ORDER BY [Кол-во на складе] DESC");
            }
            else
            {
                return;
            }
        }
        private void EditSuppliers(StringBuilder sql, SqlCommand cmd)
        {
            if (comboBoxSupplier.Items.Count == 0)
                return;

            string selected = comboBoxSupplier.SelectedItem.ToString();

            if(selected == "Все поставщики")
                return;

            cmd.Parameters.AddWithValue("@supplier", selected);
            sql.Append(@" AND [Поставщик] = @supplier");
        }
        private void EditSearch(StringBuilder sql, SqlCommand cmd)
        {
            if (string.IsNullOrEmpty(textBoxSearch.Text))
                return;

            sql.Append(@" AND ((Артикул LIKE @search) OR
                         ([Наименование товара] LIKE @search) OR
                         ([Единица измерения] LIKE @search) OR
                         (Поставщик LIKE @search) OR
                         (Производитель LIKE @search) OR
                         ([Категория товара] LIKE @search) OR
                         ([Описание товара] LIKE @search) OR 
                         (CONVERT(NVARCHAR(50), [Цена]) LIKE @search) OR
                         (CONVERT(NVARCHAR(50), [Кол-во на складе]) LIKE @search) OR
                         (CONVERT(NVARCHAR(50), [Действующая скидка]) LIKE @search))");

            cmd.Parameters.AddWithValue("@search", "%" + textBoxSearch.Text + "%");
        }

        private void LoadRemain()
        {
            comboBoxRemain.Items.Clear();
            comboBoxRemain.Items.Add("Без фильтрации");
            comboBoxRemain.Items.Add("По возрастанию");
            comboBoxRemain.Items.Add("По убыванию");

            comboBoxRemain.SelectedIndex = 0;
        }

        private void LoadSuppliers()
        {
            comboBoxSupplier.Items.Clear();
            comboBoxSupplier.Items.Add("Все поставщики");
            comboBoxSupplier.SelectedIndex = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"SELECT DISTINCT [Поставщик] as supplier FROM [Товар]";

                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                comboBoxSupplier.Items.Add(Convert.ToString(r["supplier"]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Session.user = null;

            new Auth().Show();
            this.Close();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (Session.user.role == User.Role.Admin)
            {
                ProductEdit productEdit = new ProductEdit();
                productEdit.ShowDialog();

                ProductsList();
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            new Orders().Show();
            this.Close();
        }
    }
}
