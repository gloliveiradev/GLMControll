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
    public partial class Register_Employee : Form
    {
        public Register_Employee()
        {
            InitializeComponent();
        }
        Classes.Employee dataFunc = new Classes.Employee();
        private void cmdRegister_Click(object sender, EventArgs e)
        {
            dataFunc.EmployeeCpf = txtCpf.Text;
            dataFunc.EmployeeName = txtNameFunc.Text;
            dataFunc.EmployeeBirthDate = dateTimePicker1.Text;
            dataFunc.EmployeeAddress = txtEndereco.Text;
            dataFunc.EmployeePhone = txtPhone.Text;
            dataFunc.EmployeeRole = txtCargo.Text;

            dataFunc.InsertEmployee();
            MessageBox.Show("Employee inserido com sucesso");
            txtCargo.Text = "";
            txtCpf.Text = "";
            dateTimePicker1.Text = "";
            txtEndereco.Text = "";
            txtNameFunc.Text = "";
            txtPhone.Text = "";
        }
    }
}


