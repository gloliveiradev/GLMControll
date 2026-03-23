using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GlmInventoryControl
{
    public partial class MainForm : Form
    {
        //fields 
        private Button currentButton;
        private Random random;
        private int tempIndex;
        private Form activateForm;

        public MainForm()
        {
            InitializeComponent();
            random = new Random();
            btnFechaChildForms.Visible = false;
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        //methods
        private void corPainel()
        {
        }
        private void visiblePanel()
        {
            panelRegister.Visible = false;
            painelDelete.Visible = false;
            panelUpdate.Visible = false;

        }

        private void fecharFormButton()
        {
            if (activateForm != null)
                activateForm.Close();
            Reset();
        }
        private Color SelectThemeColor()
        {
            int index = random.Next(ThemeColor.ColorList.Count);
            while (tempIndex == index)
            {
                index = random.Next(ThemeColor.ColorList.Count);
            }
            tempIndex = index;
            string color = ThemeColor.ColorList[index];
            return ColorTranslator.FromHtml(color);
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender !=null)
            {
                if(currentButton != (Button)btnSender)
                {
                    DisableButton();
                    Color color = SelectThemeColor();
                    currentButton = (Button)btnSender;
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    paneltitlebar.BackColor = color;
                    panelLogo.BackColor = ThemeColor.ChangeColorBrightness(color, -0.3);
                    panelRegister.BackColor = color;
                    painelDelete.BackColor = color;
                    panelUpdate.BackColor = color;
                    ThemeColor.PrimeiraCor = color;
                    ThemeColor.SegundaCor = ThemeColor.ChangeColorBrightness(color, -0.3);
                    btnFechaChildForms.Visible = true;
                  
                }
            }
        }

        private void DisableButton()
        {
            foreach(Control previousBtn in panelMenu.Controls)
            {
                if(previousBtn.GetType()==typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(51, 51, 76);
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }

        private void OpenChildForm(Form childForm, object btnSender)
        {
            if(activateForm!=null)
            {
                activateForm.Close();
            }
            ActivateButton(btnSender);
            activateForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.panelDesktop.Controls.Add(childForm);
            this.panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lbltitle.Text = childForm.Text;
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.CreateOrder(), sender);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            fecharFormButton();
            visiblePanel();
            ActivateButton(sender);
            panelRegister.Visible = true;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            fecharFormButton();
            visiblePanel();
            ActivateButton(sender);
            panelUpdate.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            fecharFormButton();
            visiblePanel();
            ActivateButton(sender);
            painelDelete.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            fecharFormButton();
            visiblePanel();
            OpenChildForm(new Forms.Search(), sender);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            fecharFormButton();
            visiblePanel();
            OpenChildForm(new Forms.Report(), sender);
        }

        private void btnFechaChildForms_Click(object sender, EventArgs e)
        {
            visiblePanel();
            if (activateForm != null)
                activateForm.Close();
            Reset();
        }

        private void Reset()
        {
            DisableButton();
            lbltitle.Text = "HOME";
            paneltitlebar.BackColor = Color.FromArgb(0, 150, 136);
            panelLogo.BackColor = Color.FromArgb(39, 39, 58);
            currentButton = null;
            btnFechaChildForms.Visible = false;

        }

        private void paneltitlebar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void excluFunc_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Delete_Employee(), sender);
        }

        private void ExcluProduct_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Delete_Inventory(), sender);

        }
        private void cadCustomer_Click(object sender, EventArgs e)
        {
            
            visiblePanel();
            OpenChildForm(new Forms.Register_Customer(), sender);
        }

        private void cadaSupplier_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Register_Supplier(), sender);
        }

        private void cadaEmployee_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Register_Employee(), sender);
        }

        private void cadProduct_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Register_Product(), sender);
        }

        private void cadOrder_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Register_Department(), sender);
        }

        private void AltCustomer_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.Update_Customer(), sender);
        }

        private void AltSupplier_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.Update_Supplier(), sender);
        }

        private void UpdateEmployee_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.Update_Employee(), sender);
        }

        private void UpdateProduct_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.UpdateProduct(), sender);
        }

        private void UpdateDepartment_Click(object sender, EventArgs e)
        {
            //alterarInventory
            OpenChildForm(new Forms.Update_Inventory(), sender);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.RegisterInventory(), sender);
        }

        private void ExclCustomer_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Delete_Customer(), sender);
        }

        private void excluSupplier_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Delete_Supplier(), sender);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.SearchDailyMovement(), sender);
        }

        private void cmdOrder_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Delete_Order(), sender);
        }

        private void cmdInventory_Click(object sender, EventArgs e)
        {
            visiblePanel();
            OpenChildForm(new Forms.Delete_Inventory(), sender);
        }
    }
}


