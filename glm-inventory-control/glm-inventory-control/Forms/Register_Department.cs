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
    public partial class Register_Department : Form
    {
        public Register_Department()
        {
            InitializeComponent();
        }
        Classes.Department dataDepartment = new Classes.Department();
        private void cmdRegister_Click(object sender, EventArgs e)
        {
            dataDepartment.DepartmentName = txtDepartmentName.Text;
            dataDepartment.InsertDepartment();
            txtDepartmentName.Text = "";
            MessageBox.Show("Department incluído com sucesso");
            txtDepartmentName.Clear();
        }
    }
}


