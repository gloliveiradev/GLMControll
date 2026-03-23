using System;
using System.Globalization;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace GlmInventoryControl.Forms
{
    public partial class Register_Product : Form
    {
        public Register_Product()
        {
            InitializeComponent();
        }
        Classes.Department dataDepartment = new Classes.Department();
        Classes.Product dataProduct = new Classes.Product();
        Classes.Supplier dataSupplier = new Classes.Supplier();
        Classes.Inventory dataInventory = new Classes.Inventory();
        string valorProd;
        public void CarregarTargetTable()
        {
            pictureBox1.Image = Properties.Resources.semfoto;
            ConverteFoto();
            comboBox1.DisplayMember = "departmentName";
            comboBox1.ValueMember = "idDepartment";
            comboBox1.DataSource = dataDepartment.List().Tables[0];
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void Register_Product_Load(object sender, EventArgs e)
        {
            CarregarTargetTable();

            /*cbSupplier.DisplayMember = "supplierName";
            cbSupplier.ValueMember = "idSupplier";
            cbSupplier.DataSource = dataSupplier.List().Tables[0];
            cbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;*/
        }

        private void cmdRegister_Click(object sender, EventArgs e)
        {
            valorProd = txtPreco.Text;

            if (valorProd.Contains("."))
            {
                valorProd = valorProd.Replace(".", ",");
            }
            dataProduct.IdDepartment = int.Parse(comboBox1.SelectedValue.ToString());
            dataProduct.ProductName = txtProductName.Text;
            dataProduct.ProductDescription = txtDesc.Text;
            dataProduct.ProductPrice = Convert.ToDecimal(valorProd, CultureInfo.CurrentCulture);
            dataProduct.InsertProduct();
            MessageBox.Show("Product registered successfully");
            txtProductName.Clear();
            txtDesc.Clear();
            txtPreco.Clear();
            CarregarTargetTable();

            /*dataInventory.InventoryExpirationDate = dateTimePicker1.Text.ToString();
            dataInventory.InventoryQuantity = int.Parse(nudQuantity.ToString());
            dataInventory.IdSupplier = int.Parse(cbSupplier.SelectedValue.ToString());
            dataInventory.IdProduct = ;

            dataInventory.InsertInventory();*/


        }

        private void cmdImg_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                ConverteFoto();
            }
        }

        private void ConverteFoto()
        {
            if (pictureBox1.Image != null)
            {
                MemoryStream ms = new MemoryStream();
                pictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

                byte[] fotoArray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(fotoArray, 0, fotoArray.Length);
                dataProduct.ProductPhoto = fotoArray;
            }
        }
    }
}




