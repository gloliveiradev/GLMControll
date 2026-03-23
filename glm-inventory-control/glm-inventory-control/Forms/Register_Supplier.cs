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
    public partial class Register_Supplier : Form
    {
        Classes.Supplier dataSupplier = new Classes.Supplier();
        public Register_Supplier()
        {
            InitializeComponent();
        }
        private void cmdRegister_Click(object sender, EventArgs e)
        {
            dataSupplier.SupplierName = txtSupplierName.Text;
            dataSupplier.SupplierCnpj = txtSupplierCnpj.Text;
            dataSupplier.SupplierPhone = txtSupplierPhone.Text;
            dataSupplier.InsertSupplier();

            txtSupplierCnpj.Text = "";
            txtSupplierName.Text = "";
            txtSupplierPhone.Text = "";

            MessageBox.Show("Supplier incluído com sucesso");
        }
    }
}


