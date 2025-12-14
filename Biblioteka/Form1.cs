using System.Data.OleDb;
using System.Data;
using System.Windows.Forms;
using System.Windows;
using Microsoft.Toolkit.Uwp.Notifications;


namespace Biblioteka
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();


        }

        public string userKod = "";
        public string userName = "";
        public string userStatus = "";

        private void button1_Click(object sender, EventArgs e)
        {
            Books books = new Books();
            books.userKod = userKod;
            books.Show();

        }

        public string connectionString = @$"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {Environment.CurrentDirectory}\Библиотека.accdb";

        public void ChechEvent()
        {
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getEvents = new OleDbCommand($"SELECT * FROM [Мероприятия]", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getEvents);
            DataTable events = new DataTable();
            adapter.Fill(events);

            getEvents.Dispose();
            connection.Close();

            if (events.Rows.Count > 0)
            {
                for (int i = 0; i < events.Rows.Count; i++)
                {
                    DateTime eventDate = Convert.ToDateTime(events.Rows[i][3]);
                    DateTime date = DateTime.Now.Date.AddDays(1);
                    if (date == eventDate)
                    {
                        ShowMessage($"Завтра, {eventDate.ToShortDateString()} г., в {events.Rows[i][4].ToString()} " +
                            $" состоится мероприятие {events.Rows[i][1].ToString()}");
                    }
                }
            }
        }

        public void ShowMessage(string message)
        {

            NotifyIcon notifyIcon = new NotifyIcon();
            notifyIcon.Visible = true;
            notifyIcon.Icon = System.Drawing.SystemIcons.Information;
            notifyIcon.ShowBalloonTip(3000, "Учет книжного фонда Острогожской районной библиотеки", message, ToolTipIcon.Info);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Events events = new Events();
            events.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ChechEvent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Readers readers = new Readers();
            readers.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            History history = new History();
            history.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ShowMessage("Завтра состоится мероприятие");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Sprav sprav = new Sprav();
            sprav.Show();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {

            NotifyIcon notifyIcon = new NotifyIcon();
            notifyIcon.Visible = true;
            notifyIcon.Icon = System.Drawing.SystemIcons.Information;
            notifyIcon.ShowBalloonTip(3000, "Учет книжного фонда Острогожской районной библиотеки", "message", ToolTipIcon.Info);
        }

        private void button7_Click_2(object sender, EventArgs e)
        {
            Users users = new Users();
            users.Show();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
