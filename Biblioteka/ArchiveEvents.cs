using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Biblioteka
{
    public partial class ArchiveEvents : Form
    {
        public ArchiveEvents()
        {
            InitializeComponent();
        }

        Events eventsForm = new Events();


        public void LoadData()
        {
            string connectionString = eventsForm.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getEvents = new OleDbCommand($"SELECT * FROM [Архив мероприятий]", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getEvents);
            DataTable events = new DataTable();
            adapter.Fill(events);

            connection.Close();

            dataGridView1.DataSource = events;

        }

        private void ArchiveEvents_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void архивМероприятийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

            eventsForm.Show();
        }

        private void выйтиИзПриложенияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getEvents = new OleDbCommand($"SELECT * FROM [Архив мероприятий] " +
                    $"WHERE ([Наименование мероприятия] LIKE '%{textBox1.Text}%') OR ([Дата] LIKE '%{textBox1.Text}%')", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getEvents);
                DataTable events = new DataTable();
                adapter.Fill(events);

                connection.Close();

                dataGridView1.DataSource = events;
            }
            else
            {
                LoadData();
            }
        }

        private void участникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sprav sprav = new Sprav();
            sprav.Show();

            sprav.tabControl1.SelectTab(0);
        }

        private void видыМероприятийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sprav sprav = new Sprav();
            sprav.Show();

            sprav.tabControl1.SelectTab(1);

        }

        private void внешниеОрганизацииToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sprav sprav = new Sprav();
            sprav.Show();

            sprav.tabControl1.SelectTab(2);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
            textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();


        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            groupBox3.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string connectionString = eventsForm.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);


            OleDbCommand getEvents = new OleDbCommand($"UPDATE [Архив мероприятий] SET " +
                $"[Состоялось]='{comboBox7.Text}', " +
                $"[Количество участников]={textBox4.Text}, " +
                $"[Средняя оценка]={textBox5.Text} " +
                $"WHERE [№ п/п]={textBox2.Text}", connection);

            connection.Open();
            getEvents.ExecuteNonQuery();
            connection.Close();

            MessageBox.Show("Мероприятие успешно обновлено", "Календарь мероприятий");
            groupBox3.Visible = false;

            LoadData();
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back)
            {
                e.Handled = false; // Оставить символ (пропустить ввод)
            }
            else
            {
                e.Handled = true;  // Запретить ввод (отбросить символ)
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем Backspace (код 8)
            if (e.KeyChar == (char)Keys.Back)
            {
                e.Handled = false;
                return;
            }

            // Разрешаем только цифры
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            // Разрешаем точку, но только если её ещё нет в тексте
            if (e.KeyChar == '.')
            {
                // Проверяем, есть ли уже точка в текущем тексте
                if (!textBox3.Text.Contains('.'))
                {
                    e.Handled = false; // Разрешить ввод точки
                }
                else
                {
                    e.Handled = true;  // Запретить вторую точку
                }
                return;
            }

            // Всё остальное запрещаем
            e.Handled = true;
        }

        private void выйтиИзПользователяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

            eventsForm.Hide();

            Auth auth   = new Auth();
            auth.Show();
        }
    }
}
