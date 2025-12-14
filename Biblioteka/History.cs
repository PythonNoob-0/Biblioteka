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
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Net.Mail;
using System.Net;


namespace Biblioteka
{
    public partial class History : Form
    {
        public History()
        {
            InitializeComponent();
        }

        string currentCell = "";

        Form1 form1 = new Form1();
        public void LoadData()
        {
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Выдача]", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            dataGridView1.DataSource = books;
        }

        private void History_Load(object sender, EventArgs e)
        {
            LoadData();
            if (dataGridView1.Rows.Count > 0)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].Cells[7].Value.ToString() == "-")
                    {
                        DateTime dateDrop = Convert.ToDateTime(dataGridView1.Rows[i].Cells[6].Value.ToString());
                        DateTime dateGet = dateDrop.AddDays(30);
                        if (dateGet < DateTime.Now)
                        {
                            dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                        }
                    }

                }
            }
        }

        private void наГлавнуюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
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
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Выдача] WHERE [Дата возвращения]='-'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;

                if (dataGridView1.Rows.Count > 0)
                {
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        if (dataGridView1.Rows[i].Cells[7].Value.ToString() == "-")
                        {
                            DateTime dateDrop = Convert.ToDateTime(dataGridView1.Rows[i].Cells[6].Value.ToString());
                            DateTime dateGet = dateDrop.AddDays(30);
                            if (dateGet < DateTime.Now)
                            {
                                dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                            }
                        }

                    }
                }
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Выдача] WHERE [Дата возвращения]<>'-'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Выдача] WHERE " +
                    $"([Наименование книги] LIKE '%{textBox1.Text}%') OR ([Читатель] LIKE '%{textBox1.Text}%') OR" +
                    $"([Дата выдачи] LIKE '%{textBox1.Text}%')", connection);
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
            if (dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[7].Value.ToString() == "-")
            {
                textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
                textBox4.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
                textBox5.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[6].Value.ToString();
                textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
                comboBox1.Text = "Возвращена";

                button3.Visible = false;
                panel2.Visible = true;
                label6.Visible = true;
                comboBox1.Visible = true;
                
            }
            else
            {
                MessageBox.Show("Нельзя изменить статус выбранной выдачи");
            }


        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[7].Value.ToString() == "-")
            {
                textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
                textBox4.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
                textBox5.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[6].Value.ToString();
                textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
                comboBox1.Text = "Возвращена";

                panel2.Visible = true;
                label6.Visible = true;
                comboBox1.Visible = true;
            }
            else
            {
                MessageBox.Show("Нельзя изменить статус выбранной выдачи");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            OleDbCommand updateStatus = new OleDbCommand($"UPDATE [Выдача] SET " +
                $"[Дата возвращения]='{DateTime.Now.ToShortDateString()}' WHERE [№ п/п]={textBox2.Text}", connection);

            try
            {
                connection.Open();
                updateStatus.ExecuteNonQuery();

                OleDbCommand getCount = new OleDbCommand($"SELECT [Остаток] FROM [Книги] " +
                    $"WHERE [№ п/п]={textBox6.Text}", connection);
                double beforeCount = Convert.ToDouble(getCount.ExecuteScalar().ToString());
                double afterCount = beforeCount + 1;

                OleDbCommand updateCountBook = new OleDbCommand($"UPDATE [Книги] SET " +
                $"[Остаток]={afterCount.ToString()} WHERE [№ п/п]={textBox6.Text}", connection);
                updateCountBook.ExecuteNonQuery();

                OleDbCommand getStatus = new OleDbCommand("SELECT [Количество], [Остаток] FROM [Книги] " +
                    $"WHERE [№ п/п]={textBox6.Text}", connection);
                OleDbDataAdapter oda = new OleDbDataAdapter(getStatus);
                DataTable dt = new DataTable();
                oda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0].ToString() == dt.Rows[0][1].ToString())
                    {
                        OleDbCommand updateStatusBook = new OleDbCommand("UPDATE [Книги] SET [Статус]='В наличии' " +
                            $"WHERE [№ п/п]={textBox6.Text}", connection);
                        updateStatusBook.ExecuteNonQuery();
                    }
                }

                connection.Close();

                MessageBox.Show("Статус выдачи успешно обновлен");
                panel2.Visible = false;
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void экспортНевозвращенныхКнигToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Создание набора данных 
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT [№ п/п], [Наименование книги], " +
                $"[Карточка читателя], [Читатель], [Кем выдана], [Дата выдачи] FROM [Выдача] " +
                $"WHERE [Дата возвращения]='-'", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            //TODO: Вывод в эксель

            //Создание экземпляра приложения
            Excel.Application exApp = new Excel.Application();
            exApp.Visible = false;
            //Создание активной книги и листа
            exApp.Workbooks.Add(@AppDomain.CurrentDomain.BaseDirectory + @"export\Экспорт_выдача.xlsx");
            Excel.Worksheet wSheet = (Excel.Worksheet)exApp.ActiveSheet;

            //Заполнение данных
            wSheet.Cells[5, 1] = "Список невозвращенных выданных книг";
            wSheet.Cells[5, 4] = $"на {DateTime.Now.ToLongDateString()}";
            wSheet.Cells[5, 5] = $"Всего выдач:";
            wSheet.Cells[5, 6] = books.Rows.Count.ToString();


            wSheet.Cells[6, 1] = "№ п/п";
            wSheet.Cells[6, 2] = "Наименование книги";
            wSheet.Cells[6, 3] = "Карточка читателя";
            wSheet.Cells[6, 4] = "Кем выдана";
            wSheet.Cells[6, 5] = "Дата выдачи";
            wSheet.Cells[6, 6] = "Телефон";


            var n = 7;
            for (int i = 0; i < books.Rows.Count; i++)
            {
                wSheet.Cells[n, 1] = (i + 1).ToString();
                wSheet.Cells[n, 2] = books.Rows[i][1].ToString();
                wSheet.Cells[n, 3] = books.Rows[i][2].ToString();
                wSheet.Cells[n, 4] = books.Rows[i][3].ToString();
                wSheet.Cells[n, 5] = books.Rows[i][4].ToString();
                wSheet.Cells[n, 6] = books.Rows[i][5].ToString();
                n++;
            }
            //Завершение работы
            MessageBox.Show("Данные успешно экспортированы", "Острогожская районная библиотека");
            exApp.Visible = true;
        }

        private void экспортВозвращенныхВыдачToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Создание набора данных 
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT [№ п/п], [Наименование книги], " +
                $"[Карточка читателя], [Читатель], [Кем выдана], [Дата выдачи] FROM [Выдача] " +
                $"WHERE [Дата возвращения]<>'-'", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            //TODO: Вывод в эксель

            //Создание экземпляра приложения
            Excel.Application exApp = new Excel.Application();
            exApp.Visible = false;
            //Создание активной книги и листа
            exApp.Workbooks.Add(@AppDomain.CurrentDomain.BaseDirectory + @"export\Экспорт_выдача.xlsx");
            Excel.Worksheet wSheet = (Excel.Worksheet)exApp.ActiveSheet;

            //Заполнение данных
            wSheet.Cells[5, 1] = "Список невозвращенных выданных книг";
            wSheet.Cells[5, 4] = $"на {DateTime.Now.ToLongDateString()}";
            wSheet.Cells[5, 5] = $"Всего выдач:";
            wSheet.Cells[5, 6] = books.Rows.Count.ToString();


            wSheet.Cells[6, 1] = "№ п/п";
            wSheet.Cells[6, 2] = "Наименование книги";
            wSheet.Cells[6, 3] = "Карточка читателя";
            wSheet.Cells[6, 4] = "Кем выдана";
            wSheet.Cells[6, 5] = "Дата выдачи";
            wSheet.Cells[6, 6] = "Телефон";


            var n = 7;
            for (int i = 0; i < books.Rows.Count; i++)
            {
                wSheet.Cells[n, 1] = (i + 1).ToString();
                wSheet.Cells[n, 2] = books.Rows[i][1].ToString();
                wSheet.Cells[n, 3] = books.Rows[i][2].ToString();
                wSheet.Cells[n, 4] = books.Rows[i][3].ToString();
                wSheet.Cells[n, 5] = books.Rows[i][4].ToString();
                wSheet.Cells[n, 6] = books.Rows[i][5].ToString();
                n++;
            }
            //Завершение работы
            MessageBox.Show("Данные успешно экспортированы", "Острогожская районная библиотека");
            exApp.Visible = true;
        }

        private void экспортВыдачВТекущемМесяцеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Создание набора данных 
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT [№ п/п], [Наименование книги], " +
                $"[Карточка читателя], [Читатель], [Кем выдана], [Дата выдачи] FROM [Выдача] " +
                $"WHERE [Дата возвращения]='-' AND ([Дата выдачи] LIKE '%.{DateTime.Now.ToString("MM")}.%' )", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            //TODO: Вывод в эксель

            //Создание экземпляра приложения
            Excel.Application exApp = new Excel.Application();
            exApp.Visible = false;
            //Создание активной книги и листа
            exApp.Workbooks.Add(@AppDomain.CurrentDomain.BaseDirectory + @"export\Экспорт_выдача.xlsx");
            Excel.Worksheet wSheet = (Excel.Worksheet)exApp.ActiveSheet;

            //Заполнение данных
            wSheet.Cells[5, 1] = "Список книг, выданных в текущем месяце";
            wSheet.Cells[5, 4] = $"на {DateTime.Now.ToLongDateString()}";
            wSheet.Cells[5, 5] = $"Всего выдач:";
            wSheet.Cells[5, 6] = books.Rows.Count.ToString();


            wSheet.Cells[6, 1] = "№ п/п";
            wSheet.Cells[6, 2] = "Наименование книги";
            wSheet.Cells[6, 3] = "Карточка читателя";
            wSheet.Cells[6, 4] = "Читатель";
            wSheet.Cells[6, 5] = "Дата выдачи";
            wSheet.Cells[6, 6] = "Кем выдана";


            var n = 7;
            for (int i = 0; i < books.Rows.Count; i++)
            {
                wSheet.Cells[n, 1] = (i + 1).ToString();
                wSheet.Cells[n, 2] = books.Rows[i][1].ToString();
                wSheet.Cells[n, 3] = books.Rows[i][2].ToString();
                wSheet.Cells[n, 4] = books.Rows[i][3].ToString();
                wSheet.Cells[n, 5] = books.Rows[i][5].ToString();
                wSheet.Cells[n, 6] = books.Rows[i][4].ToString();
                n++;
            }
            //Завершение работы
            MessageBox.Show("Данные успешно экспортированы", "Острогожская районная библиотека");
            exApp.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[7].Value.ToString() == "-")
            {
                textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
                textBox4.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
                textBox5.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[6].Value.ToString();
                textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
                panel2.Visible = true;
                button3.Visible = true;

                label6.Visible = false;
                comboBox1.Visible = false;
            }
            else
            {
                MessageBox.Show("Нельзя отправить уведомление по возвращенной книге", "Учет книжного фонда");
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[7].Value.ToString() == "-")
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getReader = new OleDbCommand($"SELECT [Фамилия], [Имя], [Отчество], " +
                    $"[Электронная почта] FROM [Карточки читателей] " +
                    $"WHERE [№ п/п]={dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[3].Value.ToString()}", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getReader);
                DataTable readerData = new DataTable();
                adapter.Fill(readerData);

                getReader.Dispose();
                connection.Close();

                string email = readerData.Rows[0][3].ToString();
                if (email != null)
                {
                    string fioReader = $"{readerData.Rows[0][1]} {readerData.Rows[0][2]}";
                    string dateDrop = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[6].Value.ToString();
                    string bookName = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();

                    // отправитель - устанавливаем адрес и отображаемое в письме имя
                    MailAddress from = new MailAddress("ostrogozhsklibrary@gmail.com", "Ostrogozhsk Library");
                    // кому отправляем
                    MailAddress to = new MailAddress(email);
                    // создаем объект сообщения
                    MailMessage m = new MailMessage(from, to);
                    // тема письма
                    m.Subject = "Возврат книги";
                    // текст письма
                    m.Body = $"<h2>Уважаемый {fioReader}, сообщаем Вам, что необходимо вернуть " +
                        $"в Острогожскую районную библиотеку книгу '{bookName}', взятую Вами {dateDrop} г.</h2>";
                    // письмо представляет код html
                    m.IsBodyHtml = true;
                    // адрес smtp-сервера и порт, с которого будем отправлять письмо
                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                    // логин и пароль
                    smtp.Credentials = new NetworkCredential("ostrogozhsklibrary@gmail.com", "ldwc nwqo xzez vvmt");
                    smtp.EnableSsl = true;
                    smtp.Send(m);
                    MessageBox.Show("Сообщение успешно отправлено", "Учет книжного фонда");

                    button3.Visible = false;
                    panel2.Visible = false;
                }
                else
                {
                    MessageBox.Show("У пользователя не указан адрес электронной почты", "Учет книжного фонда");
                }
                
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            currentCell = dataGridView1.CurrentCell.RowIndex.ToString();
        }
    }
}
