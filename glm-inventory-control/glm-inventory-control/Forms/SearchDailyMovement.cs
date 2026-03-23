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
    public partial class SearchDailyMovement : Form
    {
        public SearchDailyMovement()
        {
            InitializeComponent();
        }
        Classes.GeneralData dataGeneralData = new Classes.GeneralData();

        private void cmdSearch_Click(object sender, EventArgs e)
        {
            dataGeneralData.DailyOrderDate = dateTimePicker2.Text;
            dataGridView1.DataSource = dataGeneralData.ListDailyOrders().Tables[0];
            dataGeneralData.CalculateDailyOrdersTotal();
            txtFaturamento.Text = dataGeneralData.DailyOrderTotal.ToString();
        }
    }
}


