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
    public partial class Update_Supplier : Form
    {
        public Update_Supplier()
        {
            InitializeComponent();
        }
        Classes.Supplier dados = new Classes.Supplier();
        private void Update_Supplier_Load(object sender, EventArgs e)
        {
            comboBox1.DisplayMember = "supplierName";
            comboBox1.ValueMember = "idSupplier";
            comboBox1.DataSource = dados.List().Tables[0];
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dados.IdSupplier = int.Parse(comboBox1.SelectedValue.ToString());
            dados.LoadData();
            txtSupplierCnpj.Text = dados.SupplierCnpj;
            txtSupplierPhone.Text = dados.SupplierPhone;
        }

        private void cmdAlter_Click(object sender, EventArgs e)
        {
            dados.SupplierPhone = txtSupplierPhone.Text;
            dados.SupplierCnpj = txtSupplierCnpj.Text;
            dados.AlterSupplier();
            MessageBox.Show("Dados alterados");
        }
    }
}



