using Microsoft.Office.Interop.Word;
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
using Word = Microsoft.Office.Interop.Word;


namespace Biblioteka
{
    public partial class Events : Form
    {
        public Events()
        {
            InitializeComponent();
        }


        public string userKod = "";
        public string userName = "";
        public string userStatus = "";

        public string connectionString = @$"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {Environment.CurrentDirectory}\Библиотека.accdb";

        void CheckEventActual()
        {
            if (dataGridView1.Rows.Count > 0)
            {
                bool liquidEvent = false;
                string liquidEvents = "";
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    DateTime dateEvent = Convert.ToDateTime(dataGridView1.Rows[i].Cells[4].Value.ToString());
                    if (dateEvent < DateTime.Now)
                    {
                        liquidEvent = true;
                        liquidEvents = $" {dataGridView1.Rows[i].Cells[0].Value.ToString()}";
                        OleDbConnection connection = new OleDbConnection(connectionString);


                        OleDbCommand command = new OleDbCommand($"INSERT INTO [Архив мероприятий] ([Наименование мероприятия], " +
                            $"[Вид мероприятия], [Тематика], [Дата], [Время], [Аудитория], [Аннотация], " +
                            $"[Состоялось], [Количество участников], [Средняя оценка]) " +
                            $"VALUES (" +
                            $"'{dataGridView1.Rows[i].Cells[1].Value.ToString()}', " +
                            $"'{dataGridView1.Rows[i].Cells[2].Value.ToString()}', " +
                            $"'{dataGridView1.Rows[i].Cells[3].Value.ToString()}', " +
                            $"'{dataGridView1.Rows[i].Cells[4].Value.ToString()}', " +
                            $"'{dataGridView1.Rows[i].Cells[5].Value.ToString()}', " +
                            $"'{dataGridView1.Rows[i].Cells[6].Value.ToString()}', " +
                            $"'{dataGridView1.Rows[i].Cells[7].Value.ToString()}', " +
                            $"'{dataGridView1.Rows[i].Cells[8].Value.ToString()}', " +
                            $"'указать', " +
                            $"0, " +
                            $"0" +
                            $")", connection);

                        try
                        {
                            connection.Open();
                            command.ExecuteNonQuery();
                            connection.Close();

                            connection.Open();
                            OleDbCommand deleteFromEventList = new OleDbCommand($"DELETE FROM [Мероприятия] " +
                                $"WHERE [№ п/п]={dataGridView1.Rows[i].Cells[0].Value.ToString()}", connection);
                            deleteFromEventList.ExecuteNonQuery();
                            connection.Close();

                            i = 0;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());

                            try
                            {
                                string textToAppend = $"{DateTime.Now.ToString()}: " + ex.Message;
                                string filePath = "loge.txt";
                                File.AppendAllText(filePath, textToAppend + Environment.NewLine);
                            }
                            catch { }
                        }

                    }
                }
                if (liquidEvent == true)
                {
                    MessageBox.Show("Мероприятия №№" + liquidEvents + " были перенесены в архив. Не забудьте подвести по ним итоги!",
                        "Календарь мероприятий");
                }
            }
        }

        void CheckDateEvent()
        {
            if (dataGridView1.Rows.Count > 0)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    try
                    {
                        DateTime eventDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[4].Value.ToString());
                        DateTime date1 = DateTime.Now.Date.AddDays(1);
                        DateTime date2 = DateTime.Now.Date.AddDays(3);
                        DateTime date3 = DateTime.Now.Date.AddDays(10);

                        if (eventDate < date3 && eventDate > DateTime.Now)
                        {
                            dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.DarkSeaGreen;
                        }
                        if (eventDate < date2 && eventDate > DateTime.Now)
                        {
                            dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.ForestGreen;
                        }
                        if (date1 == eventDate && eventDate > DateTime.Now)
                        {
                            dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.GreenYellow;
                        }

                        if (eventDate < DateTime.Now)
                        {
                            dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.DimGray;
                        }


                    }
                    catch { };
                }
            }
        }

        public void LoadData()
        {

            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Мероприятия]", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            dataGridView1.DataSource = books;

            CheckDateEvent();
        }

        public void ReplaceWordStub(string stubToReplace, string text, Word.Document wordDocument)
        {
            var range = wordDocument.Content;
            range.Find.ClearFormatting();
            range.Find.Execute(FindText: stubToReplace, ReplaceWith: text);
        }

        private void Events_Load(object sender, EventArgs e)
        {
            LoadData();

            //CheckEventActual();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {

                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Мероприятия] WHERE " +
                    $"([Наименование мероприятия] LIKE '%{textBox1.Text}%') OR ([Дата] LIKE '%{textBox1.Text}%') OR" +
                    $"([Аудитория] LIKE '%{textBox1.Text}%')", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
            else
            {
                LoadData();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Text = "Добавление мероприятия";


            OleDbConnection connection = new OleDbConnection(connectionString);

            {
                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT DISTINCT [Тематика] FROM [Мероприятия]", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                comboBox2.Items.Clear();
                for (int i = 0; i < books.Rows.Count; i++)
                {
                    comboBox2.Items.Add(books.Rows[i][0].ToString());
                }
            }


            {
                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT DISTINCT [Название] FROM [Виды мероприятий]", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                comboBox3.Items.Clear();
                for (int i = 0; i < books.Rows.Count; i++)
                {
                    comboBox3.Items.Add(books.Rows[i][0].ToString());
                }
            }

            panel2.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (groupBox1.Text == "Просмотр мероприятия")
            {
                panel2.Visible = false;
            }
            if (groupBox1.Text == "Добавление мероприятия")
            {

                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand addEvent = new OleDbCommand("INSERT INTO [Мероприятия] " +
                    "([Наименование мероприятия], [Вид мероприятия], [Тематика] [Дата], [Время], [Аудитория], [Аннотация]) VALUES " +
                    $"('{textBox3.Text}', '{comboBox3.Text}', '{comboBox2.Text}', '{dateTimePicker1.Value.ToShortDateString()}', " +
                    $"'{textBox4.Text}:{textBox5.Text}', '{comboBox1.Text}', '{textBox6.Text}')", connection);

                try
                {
                    connection.Open();
                    addEvent.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Мероприятие успешно добавлено");
                    panel2.Visible = false;

                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            else
            {

                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand updateEvent = new OleDbCommand("UPDATE [Мероприятия] SET " +
                    $"[Наименование мероприятия]='{textBox3.Text}', " +
                    $"[Вид мероприятия]='{comboBox2.Text}', " +
                    $"[Тематика]='{comboBox2.Text}', " +
                    $"[Дата]='{dateTimePicker1.Value.ToShortDateString()}', " +
                    $"[Время]='{textBox4.Text}:{textBox5.Text}', " +
                    $"[Аудитория]='{comboBox1.Text}', " +
                    $"[Аннотация]='{textBox6.Text}' " +
                    $"WHERE [№ п/п]={textBox2.Text}", connection);

                try
                {
                    connection.Open();
                    updateEvent.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Мероприятие успешно изменено");
                    panel2.Visible = false;

                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                string time = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[5].Value.ToString();
                string[] str = time.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);


                textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
                textBox4.Text = str[0];
                textBox5.Text = str[1];
                comboBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
                comboBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[3].Value.ToString();
                dateTimePicker1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
                comboBox1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[6].Value.ToString();
                textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[7].Value.ToString();


                groupBox1.Text = "Редактирование мероприятия";
                panel2.Visible = true;
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                string time = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
                string[] str = time.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);


                textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
                textBox4.Text = str[0];
                textBox5.Text = str[1];
                comboBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
                dateTimePicker1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[3].Value.ToString();
                comboBox1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[5].Value.ToString();
                textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[6].Value.ToString();

                groupBox1.Text = "Редактирование мероприятия";
                panel2.Visible = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double kodBook = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString());

            DialogResult res = MessageBox.Show($"Вы действительно хотите удалить мероприятие №{kodBook}?",
                "Удаление мероприятия", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (res == DialogResult.OK)
            {
                //Открываем соединение с базой данных

                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand deleteData = new OleDbCommand($"DELETE FROM [Мероприятия] WHERE [№ п/п]={kodBook.ToString()}", connection);

                try
                {
                    connection.Open();
                    deleteData.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Запись удалена!");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка. Запись не удалена. Код ошибки:" + ex.Message.ToString());
                }

            }
        }

        private void наГлавнуюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar)) return;
            else
                e.Handled = true;
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar)) return;
            else
                e.Handled = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                Random random = new Random();
                string broshyra = "";

                if (textBox3.Text == "Ночь сказок")
                {
                    broshyra = random.Next(7, 9).ToString();
                }
                else
                {
                    broshyra = random.Next(1, 6).ToString();
                }
                var wordApp = new Word.Application();
                wordApp.Visible = false;
                string templatePathObj = @AppDomain.CurrentDomain.BaseDirectory + @$"export\Брошюра{broshyra}.dotx";

                var wordDocument = wordApp.Documents.Open(templatePathObj);

                ReplaceWordStub("{category}", comboBox1.Text, wordDocument);
                ReplaceWordStub("{date}", dateTimePicker1.Value.ToLongDateString(), wordDocument);
                ReplaceWordStub("{time}", $"{textBox4.Text}:{textBox5.Text}", wordDocument);
                ReplaceWordStub("{name}", textBox3.Text, wordDocument);
                ReplaceWordStub("{desc}", textBox6.Text, wordDocument);

                MessageBox.Show("Брошюра успешно создана", "Острогожская районная библиотека");
                panel2.Visible = false;
                wordApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                LoadData();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                string customFormat = DateTime.Now.ToString("yyyy-mm-dd");
                string nowDate = DateTime.Now.ToShortDateString();

                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Мероприятия] " +
                    $"WHERE ([Аудитория] LIKE '%школ%') OR ([Аудитория] LIKE '%дет%')", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;

                CheckDateEvent();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Мероприятия] " +
                $"WHERE ([Аудитория] LIKE '%студен%')", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            dataGridView1.DataSource = books;

            CheckDateEvent();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Мероприятия] " +
                $"WHERE ([Аудитория] LIKE '%18+%') OR ([Аудитория] LIKE '%взросл%')", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            dataGridView1.DataSource = books;

            CheckDateEvent();
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Мероприятия] " +
                $"WHERE ([Аудитория] LIKE '%Все желающие%') OR ([Аудитория] LIKE '%Все категории%')", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            dataGridView1.DataSource = books;

            CheckDateEvent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                string time = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
                string[] str = time.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);


                textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
                textBox4.Text = str[0];
                textBox5.Text = str[1];
                comboBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
                dateTimePicker1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[3].Value.ToString();
                comboBox1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[5].Value.ToString();
                textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[6].Value.ToString();


                groupBox1.Text = "Редактирование мероприятия";
                panel2.Visible = true;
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

        private void tabPage2_Enter(object sender, EventArgs e)
        {

            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getEvent = new OleDbCommand($"SELECT * FROM [Мероприятия] WHERE ([Дата] LIKE '%.{DateTime.Now.ToString("yyyy")}')", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getEvent);
            DataTable events = new DataTable();
            adapter.Fill(events);

            connection.Close();

            dataGridView2.Rows.Clear();
            for (int i = 0; i < events.Rows.Count; i++)
            {
                dataGridView2.Rows.Add();
                dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[0].Value = events.Rows[i][0].ToString();
                dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[1].Value = events.Rows[i][1].ToString();

                DateTime dateEvent = Convert.ToDateTime(events.Rows[i][4].ToString());
                string monate = dateEvent.ToString("MMMM");
                switch (monate)
                {
                    case "январь":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[2].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "февраль":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[3].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "март":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[4].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "апрель":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[5].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "май":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[6].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "июнь":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[7].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "июль":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[8].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "август":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[9].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "сентябрь":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[10].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "октябрь":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[1].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "ноябрь":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[12].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                    case "декабрь":
                        dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[13].Value = (Convert.ToDateTime(events.Rows[i][4].ToString())).ToString("d");
                        break;
                }
            }
            if (dataGridView2.Rows.Count>0)
            {
                //Выделение ближайших мероприятий
                string nowMonate = DateTime.Now.ToString("MMMM");
                int nowMonateNumber = 0;
                switch (nowMonate)
                {
                    case "январь":
                        nowMonateNumber = 2; break;
                    case "февраль":
                        nowMonateNumber = 3; break;
                    case "март":
                        nowMonateNumber = 4; break;
                    case "апрель":
                        nowMonateNumber = 5; break;
                    case "май":
                        nowMonateNumber = 6; break;
                    case "июнь":
                        nowMonateNumber = 7; break;
                    case "июль":
                        nowMonateNumber = 8; break;
                    case "август":
                        nowMonateNumber = 9; break;
                    case "сентябрь":
                        nowMonateNumber = 10; break;
                    case "октябрь":
                        nowMonateNumber = 11; break;
                    case "ноябрь":
                        nowMonateNumber = 12; break;
                    case "декабрь":
                        nowMonateNumber = 13; break;
                }

                try
                {
                    for (int i = 0; i < dataGridView2.Rows.Count; i++)
                    {
                        //if (dataGridView2.Rows[i].Cells[nowMonateNumber].Value.ToString().Length > 0)
                        //{
                        //    dataGridView2.Rows[i].DefaultCellStyle.BackColor = Color.GreenYellow;
                        //}
                    }
                }
                catch (Exception ex)
                {
                    try
                    {
                        string textToAppend = $"{DateTime.Now.ToString()}: " + ex.Message;
                        string filePath = "loge.txt";
                        File.AppendAllText(filePath, textToAppend + Environment.NewLine);
                    }
                    catch { }
                }
            }
            
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show((Convert.ToDateTime(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString()).ToString("MMMM")));

            CheckDateEvent();
        }

        private void dataGridView2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //Раскраска столбцов dataGridView
            {
                // Проверяем, что строка и столбец в допустимом диапазоне
                if (e.RowIndex < 0) return;
                if (e.ColumnIndex < 2 || e.ColumnIndex > 13) return;

                // Определяем цвет по чётности номера столбца
                if ((e.ColumnIndex - 2) % 2 == 0) // Чётные позиции в диапазоне (2, 4, 6, ...)
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                }
                else // Нечётные позиции в диапазоне (3, 5, 7, ...)
                {
                    e.CellStyle.BackColor = Color.Beige;
                }
            }
        }


        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.Rows.Count > 0)
            {

                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getEvent = new OleDbCommand($"SELECT * FROM [Мероприятия] " +
                    $" WHERE ([№ п/п]={dataGridView2.Rows[dataGridView2.CurrentCell.RowIndex].Cells[0].Value.ToString()})", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getEvent);
                DataTable events = new DataTable();
                adapter.Fill(events);

                connection.Close();

                string time = events.Rows[0][5].ToString();
                string[] str = time.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);


                textBox2.Text = events.Rows[0][0].ToString();
                textBox3.Text = events.Rows[0][1].ToString();
                textBox4.Text = str[0];
                textBox5.Text = str[1];
                comboBox3.Text = events.Rows[0][2].ToString();
                comboBox2.Text = events.Rows[0][3].ToString();
                dateTimePicker1.Text = events.Rows[0][4].ToString();
                comboBox1.Text = events.Rows[0][6].ToString();
                textBox6.Text = events.Rows[0][7].ToString();


                groupBox1.Text = "Редактирование мероприятия";

                panel2.Visible = true;
            }


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void архивМероприятийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ArchiveEvents archiveEvents = new ArchiveEvents();
            archiveEvents.Show();

            this.Hide();
        }

        private void справочникДолжностейToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sprav sprav = new Sprav();
            sprav.Show();

            sprav.tabControl1.SelectTab(3);
        }

        private void Events_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void выйтиИзПользователяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            Auth auth = new Auth();
            auth.Show();
        }

        private void выйтиИзПриложенияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //// Проверяем, что форматируем нужную колонку и значение не null
            //if (e.ColumnIndex == 4 && e.Value != null)
            //{
            //    try
            //    {
            //        // Получаем дату из ячейки
            //        DateTime date = Convert.ToDateTime(e.Value);
            //        DateTime currentDate = DateTime.Now;

            //        // Вычисляем разницу в днях
            //        int daysDifference = (date - currentDate).Days;

            //        // Устанавливаем цвет всей строки в зависимости от разницы
            //        if (e.RowIndex >= 0)
            //        {
            //            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //            if (daysDifference <= 1)
            //            {
            //                row.DefaultCellStyle.BackColor = Color.GreenYellow;
            //            }
            //            else if (daysDifference <= 3)
            //            {
            //                row.DefaultCellStyle.BackColor = Color.ForestGreen;
            //            }
            //            else if (daysDifference <= 10)
            //            {
            //                row.DefaultCellStyle.BackColor = Color.DarkSeaGreen;
            //            }
            //            // Если дата уже прошла, сбрасываем цвет
            //            else if (daysDifference < 0 || date < currentDate)
            //            {
            //                row.DefaultCellStyle.BackColor = dataGridView1.DefaultCellStyle.BackColor;
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        // Обработка ошибок преобразования даты
            //        if (e.RowIndex >= 0)
            //        {
            //            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            //            row.DefaultCellStyle.BackColor = dataGridView1.DefaultCellStyle.BackColor;
            //        }
            //    }
            //}
        }
    }
}
