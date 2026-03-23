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
    public partial class UpdateProduct : Form
    {
        public UpdateProduct()
        {
            InitializeComponent();
        }
        Classes.Product dados = new Classes.Product();
        Classes.Department dadosDepartment = new Classes.Department();
        public void carregar()
        {
            cbProductName.DisplayMember = "productName";
            cbProductName.ValueMember = "idProduct";
            cbProductName.DataSource = dados.List().Tables[0];
            cbDepartment.DisplayMember = "departmentName";
            cbDepartment.ValueMember = "idDepartment";
            cbDepartment.DataSource = dadosDepartment.List().Tables[0];
        }
        private void UpdateProduct_Load(object sender, EventArgs e)
        {
            carregar();
        }

        private void cbProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            dados.IdProduct = int.Parse(cbProductName.SelectedValue.ToString());
            dados.Consult();
            if (!(dados.ProductPhoto is null))
            {
                MemoryStream ms = new MemoryStream();
                ms.Write(dados.ProductPhoto, 0, dados.ProductPhoto.Length);
                pictureBox1.Image = Image.FromStream(ms);
            }
            txtPreco.Text = dados.ProductPrice.ToString();
            txtDesc.Text = dados.ProductDescription.ToString();
            cbDepartment.Text = dados.departmentName;
        }

        private void cmdImg_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                ConverteFoto();
            }
            else
            {
                pictureBox1.Image = Properties.Resources.semfoto;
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
                dados.ProductPhoto = fotoArray;
            }
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            dados.IdDepartment = int.Parse(cbDepartment.SelectedValue.ToString());
            dados.ProductDescription = txtDesc.Text;
            dados.ProductPrice = Convert.ToDecimal(txtPreco.Text, CultureInfo.CurrentCulture);
            dados.Update();
        }
    }
}



