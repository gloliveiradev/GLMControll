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
    public partial class RegisterInventory : Form
    {
        public RegisterInventory()
        {
            InitializeComponent();
        }
        Classes.Inventory dataInventory = new Classes.Inventory();
        Classes.Supplier dataSupplier = new Classes.Supplier();
        Classes.Product dataProduct = new Classes.Product();
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            MessageBox.Show("The selected value is " + dateTimePicker1.Text);
        }
        public void carregarTargetTable()
        {
            cbSupplier.DisplayMember = "supplierName";
            cbSupplier.ValueMember = "idSupplier";
            cbSupplier.DataSource = dataSupplier.List().Tables[0];
            cbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProduct.DisplayMember = "productName";
            cbProduct.ValueMember = "idProduct";
            cbProduct.DataSource = dataProduct.List().Tables[0];
            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void RegisterInventory_Load(object sender, EventArgs e)
        {
            carregarTargetTable();
        }

        private void cmdRegister_Click(object sender, EventArgs e)
        {
            dataInventory.InventoryQuantity = int.Parse(nudQuantity.Value.ToString());
            dataInventory.InventoryExpirationDate = dateTimePicker1.Text;
            dataInventory.BatchNumber = txtNumLote.Text;
            dataInventory.IdSupplier = int.Parse(cbSupplier.SelectedValue.ToString());
            dataInventory.IdProduct = int.Parse(cbProduct.SelectedValue.ToString());
            dataInventory.InsertInventory();
            MessageBox.Show("Inventory registered successfully!");
            txtNumLote.Text = "";
            nudQuantity.Value = 0;
            carregarTargetTable();
        }
    }
}




