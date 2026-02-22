namespace ReminderApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dTPReminderDate = new DateTimePicker();
            label2 = new Label();
            txtReminderText = new TextBox();
            lstReminders = new ListBox();
            btnAddReminders = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 29);
            label1.Name = "label1";
            label1.Size = new Size(152, 15);
            label1.TabIndex = 0;
            label1.Text = "Select Remender Date";
            // 
            // dTPReminderDate
            // 
            dTPReminderDate.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dTPReminderDate.Location = new Point(188, 24);
            dTPReminderDate.Name = "dTPReminderDate";
            dTPReminderDate.Size = new Size(250, 21);
            dTPReminderDate.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 83);
            label2.Name = "label2";
            label2.Size = new Size(108, 15);
            label2.TabIndex = 2;
            label2.Text = "Enter Reminder";
            // 
            // txtReminderText
            // 
            txtReminderText.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtReminderText.Location = new Point(144, 81);
            txtReminderText.Name = "txtReminderText";
            txtReminderText.Size = new Size(230, 21);
            txtReminderText.TabIndex = 3;
            // 
            // lstReminders
            // 
            lstReminders.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstReminders.FormattingEnabled = true;
            lstReminders.ItemHeight = 15;
            lstReminders.Location = new Point(12, 235);
            lstReminders.Name = "lstReminders";
            lstReminders.Size = new Size(442, 139);
            lstReminders.TabIndex = 4;
            lstReminders.SelectedIndexChanged += lstRemindres_SelectedIndexChanged;
            // 
            // btnAddReminders
            // 
            btnAddReminders.BackColor = SystemColors.ButtonShadow;
            btnAddReminders.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddReminders.Location = new Point(198, 138);
            btnAddReminders.Name = "btnAddReminders";
            btnAddReminders.Size = new Size(100, 78);
            btnAddReminders.TabIndex = 5;
            btnAddReminders.Text = "Add Reminder";
            btnAddReminders.UseVisualStyleBackColor = false;
            btnAddReminders.Click += btnAddReminders_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(466, 375);
            Controls.Add(btnAddReminders);
            Controls.Add(lstReminders);
            Controls.Add(txtReminderText);
            Controls.Add(label2);
            Controls.Add(dTPReminderDate);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Reminder App";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dTPReminderDate;
        private Label label2;
        private TextBox txtReminderText;
        private ListBox lstReminders;
        private Button btnAddReminders;
    }
}
