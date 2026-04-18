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
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        // Logic for the "Add Habit" button (labeled 'Add Task' in your screenshot)
        private void btnAddHabit_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation: Check if the TextBox is empty
                if (string.IsNullOrWhiteSpace(txtHabit.Text))
                {
                    MessageBox.Show("Please enter a habit name before adding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Add the habit to the ListBox
                Habits.Items.Add(txtHabit.Text);

                // Clear the input for the next entry
                txtHabit.Clear();
                txtHabit.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Logic for the "Mark as Done" button
        private void btnMarkAsDone_Click(object sender, EventArgs e)
        {
            // Check if an item is actually selected in the ListBox
            if (Habits.SelectedIndex != -1)
            {
                int selectedIndex = Habits.SelectedIndex;
                string currentText = Habits.SelectedItem.ToString();

                // Prevent marking it as done multiple times
                if (!currentText.Contains("✅"))
                {
                    Habits.Items[selectedIndex] = currentText + " ✅";
                }
                else
                {
                    MessageBox.Show("This habit is already completed!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a habit from the list to mark as done.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Habits_TextChanged(object sender, EventArgs e)
        {

        }

        private void HabitTrackerForm_Load(object sender, EventArgs e)
        {

        }
    }
}