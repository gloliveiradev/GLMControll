using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GlmInventoryControl.Forms
{
    public partial class Delete_Order : Form
    {
        public Delete_Order()
        {
            InitializeComponent();
        }
        Classes.Order dados = new Classes.Order();
        Classes.Employee func = new Classes.Employee();
        Classes.Customer cli = new Classes.Customer();
        public void CarregaTargetTable()
        {
            cbOrder.DisplayMember = "idOrder".ToString();
            cbOrder.ValueMember = "idOrder";
            cbOrder.DataSource = dados.ListOrders().Tables[0];

            cbEmployee.DisplayMember = "employeeName".ToString();
            cbEmployee.ValueMember = "idEmployee";
            cbEmployee.DataSource = func.List().Tables[0];

            cbCustomer.DisplayMember = "customerName".ToString();
            cbCustomer.ValueMember = "idCustomer";
            cbCustomer.DataSource = cli.List().Tables[0];
        }
        private void Delete_Order_Load(object sender, EventArgs e)
        {
            CarregaTargetTable();
        }

        private void cbOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            dados.OrderId = int.Parse(cbOrder.SelectedValue.ToString());
            dados.LoadData();
            cbCustomer.Text = dados.customerName;
            cbEmployee.Text = dados.employeeName;
            dateTimePicker1.Text = dados.OrderDate;
            txtPreco.Text = dados.TotalPrice.ToString("C");
            
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            dados.DeleteOrder();
            MessageBox.Show("Order deleted successfully");
            CarregaTargetTable();
        }
    }
}




