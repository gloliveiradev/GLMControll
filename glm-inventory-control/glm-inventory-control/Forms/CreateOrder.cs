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
    public partial class CreateOrder : Form
    {
        //int quantidade;
        //float totalPrice;
        //float total;
        int i;
        MainForm x = new MainForm();
        Classes.Product dataProduct = new Classes.Product();
        Classes.Customer dataCustomer = new Classes.Customer();
        Classes.Employee dataEmployee = new Classes.Employee();
        Classes.Order orderDate = new Classes.Order();
        Classes.OrderItem dataOrderItem = new Classes.OrderItem();
        Classes.Inventory dataInventory = new Classes.Inventory();
        Classes.GeneralData dataGeneralData = new Classes.GeneralData();
        Classes.Payment dataPayment = new Classes.Payment();
        Classes.Installment dataInstallment = new Classes.Installment();
        public CreateOrder()
        {
            InitializeComponent();
        }
        private void cmdIniciarOrder_Click(object sender, EventArgs e)
        {
            orderDate.OrderDate = dateTimePicker1.Value.ToString();
            orderDate.TotalPrice = 0;
            orderDate.IdEmployee = int.Parse(cbEmployee.SelectedValue.ToString());
            orderDate.IdCustomer = int.Parse(cbCustomer.SelectedValue.ToString());
            orderDate.InsertOrder();

            cbProduct.DisplayMember = "productName";
            cbProduct.ValueMember = "idProduct";
            cbProduct.DataSource = dataProduct.ListNotIn().Tables[0];
            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;

            panel3.Visible = false;


        }
        private void cbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGeneralData.IdProduct = int.Parse(cbProduct.SelectedValue.ToString());
            dataProduct.IdProduct = int.Parse(cbProduct.SelectedValue.ToString());

            cbNumLote.DisplayMember = "batchNumber";
            cbNumLote.ValueMember = "idInventory";
            cbNumLote.DataSource = dataGeneralData.ListBatchNumber().Tables[0];
            cbNumLote.DropDownStyle = ComboBoxStyle.DropDownList;

            dataProduct.Consult();
            txtProductPrice.Text = dataProduct.ProductPrice.ToString();
        }
        /*private void nudQtdOrderItem_ValueChanged(object sender, EventArgs e)
        {
            totalPrice = float.Parse(txtProductPrice.Text);
            quantidade = int.Parse(nudQtdOrderItem.Text);
            total = totalPrice * quantidade;
            txtPrecoOrder.Text = total.ToString();
        }*/
        private void cbNumLote_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataOrderItem.IdInventory = int.Parse(cbNumLote.SelectedValue.ToString());
        }

        private void cmdAddProduct_Click(object sender, EventArgs e)
        {
            i++;
            dataOrderItem.OrderItemPrice = Decimal.Parse(txtProductPrice.Text);
            dataOrderItem.OrderItemQuantity = int.Parse(nudQtdOrderItem.Value.ToString());
            dataOrderItem.OrderId = int.Parse(orderDate.getLastOrderId().ToString());
            orderDate.OrderId = int.Parse(orderDate.getLastOrderId().ToString());
            dataPayment.OrderId = int.Parse(orderDate.getLastOrderId().ToString());


            dataOrderItem.InsertOrderItem();

            dataGridView1.DataSource = dataGeneralData.ListOrderItemsByProductName(i).Tables[0];

            orderDate.LoadOrderPrice();
            txtPrecoOrder.Text = "R$" + orderDate.TotalPrice.ToString();

            cmdFinalizar.Enabled = true;
            nudQtdOrderItem.Value = 1;

        }
        private void cmdConfirmar_Click(object sender, EventArgs e)
        {
            panel4.Visible = true;
            txtVALORFINAL.Text = "R$" + orderDate.TotalPrice.ToString();
        }

        private void CreateOrder_Load(object sender, EventArgs e)
        {
            cbCustomer.DisplayMember = "customerName";
            cbCustomer.ValueMember = "idCustomer";
            cbCustomer.DataSource = dataCustomer.List().Tables[0];
            cbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

            cbEmployee.DisplayMember = "employeeName";
            cbEmployee.ValueMember = "idEmployee";
            cbEmployee.DataSource = dataEmployee.List().Tables[0];
            cbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            cbFormaPag.Text = "Cash";
            /*
            cbProduct.DisplayMember = "productName";
            cbProduct.ValueMember = "idProduct";
            cbProduct.DataSource = dataProduct.List().Tables[0];
            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            */
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cbFormaPag.SelectedItem == "Installment") 
            {
                dataPayment.InstallmentCount = int.Parse(cbInstallment.SelectedItem.ToString());
            }
            dataPayment.PaymentMethod = cbFormaPag.SelectedItem.ToString();
            dataPayment.TotalPrice = orderDate.TotalPrice.ToString();
            dataPayment.InsertPayment();
            if (cbFormaPag.SelectedItem == "Installment")
            {
                dataPayment.ConsultLastIdPayment();
                dataInstallment.IdPayment = dataPayment.IdPayment;
                dataInstallment.InsertInstallment(dataPayment.InstallmentCount, Decimal.Parse(orderDate.TotalPrice.ToString()));
            }
            txtValorInstallments.Text = dataInstallment.InstallmentPrice.ToString();
            button1.Enabled = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFormaPag.SelectedItem == "Installment")
            {
                lblInstallments.Visible = true;
                txtValorInstallments.Visible = true;
                cbInstallment.Visible = true;
                label9.Visible = true;
            }
            else
            {
                cbInstallment.Visible = false;
                label9.Visible = false;
                dataPayment.InstallmentCount = 0;
                txtValorInstallments.Visible = false;
                lblInstallments.Visible = false;
            }
        }

        private void cmdCancelar_Click(object sender, EventArgs e)
        {
            orderDate.OrderId = int.Parse(orderDate.getLastOrderId().ToString());
            orderDate.DeleteLastOrder();
        }
    }
}






