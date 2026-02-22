using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReminderApp
{
    public partial class Form1 : Form
    {
        private List<Reminder> reminders;
        public Form1()
        {
            InitializeComponent();
            reminders = new List<Reminder>();
        }
        

        private void btnAddReminders_Click(object sender, EventArgs e)
        {
            DateTime reminderDate = dTPReminderDate.Value;
            string reminderText = txtReminderText.Text.Trim();

            if (!string.IsNullOrEmpty(reminderText))
            {
                Reminder reminder = new Reminder(reminderDate, reminderText);
                reminders.Add(reminder);
                displayReminders();
                txtReminderText.Clear();
            }
            else
            {
                MessageBox.Show("Pls enter a reminder  text.");
            }
        }
        private void displayReminders()
        {
            lstReminders.Items.Clear();
            foreach (var reminder in reminders)
            {
                lstReminders.Items.Add(reminder.ToString());
            }
        }

        public class Reminder
        {
            public DateTime Date { get; set; }
            public string Text { get; set; }

            public Reminder(DateTime date, string text)
            {
                Date = date;
                Text = text;

            }
            public override string ToString()
            {
                return $"{Date}: {Text}";
            }
        }
        

        private void lstRemindres_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
