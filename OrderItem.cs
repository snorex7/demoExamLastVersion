using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    public partial class OrderItem : UserControl
    {
        private int orderId;
        public OrderItem()
        {
            InitializeComponent();
        }

        public void SetOrderData(int orderId, string article, string status, string address, string dateOrder, string dateDelivery)
        {
            this.orderId = orderId;

            if (Session.user.role == User.Role.Admin)
            {
                Cursor = Cursors.Hand;
            }

            labelArticle.Text = article;
            labelStatus.Text = status;
            labelAddress.Text = address;
            labelDateOrder.Text = dateOrder;
            labelDateDelivery.Text = dateDelivery;
        }

        private void Order_Click(object sender, EventArgs e)
        {
            OrderEdit orderEdit = new OrderEdit(orderId);
            orderEdit.ShowDialog();

            Orders orders = FindForm() as Orders;
            if (orders != null)
            {
                orders.OrdersList();
            }
        }
    }
}
