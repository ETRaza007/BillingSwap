using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BillSwap
{
    public partial class CompCr: Form
    {
        public CompCr()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DashboardNew objj = new DashboardNew();
            objj.Show();
            this.Hide();
        }

        private void pictureClose_Click(object sender, EventArgs e)
        {
            DialogResult dg = MessageBox.Show("Do you want to close this application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dg == DialogResult.Yes)
            {
                LogIN lg = new LogIN();
                lg.Show();
                this.Hide();
            }
        }
    }
}
