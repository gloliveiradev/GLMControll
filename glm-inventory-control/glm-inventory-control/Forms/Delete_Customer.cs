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
    public partial class Delete_Customer : Form
    {
        public Delete_Customer()
        {
            InitializeComponent();
        }
        Classes.Customer dados = new Classes.Customer();
        public void CarregaTargetTable()
        {
            comboBoxName.DisplayMember = "customerName";
            comboBoxName.ValueMember = "idCustomer";
            comboBoxName.DataSource = dados.ListNotIn().Tables[0];
        }
        private void Delete_Customer_Load(object sender, EventArgs e)
        {
            CarregaTargetTable();
        }

        private void comboBoxName_SelectedIndexChanged(object sender, EventArgs e)
        {
            dados.IdCustomer = int.Parse(comboBoxName.SelectedValue.ToString());
            dados.LoadData();
            txtCpf.Text = dados.CustomerCpf;
            txtEndereco.Text = dados.CustomerAddress;
            txtPhone.Text = dados.CustomerPhone;
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            dados.Delete();
            MessageBox.Show("Customer deleted successfully");
            CarregaTargetTable();
        }
    
    }
}





