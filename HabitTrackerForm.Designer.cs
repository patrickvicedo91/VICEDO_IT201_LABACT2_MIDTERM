namespace VICEDO_IT201_LABACT2_MIDTERM
{
    partial class HabitTrackerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtHabit = new System.Windows.Forms.TextBox();
            this.btnAddButton = new System.Windows.Forms.Button();
            this.btnMarkDone = new System.Windows.Forms.Button();
            this.Habits = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Habit:";
            // 
            // txtHabit
            // 
            this.txtHabit.Location = new System.Drawing.Point(69, 12);
            this.txtHabit.Name = "txtHabit";
            this.txtHabit.Size = new System.Drawing.Size(289, 22);
            this.txtHabit.TabIndex = 1;
            // 
            // btnAddButton
            // 
            this.btnAddButton.Location = new System.Drawing.Point(15, 52);
            this.btnAddButton.Name = "btnAddButton";
            this.btnAddButton.Size = new System.Drawing.Size(165, 31);
            this.btnAddButton.TabIndex = 5;
            this.btnAddButton.Text = "Add Task";
            this.btnAddButton.UseVisualStyleBackColor = true;
            this.btnAddButton.Click += new System.EventHandler(this.btnAddHabit_Click);
            // 
            // btnMarkDone
            // 
            this.btnMarkDone.Location = new System.Drawing.Point(186, 52);
            this.btnMarkDone.Name = "btnMarkDone";
            this.btnMarkDone.Size = new System.Drawing.Size(172, 31);
            this.btnMarkDone.TabIndex = 6;
            this.btnMarkDone.Text = "Mark as Done";
            this.btnMarkDone.UseVisualStyleBackColor = true;
            this.btnMarkDone.Click += new System.EventHandler(this.btnMarkAsDone_Click);
            // 
            // Habits
            // 
            this.Habits.FormattingEnabled = true;
            this.Habits.ItemHeight = 16;
            this.Habits.Location = new System.Drawing.Point(15, 101);
            this.Habits.Name = "Habits";
            this.Habits.Size = new System.Drawing.Size(343, 116);
            this.Habits.TabIndex = 7;
            // 
            // HabitTrackerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 244);
            this.Controls.Add(this.Habits);
            this.Controls.Add(this.btnMarkDone);
            this.Controls.Add(this.btnAddButton);
            this.Controls.Add(this.txtHabit);
            this.Controls.Add(this.label1);
            this.Name = "HabitTrackerForm";
            this.Text = "Habit Tracker Form";
            this.Load += new System.EventHandler(this.HabitTrackerForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtHabit;
        private System.Windows.Forms.Button btnAddButton;
        private System.Windows.Forms.Button btnMarkDone;
        private System.Windows.Forms.ListBox Habits;
    }
}