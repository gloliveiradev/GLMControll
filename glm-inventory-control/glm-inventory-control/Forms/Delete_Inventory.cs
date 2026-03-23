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
    public partial class Delete_Inventory : Form
    {
        public Delete_Inventory()
        {
            InitializeComponent();
        }
        private Classes.Inventory dataInventory = new Classes.Inventory();
        private Classes.Supplier dataSupplier = new Classes.Supplier();
        private Classes.Product dataProduct = new Classes.Product();
        public void carregarTargetTable()
        {
            cbInventory.DisplayMember = ("idInventory").ToString();
            cbInventory.ValueMember = "idInventory";
            cbInventory.DataSource = dataInventory.listNotIn().Tables[0];
            cbSupplier.DisplayMember = "supplierName";
            cbSupplier.ValueMember = "idSupplier";
            cbSupplier.DataSource = dataSupplier.List().Tables[0];
            cbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProduct.DisplayMember = "productName";
            cbProduct.ValueMember = "idProduct";
            cbProduct.DataSource = dataProduct.List().Tables[0];
            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void Delete_Inventory_Load(object sender, EventArgs e)
        {
            carregarTargetTable();
        }

        private void cbInventory_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataInventory.IdInventory = int.Parse(cbInventory.SelectedValue.ToString());
            dataInventory.LoadData();
            txtNumLote.Text = dataInventory.BatchNumber;
            cbSupplier.Text = dataInventory.supplierName;
            cbProduct.Text = dataInventory.productName;
            nudQuantity.Value = dataInventory.InventoryQuantity;
            dateTimePicker1.Text = dataInventory.InventoryExpirationDate;
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            dataInventory.Delete();
            MessageBox.Show("Inventory deleted successfully!");
            carregarTargetTable();

        }
    }
}







