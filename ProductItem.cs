using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using demoA;

namespace Test
{
    public partial class ProductItem : UserControl
    {
        private int ProductID {  get; set; }

        public ProductItem()
        {
            InitializeComponent();
        }

        public void SetProductData(int productId,
            string article,
            string name,
            string category,
            string description,
            string supplier,
            string manufacturer,
            decimal price,
            decimal discount,
            string unit,
            int count, 
            string photo)
        {
            ProductID = productId;

            if (Session.user.role == User.Role.Admin)
            {
                Cursor = Cursors.Hand;
            }

            labelCategoryName.Text = $"{category} | {name}";
            labelDescription.Text = description;
            labelSupplier.Text = supplier;
            labelHost.Text = manufacturer;
            labelUnit.Text = unit;
            labelCount.Text = Convert.ToString(count);
            pictureBoxImage.Image = GetImage(photo);

            if (discount > 15)
            {
                BackColor = ColorTranslator.FromHtml("#2E8B57");
            }

            if(discount > 0)
            {
                labelPrice.ForeColor = Color.Red;
                labelPrice.Font = new Font("Times New Roman", 9.75f, FontStyle.Strikeout);
                labelSale.Text = "Текущая скидка: " + Convert.ToString(discount);
                labelPrice.Text = Convert.ToString(price);
                labelFinalPrice.Text = Convert.ToString(price - (price * discount / 100));
            }
            else
            {
                labelSale.Text = "Скидка отсутствует";
                labelFinalPrice.Visible = false;
                labelPrice.Text = Convert.ToString(price);
            }

            if (count <= 0)
            {
                BackColor = Color.Aqua;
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

        private void Card_Click(object sender, EventArgs e)
        {
            if (Session.user.role == User.Role.Admin)
            {
                ProductEdit productEdit = new ProductEdit(ProductID);
                productEdit.ShowDialog();

                Products products = FindForm() as Products;

                if (products != null)
                {
                    products.ProductsList();
                }
            }
        }
    }
}
