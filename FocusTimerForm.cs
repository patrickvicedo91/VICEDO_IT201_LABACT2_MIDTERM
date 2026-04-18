using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace VICEDO_IT201_LABACT2_MIDTERM
{
    public partial class FocusTimerForm : Form
    {
        // 1. You must declare this variable at the class level so 
        // both the Button and the Timer can see it.
        private int timeLeft;

        public FocusTimerForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that the input is a number and is greater than zero
                if (int.TryParse(txtMinutes.Text, out int minutes) && minutes > 0)
                {
                    timeLeft = minutes * 60;

                    // Display initial time immediately
                    UpdateDisplay();

                    timer1.Start();
                }
                else
                {
                    // Using a specific message for zero/negative or non-numeric input
                    throw new FormatException("Please enter a valid number of minutes (greater than 0).");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                UpdateDisplay();
            }
            else
            {
                timer1.Stop();
                lblTimerDisplay.Text = "00:00";
                MessageBox.Show("Focus session complete!", "Timer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Helper method to keep the display logic in one place
        private void UpdateDisplay()
        {
            int mins = timeLeft / 60;
            int secs = timeLeft % 60;
            lblTimerDisplay.Text = string.Format("{0:D2}:{1:D2}", mins, secs);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}