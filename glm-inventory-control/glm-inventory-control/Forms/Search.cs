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
    public partial class Search : Form
    {
        Classes.GeneralData dataGeneralData = new Classes.GeneralData();

        public Search()
        {
            InitializeComponent();
        }

        private void cmdSearch_Click(object sender, EventArgs e)
        {
            dataGeneralData.TargetTable = comboBox1.SelectedItem.ToString();


            dataGridView1.DataSource = dataGeneralData.ListBy().Tables[0];
        }

        private void txtSearchText_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

