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
    public partial class Update_Employee : Form
    {
        public Update_Employee()
        {
            InitializeComponent();
        }
        Classes.Employee dados = new Classes.Employee();
        private void Update_Employee_Load(object sender, EventArgs e)
        {
            cbName.DisplayMember = "employeeName";
            cbName.ValueMember = "idEmployee";
            cbName.DataSource = dados.List().Tables[0];
        }

        private void cbName_SelectedIndexChanged(object sender, EventArgs e)
        {
            dados.IdEmployee = int.Parse(cbName.SelectedValue.ToString());
            dados.LoadData();
            txtCargo.Text = dados.EmployeeRole;
            txtCpf.Text = dados.EmployeeCpf;
            txtDataNascimento.Text = dados.EmployeeBirthDate;
            txtEndereco.Text = dados.EmployeeAddress;
            txtPhone.Text = dados.EmployeePhone;
        }

        private void alterFunc_Click(object sender, EventArgs e)
        {
            dados.EmployeeRole = txtCargo.Text;
            dados.EmployeeCpf = txtCpf.Text;
            dados.EmployeeBirthDate = txtDataNascimento.Text;
            dados.EmployeeAddress = txtEndereco.Text;
            dados.EmployeePhone = txtPhone.Text;
            dados.UpdateEmployee();
            MessageBox.Show("Dados alterados !!");
        }
    }
}



