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
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
            // Step 1: Ensure the form is set as an MDI Container via code just in case
            this.IsMdiContainer = true;
        }

        // --- STEP 7: PREVENT DUPLICATE INSTANCES ---
        // This helper method checks if a form is already open before creating a new one.
        private void ShowForm(Form childForm)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm.GetType() == childForm.GetType())
                {
                    openForm.Activate(); // Bring the existing form to the front
                    return;
                }
            }
            childForm.MdiParent = this; // Set this dashboard as the parent
            childForm.Show();
        }

        // --- STEP 5: MENU & TOOLSTRIP CLICK EVENTS ---

        // Dashboard / ToolStrip Buttons
        private void plannerToolStripButton_Click(object sender, EventArgs e) => ShowForm(new DailyPlannerForm());
        private void habitsToolStripButton_Click(object sender, EventArgs e) => ShowForm(new HabitTrackerForm());
        private void notesToolStripButton_Click(object sender, EventArgs e) => ShowForm(new NotesForm());
        private void timerToolStripButton_Click(object sender, EventArgs e) => ShowForm(new FocusTimerForm());
        private void aboutToolStripButton_Click(object sender, EventArgs e) => ShowForm(new AboutForm());

        // Window Arrangement (MDI Layout Functions)
        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.Cascade);
        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileHorizontal);
        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileVertical);

        // Exit
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();
    }
}
