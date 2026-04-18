using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VICEDO_IT201_LABACT2_MIDTERM
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            // Setting values via code ensures they are exactly what the rubric asks for
            this.Text = "About the System";
            lblSystemName.Text = "Productivity & Habit Tracker MDI System";
            lblDeveloper.Text = "Developer: Patrick D. Vicedo";
            lblVersion.Text = "Version: 1.0.0 (Midterm)";
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}
