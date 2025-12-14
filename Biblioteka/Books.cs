using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.OleDb;
using System.Windows.Documents;
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;



namespace Biblioteka
{
    public partial class Books : Form
    {
        public Books()
        {
            InitializeComponent();
        }

        //string connectionString = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        Form1 form1 = new Form1();

        public string userKod = "";
        public string userName = "";
        public string userStatus = "";
        public void LoadData()
        {
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            dataGridView1.DataSource = books;
        }

        static string ShortName(string fio)
        {
            string[] str = fio.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (str.Length != 3) throw new ArgumentException("ФИО задано в неверно формате");
            return string.Format("{0} {1}.{2}.", str[0], str[1][0], str[2][0]);
        }

        public void ReplaceWordStub(string stubToReplace, string text, Word.Document wordDocument)
        {
            var range = wordDocument.Content;
            range.Find.ClearFormatting();
            range.Find.Execute(FindText: stubToReplace, ReplaceWith: text);
        }

        double beforeCount = 0;

        private void наГлавнуюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Books_Load(object sender, EventArgs e)
        {
            LoadData();


        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                LoadData();
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Жанр]='Фантастика'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Жанр]='Детективы'", connection);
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
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE ([Наименование] LIKE '%{textBox1.Text}%') OR " +
                    $"([Автор] LIKE '%{textBox1.Text}%') OR " +
                    $"([Жанр] LIKE '%{textBox1.Text}%') OR " +
                    $"([Поджанр] LIKE '%{textBox1.Text}%') OR " +
                    $"([Серия] LIKE '%{textBox1.Text}%') OR " +
                    $"([Аннотация] LIKE '%{textBox1.Text}%') OR " +
                    $"([Издательство] LIKE '%{textBox1.Text}%')", connection);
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

        private void button1_Click(object sender, EventArgs e)
        {

            AddBooks addBooks = new AddBooks();
            addBooks.Show();
            addBooks.textBox7.Text = "add";

        }

        private void Books_Activated(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddBooks addBooks = new AddBooks();
            addBooks.Show();

            addBooks.textBox7.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double kodBook = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString());


            textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
            textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
            panel3.Visible = true;

        }
        //Выдача книги читателю
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            double count = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[11].Value);
            double last = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[12].Value);
            beforeCount = last;

            if (last > 0)
            {
                textBox4.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                textBox5.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();

                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getReaders = new OleDbCommand($"SELECT * FROM [Карточки читателей]", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getReaders);
                DataTable readers = new DataTable();
                adapter.Fill(readers);

                getReaders.Dispose();
                connection.Close();

                if (readers.Rows.Count > 0)
                {
                    comboBox1.Items.Clear();
                    comboBox2.Items.Clear();

                    for (int i = 0; i < readers.Rows.Count; i++)
                    {
                        comboBox1.Items.Add(readers.Rows[i][0].ToString());
                        comboBox2.Items.Add($"{readers.Rows[i][1].ToString()} " +
                            $"{readers.Rows[i][2].ToString()} " +
                            $"{readers.Rows[i][3].ToString()}");
                    }
                }

                panel2.Visible = true;
            }
            else
            {
                MessageBox.Show("Все экземляры уже выданы");
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text.Length > 0)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getReaders = new OleDbCommand($"SELECT * FROM [Карточки читателей] " +
                    $"WHERE [№ п/п]={comboBox1.Text}", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getReaders);
                DataTable readers = new DataTable();
                adapter.Fill(readers);

                getReaders.Dispose();
                connection.Close();

                if (readers.Rows.Count > 0)
                {
                    comboBox2.Text = $"{readers.Rows[0][1].ToString()} " +
                        $"{readers.Rows[0][2].ToString()} " +
                        $"{readers.Rows[0][3].ToString()}";

                }
            }
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            OleDbCommand addGiveBook = new OleDbCommand("INSERT INTO [Выдача] ([Код книги], " +
                "[Наименование книги], [Карточка читателя], [Читатель],  [Кем выдана], " +
                "[Дата выдачи], [Дата возвращения]) " +
                $"VALUES ({textBox4.Text}, '{textBox5.Text}', {comboBox1.Text}, '{comboBox2.Text}', 'Белоусова В.Р.', " +
                $"'{DateTime.Now.ToShortDateString()}', '-')", connection);

            try
            {
                connection.Open();
                addGiveBook.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Книга успешно выдана");

                connection.Open();
                OleDbCommand updateStatusBook = new OleDbCommand("UPDATE Книги SET [Статус]='На выдаче' " +
                   $"WHERE [№ п/п]={textBox4.Text}", connection);
                updateStatusBook.ExecuteNonQuery();
                connection.Close();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text.Length < 0 || comboBox2.Text.Length < 2)
            {
                MessageBox.Show("Выберите читателя для выдачи книги!", "Острогожская районная библиотека", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getUserName = new OleDbCommand($"SELECT [Фамилия], [Имя], [Отчество] FROM Сотрудники " +
                    $"WHERE [Код сотрудника]={userKod}", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getUserName);
                DataTable user = new DataTable();
                adapter.Fill(user);

                getUserName.Dispose();
                connection.Close();


                string reader = ShortName(comboBox2.Text);
                string userName = ShortName($"{user.Rows[0][0].ToString()} " +
                    $"{user.Rows[0][1].ToString()} " +
                    $"{user.Rows[0][2].ToString()}");

                OleDbCommand addGiveBook = new OleDbCommand("INSERT INTO [Выдача] ([Код книги], " +
                    "[Наименование книги], [Карточка читателя], [Читатель], [Кем выдана], " +
                    "[Дата выдачи], [Дата возвращения]) " +
                    $"VALUES ({textBox4.Text}, '{textBox5.Text}', {comboBox1.Text}, '{reader}', '{userName}', " +
                    $"'{DateTime.Now.ToShortDateString()}', '-')", connection);

                try
                {
                    connection.Open();
                    addGiveBook.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Книга успешно выдана");

                    double afterCount = beforeCount - 1;

                    connection.Open();
                    OleDbCommand updateStatusBook = new OleDbCommand($"UPDATE Книги SET [Статус]='На выдаче', [Остаток]={afterCount.ToString()} " +
                       $"WHERE [№ п/п]={textBox4.Text}", connection);
                    updateStatusBook.ExecuteNonQuery();
                    connection.Close();
                    LoadData();

                    panel2.Visible = false;
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            double count = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[11].Value);
            double last = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[12].Value);
            beforeCount = last;
            if (last > 0)
            {
                textBox4.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                textBox5.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();

                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getReaders = new OleDbCommand($"SELECT * FROM [Карточки читателей]", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getReaders);
                DataTable readers = new DataTable();
                adapter.Fill(readers);

                getReaders.Dispose();
                connection.Close();

                if (readers.Rows.Count > 0)
                {
                    comboBox1.Items.Clear();
                    comboBox2.Items.Clear();

                    for (int i = 0; i < readers.Rows.Count; i++)
                    {
                        comboBox1.Items.Add(readers.Rows[i][0].ToString());
                        comboBox2.Items.Add($"{readers.Rows[i][1].ToString()} " +
                            $"{readers.Rows[i][2].ToString()} " +
                            $"{readers.Rows[i][3].ToString()}");
                    }
                }

                panel2.Visible = true;
            }
            else
            {
                MessageBox.Show("Все экземляры уже выданы");
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.Text.Length > 0)
            {
                string[] str = comboBox2.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                //string.Format("{0} {1}.{2}.", str[0], str[1][0], str[2][0]);

                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getReader = new OleDbCommand($"SELECT [№ п/п] FROM [Карточки читателей] WHERE " +
                    $"[Фамилия]='{str[0]}' AND [Имя]='{str[1]}' AND [Отчество]='{str[2]}'", connection);
                comboBox1.Text = getReader.ExecuteScalar().ToString();
                getReader.Dispose();
                connection.Close();
            }

        }

        private void экспортироватьСписокКнигToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Создание набора данных 
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги", connection);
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
            exApp.Workbooks.Add(@AppDomain.CurrentDomain.BaseDirectory + @"export\Экспорт_книги.xlsx");
            Excel.Worksheet wSheet = (Excel.Worksheet)exApp.ActiveSheet;

            //Заполнение данных
            wSheet.Cells[5, 1] = "Список всех книг библиотеки";
            wSheet.Cells[5, 4] = $"на {DateTime.Now.ToLongDateString()}";

            wSheet.Cells[6, 1] = "№ п/п";
            wSheet.Cells[6, 2] = "Наименование книги";
            wSheet.Cells[6, 3] = "Автор";
            wSheet.Cells[6, 4] = "Год издания";
            wSheet.Cells[6, 5] = "Количество страниц";
            wSheet.Cells[6, 6] = "Издательство";
            wSheet.Cells[6, 7] = "Жанр";
            wSheet.Cells[6, 8] = "Поджанр";
            wSheet.Cells[6, 9] = "Серия";


            var n = 7;
            for (int i = 0; i < books.Rows.Count; i++)
            {
                wSheet.Cells[n, 1] = (i + 1).ToString();
                wSheet.Cells[n, 2] = books.Rows[i][1].ToString();
                wSheet.Cells[n, 3] = books.Rows[i][2].ToString();
                wSheet.Cells[n, 4] = books.Rows[i][3].ToString();
                wSheet.Cells[n, 5] = books.Rows[i][4].ToString();
                wSheet.Cells[n, 6] = books.Rows[i][5].ToString();
                wSheet.Cells[n, 7] = books.Rows[i][6].ToString();
                wSheet.Cells[n, 8] = books.Rows[i][7].ToString();
                wSheet.Cells[n, 9] = books.Rows[i][8].ToString();
                n++;
            }
            //Завершение работы
            MessageBox.Show("Данные успешно экспортированы", "Острогожская районная библиотека");
            exApp.Visible = true;
        }

        private void экспортироватьСписокВыданныхКнигToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Создание набора данных 
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Статус]='На выдаче'", connection);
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
            exApp.Workbooks.Add(@AppDomain.CurrentDomain.BaseDirectory + @"export\Экспорт_книги.xlsx");
            Excel.Worksheet wSheet = (Excel.Worksheet)exApp.ActiveSheet;

            //Заполнение данных
            wSheet.Cells[5, 1] = "Список книг библиотеки на выдаче";
            wSheet.Cells[5, 4] = $"на {DateTime.Now.ToLongDateString()}";
            wSheet.Cells[5, 7] = $"Всего выдано книг:";
            wSheet.Cells[5, 9] = books.Rows.Count.ToString();


            wSheet.Cells[6, 1] = "№ п/п";
            wSheet.Cells[6, 2] = "Наименование книги";
            wSheet.Cells[6, 3] = "Автор";
            wSheet.Cells[6, 4] = "Год издания";
            wSheet.Cells[6, 5] = "Количество страниц";
            wSheet.Cells[6, 6] = "Издательство";
            wSheet.Cells[6, 7] = "Жанр";
            wSheet.Cells[6, 8] = "Поджанр";
            wSheet.Cells[6, 9] = "Серия";


            var n = 7;
            for (int i = 0; i < books.Rows.Count; i++)
            {
                wSheet.Cells[n, 1] = (i + 1).ToString();
                wSheet.Cells[n, 2] = books.Rows[i][1].ToString();
                wSheet.Cells[n, 3] = books.Rows[i][2].ToString();
                wSheet.Cells[n, 4] = books.Rows[i][3].ToString();
                wSheet.Cells[n, 5] = books.Rows[i][4].ToString();
                wSheet.Cells[n, 6] = books.Rows[i][5].ToString();
                wSheet.Cells[n, 7] = books.Rows[i][6].ToString();
                wSheet.Cells[n, 8] = books.Rows[i][7].ToString();
                wSheet.Cells[n, 9] = books.Rows[i][8].ToString();
                n++;
            }
            //Завершение работы
            MessageBox.Show("Данные успешно экспортированы", "Острогожская районная библиотека");
            exApp.Visible = true;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            double kodBook = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString());
            int currentBook = Convert.ToInt16(dataGridView1.CurrentCell.RowIndex.ToString());

            //Открываем соединение с базой данных
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            OleDbCommand deleteData = new OleDbCommand($"DELETE FROM Книги WHERE [№ п/п]={kodBook.ToString()}", connection);
            try
            {
                //Получение ФИО сотрудника
                connection.Open();
                OleDbCommand getUserName = new OleDbCommand($"SELECT [Фамилия], [Имя], [Отчество] FROM Сотрудники " +
                    $"WHERE [Код сотрудника]={userKod}", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getUserName);
                DataTable user = new DataTable();
                adapter.Fill(user);
                getUserName.Dispose();
                connection.Close();
                string userName = ShortName($"{user.Rows[0][0].ToString()} " +
                    $"{user.Rows[0][1].ToString()} " +
                    $"{user.Rows[0][2].ToString()}");
                //Добавление записи о списании
                connection.Open();
                OleDbCommand addSpisanie = new OleDbCommand($"INSERT INTO [Списание книг] " +
                    $"([Код книги], [Наименование книги], [Автор], [Год издания], [Издательство], " +
                    $"[Жанр], [Дата списания], [Причина списания], [Сотрудник]) VALUES " +
                    $"({textBox2.Text},'{textBox3.Text}'," +
                    $"'{dataGridView1.Rows[currentBook].Cells[2].Value.ToString()}'," +
                    $"'{dataGridView1.Rows[currentBook].Cells[3].Value.ToString()}'," +
                    $"'{dataGridView1.Rows[currentBook].Cells[5].Value.ToString()}'," +
                    $"'{dataGridView1.Rows[currentBook].Cells[6].Value.ToString()}'," +
                    $"'{DateTime.Now.ToShortDateString()}'," +
                    $"'{textBox6.Text}', " +
                    $"'{userName}')", connection);
                addSpisanie.ExecuteNonQuery();
                MessageBox.Show("Списание успешно произведено. Формируется отчет о списании...", "Учет книжного фонда");
                //Формирование документа о списании
                #region
                var wordApp = new Word.Application();
                wordApp.Visible = false;
                string templatePathObj = @AppDomain.CurrentDomain.BaseDirectory + @"export\Списание.docx";

                var wordDocument = wordApp.Documents.Add(templatePathObj);

                ReplaceWordStub("{kod}", kodBook.ToString(), wordDocument);
                ReplaceWordStub("{nameBook}", textBox3.Text, wordDocument);
                ReplaceWordStub("{author}", dataGridView1.Rows[currentBook].Cells[2].Value.ToString(), wordDocument);
                ReplaceWordStub("{year}", dataGridView1.Rows[currentBook].Cells[3].Value.ToString(), wordDocument);
                ReplaceWordStub("{izd}", dataGridView1.Rows[currentBook].Cells[5].Value.ToString(), wordDocument);
                ReplaceWordStub("{janr}", dataGridView1.Rows[currentBook].Cells[6].Value.ToString(), wordDocument);
                ReplaceWordStub("{prichina}", textBox6.Text, wordDocument);


                ReplaceWordStub("{sotr}", userName, wordDocument);
                ReplaceWordStub("{date}", DateTime.Now.ToLongDateString(), wordDocument);

                panel3.Visible = false;
                MessageBox.Show("Отчет о списании успешно сформирован", "Учет книжного фонда");
                wordApp.Visible = true;
                #endregion

                deleteData.ExecuteNonQuery();
                connection.Close();


                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка. Запись не удалена. Код ошибки:" + ex.Message.ToString());
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Жанр]='Комедия'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Жанр]='Мемуары'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton8.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Жанр]='Ужасы'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
        }

        private void radioButton9_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton9.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Жанр]='Фэнтэзи'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton6.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Жанр]='Публицистика'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton7.Checked)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [Жанр]='Научная литература'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Readers readers = new Readers();
            readers.Show();
            readers.panel2.Visible = true;
        }
    }
}
