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
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaskName.Text))
            {
                MessageBox.Show("Task name cannot be empty!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string priority = cmbPriority.SelectedItem?.ToString() ?? "Low";
            lstTasks.Items.Add($"[{priority}] {txtTaskName.Text}");
            txtTaskName.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e) => lstTasks.Items.Clear();

        
    }
}
