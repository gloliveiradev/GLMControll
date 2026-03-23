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
    public partial class Update_Customer : Form
    {
        public Update_Customer()
        {
            InitializeComponent();
        }
        Classes.Customer dados = new Classes.Customer();
        public void carregar()
        {
            comboboxnome.DisplayMember = "customerName";
            comboboxnome.ValueMember = "idCustomer";
            comboboxnome.DataSource = dados.List().Tables[0];
        }
        private void Update_Customer_Load(object sender, EventArgs e)
        {
            carregar();
        }

        private void comboboxnome_SelectedIndexChanged(object sender, EventArgs e)
        {
            dados.IdCustomer = int.Parse(comboboxnome.SelectedValue.ToString());
            dados.LoadData();
            txtCpf.Text = dados.CustomerCpf;
            txtEndereco.Text = dados.CustomerAddress;
            txtPhone.Text = dados.CustomerPhone;
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            dados.CustomerPhone = txtPhone.Text;
            dados.CustomerAddress = txtEndereco.Text;
            dados.CustomerCpf = txtCpf.Text;
            dados.CustomerName = comboboxnome.Text;
            dados.UpdateCustomer();
            MessageBox.Show("Registro alterado com sucesso!");
            carregar();
        }
    }
}



