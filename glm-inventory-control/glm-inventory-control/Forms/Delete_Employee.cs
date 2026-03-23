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
    public partial class Delete_Employee : Form
    {
        public Delete_Employee()
        {
            InitializeComponent();
        }
        Classes.Employee dados = new Classes.Employee();
        public void carregarTargetTable()
        {
            cbName.DisplayMember = "employeeName";
            cbName.ValueMember = "idEmployee";
            cbName.DataSource = dados.ListNotIn().Tables[0];
        }
        private void Delete_Employee_Load(object sender, EventArgs e)
        {
            carregarTargetTable();
        }

        private void cbName_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            dados.IdEmployee = int.Parse(cbName.SelectedValue.ToString());
            dados.LoadData();
            txtCargo.Text = dados.EmployeeRole;
            txtCpf.Text = dados.EmployeeCpf;
            txtDataNascimento.Text = dados.EmployeeBirthDate;
            txtEndereco.Text = dados.EmployeeAddress;
            txtPhone.Text = dados.EmployeePhone;
        }

        private void alterFunc_Click_1(object sender, EventArgs e)
        {
            dados.Delete();
            MessageBox.Show("Employee excluido !!");
            carregarTargetTable();
        }
    }
}



