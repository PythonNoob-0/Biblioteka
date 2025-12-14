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
using MessagingToolkit.QRCode.Codec;
using MessagingToolkit.QRCode.Codec.Data;


namespace Biblioteka
{
    public partial class Readers : Form
    {
        public Readers()
        {
            InitializeComponent();
        }

        Form1 form1 = new Form1();
        public void LoadData()
        {
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Карточки читателей]", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
            DataTable books = new DataTable();
            adapter.Fill(books);

            getBooks.Dispose();
            connection.Close();

            dataGridView1.DataSource = books;
        }

        private void менюToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Readers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Карточки читателей] WHERE " +
                    $"([Фамилия] LIKE '%{textBox1.Text}%') OR ([Имя] LIKE '%{textBox1.Text}%') OR" +
                    $"([Телефон] LIKE '%{textBox1.Text}%')", connection);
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
            groupBox1.Text = "Добавление читателя";
            panel2.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            if (groupBox1.Text == "Добавление читателя")
            {
                OleDbCommand addReader = new OleDbCommand("INSERT INTO [Карточки читателей] " +
                    $"([Фамилия], [Имя], [Отчество], [Электронная почта], [Телефон]) VALUES " +
                    $"('{textBox3.Text}', '{textBox4.Text}', '{textBox5.Text}', '{textBox6.Text}', " +
                    $"'{maskedTextBox1.Text}')", connection);

                try
                {
                    connection.Open();
                    addReader.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Читатель успешно добавлен");
                    LoadData();

                    panel2.Visible = false;
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            else
            {
                OleDbCommand addReader = new OleDbCommand("UPDATE [Карточки читателей] SET " +
                    $"[Фамилия]='{textBox3.Text}', [Имя]='{textBox4.Text}', [Отчество]='{textBox5.Text}', " +
                    $"[Электронная почта]='{textBox6.Text}', [Телефон]='{maskedTextBox1.Text}' WHERE " +
                    $"[№ п/п]={textBox2.Text}", connection);

                try
                {
                    connection.Open();
                    addReader.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Карточка читателя обновлена");
                    LoadData();

                    panel2.Visible = false;
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            groupBox1.Text = "Обновление данных читателя";

            textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
            textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
            textBox4.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
            textBox5.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[3].Value.ToString();
            textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
            maskedTextBox1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[5].Value.ToString();

            panel2.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double kodBook = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString());

            DialogResult res = MessageBox.Show($"Вы действительно хотите удалить карточку читателя №{kodBook}?", "Удаление читателя", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (res == DialogResult.OK)
            {
                //Открываем соединение с базой данных
                string connectionString = form1.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand deleteData = new OleDbCommand($"DELETE FROM [Карточки читателей] WHERE [№ п/п]={kodBook.ToString()}", connection);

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

        private void экспортироватьСписокЧитателейToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Создание набора данных 
            string connectionString = form1.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getReaders = new OleDbCommand($"SELECT * FROM [Карточки читателей]", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getReaders);
            DataTable readers = new DataTable();
            adapter.Fill(readers);

            getReaders.Dispose();
            connection.Close();

            //TODO: Вывод в эксель

            //Создание экземпляра приложения
            Excel.Application exApp = new Excel.Application();
            exApp.Visible = false;
            //Создание активной книги и листа
            exApp.Workbooks.Add(@AppDomain.CurrentDomain.BaseDirectory + @"export\Экспорт_читатели.xlsx");
            Excel.Worksheet wSheet = (Excel.Worksheet)exApp.ActiveSheet;

            //Заполнение данных
            wSheet.Cells[5, 1] = "Список читателей библиотеки";
            wSheet.Cells[5, 3] = $"на {DateTime.Now.ToLongDateString()}";
            wSheet.Cells[5, 5] = $"Всего читателей:";
            wSheet.Cells[5, 6] = readers.Rows.Count.ToString();


            wSheet.Cells[6, 1] = "№ п/п";
            wSheet.Cells[6, 2] = "Фамилия";
            wSheet.Cells[6, 3] = "Имя";
            wSheet.Cells[6, 4] = "Отчество";
            wSheet.Cells[6, 5] = "Электронная почта";
            wSheet.Cells[6, 6] = "Телефон";


            var n = 7;
            for (int i = 0; i < readers.Rows.Count; i++)
            {
                wSheet.Cells[n, 1] = (i + 1).ToString();
                wSheet.Cells[n, 2] = readers.Rows[i][1].ToString();
                wSheet.Cells[n, 3] = readers.Rows[i][2].ToString();
                wSheet.Cells[n, 4] = readers.Rows[i][3].ToString();
                wSheet.Cells[n, 5] = readers.Rows[i][4].ToString();
                wSheet.Cells[n, 6] = readers.Rows[i][5].ToString();
                n++;
            }
            //Завершение работы
            MessageBox.Show("Данные успешно экспортированы", "Острогожская районная библиотека");
            exApp.Visible = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
            textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
            textBox4.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
            textBox5.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[3].Value.ToString();
            textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
            maskedTextBox1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[5].Value.ToString();
            groupBox1.Text = "Создание карточки читателя";

            panel2.Visible = true;
            button6.Visible = true;
            button8.Visible = true;

            button4.Visible = false;
            button5.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string qrtext = textBox2.Text + "\n" + textBox3.Text + "\n" + textBox4.Text + "\n" +
                textBox5.Text + "\n" + textBox6.Text + "\n" + maskedTextBox1.Text; //считываем текст из TextBox'a
            QRCodeEncoder encoder = new QRCodeEncoder(); //создаем объект класса QRCodeEncoder
            Bitmap qrcode = encoder.Encode(qrtext); // кодируем слово, полученное из TextBox'a (qrtext) в переменную qrcode. класса Bitmap(класс, который используется для работы с изображениями)
            pictureBox1.Image = qrcode as Image; // pictureBox выводит qrcode как изображение.

            //TODO: Вывод в эксель

            //Создание экземпляра приложения
            Excel.Application exApp = new Excel.Application();
            exApp.Visible = false;
            //Создание активной книги и листа
            exApp.Workbooks.Add(@AppDomain.CurrentDomain.BaseDirectory + @"export\Карточка_читателя.xlsx");
            Excel.Worksheet wSheet = (Excel.Worksheet)exApp.ActiveSheet;

            //Заполнение данных

            wSheet.Cells[6, 2] = textBox2.Text;
            wSheet.Cells[7, 2] = textBox3.Text;
            wSheet.Cells[8, 2] = textBox4.Text;
            wSheet.Cells[9, 2] = textBox5.Text;
            wSheet.Cells[10, 2] = maskedTextBox1.Text;

            Clipboard.SetImage(pictureBox1.Image);
            wSheet.Paste(wSheet.Cells[12, 2]);
            //Завершение работы
            MessageBox.Show("Карточка успешно создана", "Острогожская районная библиотека");
            exApp.Visible = true;
            panel2.Visible = false;

        }

        private void button8_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
            textBox3.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
            textBox4.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value.ToString();
            textBox5.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[3].Value.ToString();
            textBox6.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value.ToString();
            maskedTextBox1.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[5].Value.ToString();
            groupBox1.Text = "Создание карточки читателя";

            panel2.Visible = true;
            button6.Visible = true;
            button8.Visible = true;

            button4.Visible = false;
            button5.Visible = false;
        }
    }
}
