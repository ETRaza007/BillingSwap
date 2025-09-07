using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BillSwap
{
    public partial class DashboardNew: Form
    {
        DashBoardN Dashnew;
        AddGroup Cates;
        AddProducts product;
        Purchases purchases;
        AddBrand brand;
        Sales sales;
        Supplier supplier;
        
        public DashboardNew()
        {
            InitializeComponent();
        }

        private void DashboardNew_Load(object sender, EventArgs e)
        {
            if (Dashnew == null)
            {
                Dashnew = new DashBoardN();
                Dashnew.FormClosed += Dashboard_FormClosed;
                Dashnew.MdiParent = this;
                Dashnew.Show();
                Dashnew.Dock = DockStyle.Fill;
            }
            else
            {
                Dashnew.Activate();
            }
        }
        bool menuExpand = false;
        private void menuTransition_Tick(object sender, EventArgs e)
        {
            if(menuExpand == false)
            {
                menuMaster.Height += 10;
                if(menuMaster.Height >= 185)
                {
                    TMaster.Stop();
                    menuExpand = true;
                    CloseInventry();
                }
            }
            else
            {
                menuMaster.Height -= 10;
                if (menuMaster.Height <= 50)
                {
                    TMaster.Stop();
                    menuExpand = false;
                }
            }
        }

        
        bool SidebarExpand = true;
        private void SidebarTrans_Tick(object sender, EventArgs e)
        {
            int step = 7;

            if (SidebarExpand)
            {
                Sidebarpanel.Width -= step;
                if (Sidebarpanel.Width <= 60)
                {
                    SidebarExpand = false;
                    SidebarTrans.Stop();
                }
            }
            else
            {
                Sidebarpanel.Width += step;
                if (Sidebarpanel.Width >= 280)
                {
                    SidebarExpand = true;
                    SidebarTrans.Stop();
                }
            }
        }

        private void btnhum_Click(object sender, EventArgs e)
        {
            SidebarTrans.Start();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            SystemSounds.Asterisk.Play();
            DialogResult dg = MessageBox.Show("Do you want to close this application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dg == DialogResult.Yes)
            {
                this.Close();
            }
        }

        bool inexpand = false;
        private void inventry_Tick(object sender, EventArgs e)
        {
            if (inexpand == false)
            {
                menuInventry.Height += 10;
                if (menuInventry.Height >= 185)
                {
                    TInventry.Stop();
                    inexpand = true;
                    CloseMaster();
                }
            }
            else
            {
                menuInventry.Height -= 10;
                if (menuInventry.Height <= 50)
                {
                    TInventry.Stop();
                    inexpand = false;
                }
            }
        }

        private void btnInvty_Click(object sender, EventArgs e)
        {
            TInventry.Start();
        }

        private void btnproduct_Click_1(object sender, EventArgs e)
        {
            TMaster.Start();
        }

        private void btndashboard_Click(object sender, EventArgs e)
        {
            if(Dashnew == null)
            {
                Dashnew = new DashBoardN();
                Dashnew.FormClosed += Dashboard_FormClosed;
                Dashnew.MdiParent = this;
                Dashnew.Show();
                Dashnew.Dock = DockStyle.Fill;
            }
            else
            {
                Dashnew.Activate();
            }
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Dashnew = null;
            
        }

        private void btnAddCate_Click(object sender, EventArgs e)
        {
            if (Cates == null)
            {
                Cates = new AddGroup();
                Cates.FormClosed += Cates_FormClosed;
                Cates.MdiParent = this;
                Cates.Dock = DockStyle.Fill;
                Cates.Show();
            }
            else
            {
                Cates.Activate();
            }
        }

        private void Cates_FormClosed(object sender, FormClosedEventArgs e)
        {
            Cates = null;
        }

        private void btnAddPro_Click(object sender, EventArgs e)
        {
            if (product == null)
            {
                product = new AddProducts();
                product.FormClosed += product_FormClosed;
                product.MdiParent = this;
                product.Dock = DockStyle.Fill;
                product.Show();
            }
            else
            {
                product.Activate();
            }
        }

        private void product_FormClosed(object sender, FormClosedEventArgs e)
        {
            product = null;
        }

      

        private void purchases_FormClosed(object sender, FormClosedEventArgs e)
        {
            purchases = null;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want to log out?",
                                          "Confirmation",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question))
            {

                this.Hide();  // hide current form (Dashboard)
                LogIN login = new LogIN();
                login.Show();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (brand == null)
            {
                brand = new AddBrand();
                brand.FormClosed += brand_FormClosed;
                brand.MdiParent = this;
                brand.Dock = DockStyle.Fill;
                brand.Show();
            }
            else
            {
                brand.Activate();
            }
        }
        private void brand_FormClosed(object sender, FormClosedEventArgs e)
        {
            brand = null;
        }

       

        private void btnsupplier_Click(object sender, EventArgs e)
        {
            if (supplier == null)
            {
                supplier = new Supplier();
                supplier.FormClosed += supplier_FormClosed;
                supplier.MdiParent = this;
                supplier.Dock = DockStyle.Fill;
                supplier.Show();
            }
            else
            {
                supplier.Activate();
            }
        }

        private void supplier_FormClosed(object sender, FormClosedEventArgs e)
        {
            supplier = null;
        }      

        private void button2_FormClosed(object sender, FormClosedEventArgs e)
        {
            sales = null;
        }        

       

        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void button11_Click(object sender, EventArgs e)
        {
           
        }

        private void btnpuchase_Click(object sender, EventArgs e)
        {
            if (purchases == null)
            {
                purchases = new Purchases();
                purchases.FormClosed += purchases_FormClosed;
                purchases.MdiParent = this;
                purchases.Dock = DockStyle.Fill;
                purchases.Show();
            }
            else
            {
                purchases.Activate();
            }
        }

        private void Searchpuchase_Click(object sender, EventArgs e)
        {
          
        }
        private void mgtproduct_FormClosed(object sender, FormClosedEventArgs e)
        {
           
        }

        private void Searchsupply_Click(object sender, EventArgs e)
        {
           
            
        }

       
        private void btnsales_Click(object sender, EventArgs e)
        {
            if (sales == null)
            {
                sales = new Sales();
                sales.FormClosed += button2_FormClosed;
                sales.MdiParent = this;
                sales.Dock = DockStyle.Fill;
                sales.Show();
            }
            else
            {
                sales.Activate();
            }
        }

        

        private void searchsales_Click(object sender, EventArgs e)
        {

        }
       

       
       
        private void CloseMaster()
        {
            if (menuExpand)
            {
                menuMaster.Height = 35;
                menuExpand = false;
            }
        }
        private void CloseInventry()
        {
            if (inexpand)
            {
                menuInventry.Height = 35;
                inexpand = false;
            }
        }
    }
    
}
