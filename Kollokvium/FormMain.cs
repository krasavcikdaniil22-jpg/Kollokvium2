using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kollokvium
{
    public partial class FormMain : Form
    {
        const int ticketPrice = 300; //Цена одного билета
        const int MaxSessions = 100; //Макс сеансов

        string[] sessionTimes = new string[MaxSessions];
        int[] totalSeats = new int[MaxSessions];
        int[] freeSeats = new int[MaxSessions];
        int[] soldPerSessions = new int[MaxSessions];

        int sessionCount = 0;
        int revenue = 0;
        int totalSold = 0;

        public FormMain()
        {
            InitializeComponent();
            SetupListView();
        }

        private void SetupListView()
        {
            lvSessions.Columns.Clear();
            lvSessions.Columns.Add("Время", 120);
            lvSessions.Columns.Add("Свободно мест", 150);
            lvSessions.Columns.Add("Всего мест", 150);
        }

        private void RefreshSessions()
        {
            lvSessions.Items.Clear();

            for(int i = 0;i<sessionCount;i++)
            {
                ListViewItem item = new ListViewItem(sessionTimes[i]);

                item.SubItems.Add(freeSeats[i].ToString());
                item.SubItems.Add(totalSeats[i].ToString());

                item.Tag = i;
                lvSessions.Items.Add(item);
            }
        }

        private void AddSession()
        {
            string time = txtTime.Text;

            int seats = int.Parse(txtSeats.Text);

            sessionTimes[sessionCount] = time;

            totalSeats[sessionCount] = seats;
            freeSeats[sessionCount] = seats;
            soldPerSessions[sessionCount] = 0;
            sessionCount++;

            RefreshSessions();

            txtTime.Clear();
            txtSeats.Clear();
        }

        private void BookTickets()
        {
            if(lvSessions.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите сеанс!");
                return;
            }

            int index = (int)lvSessions.SelectedItems[0].Tag;
            int tickets = int.Parse(txtTickets.Text);
            if (tickets > freeSeats[index])
            {
                MessageBox.Show("Недостаточно свободных мест!");
                return;
            }

            freeSeats[index] -= tickets;
            soldPerSessions[index] += tickets;
            totalSold += tickets;
            revenue += tickets * ticketPrice;

            RefreshSessions();
            UpdateStatistics();
            
            txtTickets.Clear();
            MessageBox.Show("Билеты забронированы!");
        }

        private void UpdateStatistics()
        {
            lblRevenue.Text = $"Выручка: {revenue} руб";
            lblSold.Text = $"Продано билетов: {totalSold}";
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void btnAddSession_Click(object sender, EventArgs e)
        {
            AddSession();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            BookTickets();
        }
    }
}
