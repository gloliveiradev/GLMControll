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
    public partial class Register_Customer : Form
    {
        public Register_Customer()
        {
            InitializeComponent();
        }
        Classes.Customer dataCustomer = new Classes.Customer();
        private void Register_Customer_Load(object sender, EventArgs e)
        {

        }
        private void cmdRegister_Click(object sender, EventArgs e)
        {
            dataCustomer.CustomerPhone = txtPhone.Text;
            dataCustomer.CustomerName = txtName.Text;
            dataCustomer.CustomerAddress = txtEndereco.Text;
            dataCustomer.CustomerCpf = txtCpf.Text;

            dataCustomer.InsertCustomer();

            txtCpf.Text = "";
            txtEndereco.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            MessageBox.Show("Customer incluído com sucesso");
        }
    }
}


