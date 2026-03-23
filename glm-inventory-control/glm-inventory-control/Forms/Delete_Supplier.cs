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
    public partial class Delete_Supplier : Form
    {
        public Delete_Supplier()
        {
            InitializeComponent();
        }
        Classes.Supplier dataSupplier = new Classes.Supplier();
        public void carregarTargetTable()
        {
            comboBox1.DisplayMember = "supplierName";
            comboBox1.ValueMember = "idSupplier";
            comboBox1.DataSource = dataSupplier.ListNotIn().Tables[0];
        }
        private void Delete_Supplier_Load(object sender, EventArgs e)
        {
            carregarTargetTable();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataSupplier.IdSupplier = int.Parse(comboBox1.SelectedValue.ToString());
            dataSupplier.LoadData();
            txtSupplierCnpj.Text = dataSupplier.SupplierCnpj;
            txtSupplierPhone.Text = dataSupplier.SupplierPhone;
        }

        private void cmdExclu_Click(object sender, EventArgs e)
        {
            dataSupplier.Delete();
            MessageBox.Show("Supplier excluido");
            carregarTargetTable();
        }
    }
}



