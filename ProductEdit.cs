using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test;

namespace demoA
{
    public partial class ProductEdit : Form
    {
        static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DemoExam;Integrated Security=true";
        private int prodictId = -1;

        public ProductEdit(int productId)
        {
            InitializeComponent();

            this.prodictId = productId;

            ComboBoxLoad(comboBoxManufacturer, "[Производитель]");
            ComboBoxLoad(comboBoxCategory, "[Категория товара]");
            btnDelete.Visible = true;

            SetData();
        }
        public ProductEdit()
        {
            InitializeComponent();

            textID.Visible = false;
            labelID.Visible = false;

            ComboBoxLoad(comboBoxManufacturer, "[Производитель]");
            ComboBoxLoad(comboBoxCategory, "[Категория товара]");
            ProductPicture.Image = GetImage("");
        }

        private void ComboBoxLoad(ComboBox comboBox,string columnName)
        {
            comboBox.Items.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = $@"SELECT DISTINCT {columnName} FROM [Товар]";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@columnName", columnName);
                        using (var r = cmd.ExecuteReader()) 
                        {
                            while (r.Read())
                            {
                                comboBox.Items.Add(Convert.ToString(r[0]));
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

        private void SetData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT Артикул AS article, [Наименование товара] AS name, [Единица измерения] AS unit, 
                            Цена AS price, Поставщик AS supplier, Производитель AS manufacturer, [Категория товара] AS category, 
                            [Действующая скидка] AS discount, [Кол-во на складе] AS count, [Описание товара] AS description, [Фото] as photo 
                            FROM Товар where [id товара] = @productId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@productId", prodictId);

                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                textArticle.Text = Convert.ToString(r["article"]);
                                textName.Text = Convert.ToString(r["name"]);
                                textUnit.Text = Convert.ToString(r["unit"]);
                                numericPrice.Value = Convert.ToDecimal(r["price"]);
                                textSupplier.Text = Convert.ToString(r["supplier"]);
                                comboBoxManufacturer.SelectedItem = Convert.ToString(r["manufacturer"]);
                                comboBoxCategory.SelectedItem = Convert.ToString(r["category"]);
                                numericDiscount.Value = Convert.ToDecimal(r["discount"]);
                                numericCount.Value = Convert.ToDecimal(r["count"]);
                                richTextDescription.Text = Convert.ToString(r["description"]);
                                ProductPicture.Image = GetImage(Convert.ToString(r["photo"]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
           
        }
        private Image GetImage(string photo)
        {
            try
            {
                return Image.FromFile("Images/" + photo);
            }
            catch
            {
                return Image.FromFile("Images/" + "picture.png");
            }
        }
        private void ProductPicture_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!CheckValide())
                return;

            string message;
            if(prodictId != -1)
            {
                message = "сохранить изменения";
            }
            else
            {
                message = "добавить товар";
            }
            DialogResult dialog = MessageBox.Show($"Вы уверены что хотите {message}?", "Проверка", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (dialog == DialogResult.Cancel)
            {
                return;
            }

            if (prodictId != -1)
            {
                UpdateProduct();
            }
            else
            {
                InsertProduct();
            }
        }

        private void UpdateProduct()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"UPDATE [Товар] SET 
                        Артикул = @article, [Наименование товара] = @name, [Единица измерения] = @unit, 
                        Цена = @price, Поставщик = @supplier, Производитель = @manufacturer, [Категория товара] = @category, 
                        [Действующая скидка] = @discount, [Кол-во на складе] = @count, [Описание товара] = @description
                        WHERE [id товара] = @productId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@productId", prodictId);
                        cmd.Parameters.AddWithValue("@article", textArticle.Text);
                        cmd.Parameters.AddWithValue("@name", textName.Text);
                        cmd.Parameters.AddWithValue("@unit", textUnit.Text);
                        cmd.Parameters.AddWithValue("@price", numericPrice.Value);
                        cmd.Parameters.AddWithValue("@supplier", textSupplier.Text);
                        cmd.Parameters.AddWithValue("@manufacturer", comboBoxManufacturer.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@category", comboBoxCategory.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@discount", numericDiscount.Value);
                        cmd.Parameters.AddWithValue("@count", numericCount.Value);
                        cmd.Parameters.AddWithValue("@description", richTextDescription.Text);

                        cmd.ExecuteNonQuery();

                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void InsertProduct()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"INSERT INTO [Товар] 
                            (Артикул, [Наименование товара], [Единица измерения], 
                            Цена, Поставщик, Производитель, [Категория товара], 
                            [Действующая скидка], [Кол-во на складе], [Описание товара]) 
                            VALUES (@article, @name, @unit, @price, @supplier, @manufacturer, @category, @discount, @count, @description)";

                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@article", textArticle.Text);
                        cmd.Parameters.AddWithValue("@name", textName.Text);
                        cmd.Parameters.AddWithValue("@unit", textUnit.Text);
                        cmd.Parameters.AddWithValue("@price", numericPrice.Value);
                        cmd.Parameters.AddWithValue("@supplier", textSupplier.Text);
                        cmd.Parameters.AddWithValue("@manufacturer", comboBoxManufacturer.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@category", comboBoxCategory.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@discount", numericDiscount.Value);
                        cmd.Parameters.AddWithValue("@count", numericCount.Value);
                        cmd.Parameters.AddWithValue("@description", richTextDescription.Text);

                        cmd.ExecuteNonQuery();
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult messageBox = MessageBox.Show("Вы уверены что хотите удалить?", "Подтверждение", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (messageBox == DialogResult.Cancel)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"DELETE FROM [Товар] WHERE [id товара] = @productId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@productId", prodictId);

                        cmd.ExecuteNonQuery();

                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        private bool CheckValide()
        {
            if(string.IsNullOrEmpty(textArticle.Text))
            {
                MessageBox.Show("Введите артикул", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(textName.Text))
            {
                MessageBox.Show("Введите наименование товара", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(textUnit.Text))
            {
                MessageBox.Show("Введите единицу измерения", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(textSupplier.Text))
            {
                MessageBox.Show("Введите поставщика", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(richTextDescription.Text))
            {
                MessageBox.Show("Введите описание", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(comboBoxCategory.Text))
            {
                MessageBox.Show("Выберите категорию товара", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(comboBoxManufacturer.Text))
            {
                MessageBox.Show("Выберите производителя", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
