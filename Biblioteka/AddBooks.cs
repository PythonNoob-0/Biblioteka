using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.AxHost;

namespace Biblioteka
{
    public partial class AddBooks : Form
    {
        public AddBooks()
        {
            InitializeComponent();
        }

        Form1 main = new Form1();
        public string status = "";

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //Кнопка Применить
        private void button2_Click(object sender, EventArgs e)
        {
            if (status == "add")
            {
                if (textBox2.Text.Length > 0)
                {
                    OleDbConnection connection = new OleDbConnection(main.connectionString);

                    OleDbCommand addBook = new OleDbCommand("INSERT INTO Книги " +
                        "(Наименование, Автор, [Год издания], " +
                        "[Количество страниц], Издательство, Жанр," +
                        "Поджанр, Серия, Аннотация, Статус, Количество, Остаток) VALUES " +
                        $"('{textBox2.Text}', '{textBox3.Text}', " +
                        $"{textBox4.Text}, {textBox5.Text}, " +
                        $"'{comboBox1.Text}', '{comboBox2.Text}', " +
                        $"'{comboBox3.Text}', '{comboBox4.Text}', " +
                        $"'{textBox6.Text}', 'В наличии', " +
                        $"{textBox8.Text},{textBox8.Text})", connection);

                    try
                    {
                        connection.Open();
                        addBook.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Книга успешно добавлена");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                    }

                }
            }
            else
            {
                if (textBox2.Text.Length > 0)
                {
                    OleDbConnection connection = new OleDbConnection(main.connectionString);

                    OleDbCommand addBook = new OleDbCommand("UPDATE Книги SET " +
                        $"Наименование='{textBox2.Text}', Автор='{textBox3.Text}', [Год издания]='{textBox4.Text}', " +
                        $"[Количество страниц]={textBox5.Text}, Издательство='{comboBox1.Text}', Жанр='{comboBox2.Text}', " +
                        $"Поджанр='{comboBox3.Text}', Серия='{comboBox4.Text}', Аннотация='{textBox6.Text}' " +
                        $"WHERE [№ п/п]={textBox1.Text}", connection);

                    try
                    {
                        connection.Open();
                        addBook.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Данные книги успешно обновлены");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                    }

                }
            }
        }

        //Кнопка ОК
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox7.Text == "add")
            {
                if (textBox2.Text.Length > 0)
                {
                    OleDbConnection connection = new OleDbConnection(main.connectionString);

                    OleDbCommand addBook = new OleDbCommand("INSERT INTO Книги " +
                        "(Наименование, Автор, [Год издания], " +
                        "[Количество страниц], Издательство, Жанр," +
                        "Поджанр, Серия, Аннотация, Статус, Количество, Остаток) VALUES " +
                        $"('{textBox2.Text}', '{textBox3.Text}', " +
                        $"{textBox4.Text}, {textBox5.Text}, " +
                        $"'{comboBox1.Text}', '{comboBox2.Text}', " +
                        $"'{comboBox3.Text}', '{comboBox4.Text}', " +
                        $"'{textBox6.Text}', 'В наличии', " +
                        $"{textBox8.Text},{textBox8.Text})", connection);

                    try
                    {
                        connection.Open();
                        addBook.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Книга успешно добавлена");
                        this.Close();

                        Books books = new Books();
                        books.Activate();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                    }

                }
            }
            else
            {
                if (textBox1.Text.Length > 0)
                {
                    OleDbConnection connection = new OleDbConnection(main.connectionString);

                    OleDbCommand addBook = new OleDbCommand("UPDATE Книги SET " +
                        $"Наименование='{textBox2.Text}', Автор='{textBox3.Text}', [Год издания]='{textBox4.Text}', " +
                        $"[Количество страниц]={textBox5.Text}, Издательство='{comboBox1.Text}', Жанр='{comboBox2.Text}', " +
                        $"Поджанр='{comboBox3.Text}', Серия='{comboBox4.Text}', Аннотация='{textBox6.Text}' " +
                        $"WHERE [№ п/п]={textBox7.Text}", connection);

                    try
                    {
                        connection.Open();
                        addBook.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Данные книги успешно обновлены");

                        this.Close();

                        Books books = new Books();
                        books.Activate();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                    }

                }
            }
        }

        private void AddBooks_Load(object sender, EventArgs e)
        {

        }

        private void AddBooks_Activated(object sender, EventArgs e)
        {

            //Загрузка справочников
            string connectionString = main.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);
            connection.Open();

            {
                //Загрузка Издательств
                OleDbCommand getIzd = new OleDbCommand($"SELECT [Название] FROM Издательства", connection);
                OleDbDataAdapter adapter2 = new OleDbDataAdapter(getIzd);
                DataTable izd = new DataTable();
                adapter2.Fill(izd);

                getIzd.Dispose();
                comboBox1.Items.Clear();
                for (int i = 0; i < izd.Rows.Count; i++)
                {
                    comboBox1.Items.Add(izd.Rows[i][0].ToString());
                }
            }

            //Загрузка Жанров
            OleDbCommand getJanr = new OleDbCommand($"SELECT [Название] FROM Жанры", connection);
            OleDbDataAdapter adapter1 = new OleDbDataAdapter(getJanr);
            DataTable janr = new DataTable();
            adapter1.Fill(janr);

            getJanr.Dispose();
            comboBox2.Items.Clear();
            for (int i = 0; i < janr.Rows.Count; i++)
            {
                comboBox2.Items.Add(janr.Rows[i][0].ToString());
            }

            {
                //Загрузка Поджанров
                OleDbCommand getIzd = new OleDbCommand($"SELECT [Название] FROM Поджанры", connection);
                OleDbDataAdapter adapter2 = new OleDbDataAdapter(getIzd);
                DataTable izd = new DataTable();
                adapter2.Fill(izd);

                getIzd.Dispose();
                comboBox3.Items.Clear();
                for (int i = 0; i < izd.Rows.Count; i++)
                {
                    comboBox3.Items.Add(izd.Rows[i][0].ToString());
                }
            }

            {
                //Загрузка Серий
                OleDbCommand getIzd = new OleDbCommand($"SELECT [Название] FROM [Популярные книжные серии]", connection);
                OleDbDataAdapter adapter2 = new OleDbDataAdapter(getIzd);
                DataTable izd = new DataTable();
                adapter2.Fill(izd);

                getIzd.Dispose();
                comboBox4.Items.Clear();
                for (int i = 0; i < izd.Rows.Count; i++)
                {
                    comboBox4.Items.Add(izd.Rows[i][0].ToString());
                }
            }
            connection.Close();


        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            if (textBox7.Text.Length > 0)
            {
                //Загрузка данных если операция изменения данных книги
                if (textBox7.Text != "add")
                {
                    this.Text = $"Изменение данных книги № {textBox7.Text}";

                    string connectionString = main.connectionString;
                    OleDbConnection connection = new OleDbConnection(connectionString);
                    connection.Open();
                    OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM Книги WHERE [№ п/п]={textBox7.Text}", connection);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                    DataTable books = new DataTable();
                    adapter.Fill(books);

                    getBooks.Dispose();
                    connection.Close();

                    if (books.Rows.Count > 0)
                    {
                        textBox1.Text = books.Rows[0][0].ToString();
                        textBox2.Text = books.Rows[0][1].ToString();
                        textBox3.Text = books.Rows[0][2].ToString();
                        textBox4.Text = books.Rows[0][3].ToString();
                        textBox5.Text = books.Rows[0][4].ToString();
                        comboBox1.Text = books.Rows[0][5].ToString();
                        comboBox2.Text = books.Rows[0][6].ToString();
                        comboBox3.Text = books.Rows[0][7].ToString();
                        comboBox4.Text = books.Rows[0][8].ToString();
                        textBox6.Text = books.Rows[0][9].ToString();
                        textBox8.Text = books.Rows[0][11].ToString();

                    }

                }
            }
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

        private void textBox4_Leave(object sender, EventArgs e)
        {
            double year = Convert.ToDouble(textBox4.Text);
            if (year < 1800 || year > 2025)
            {
                MessageBox.Show("Год издания не может быть меньше 1800 и больше текущего года",
                    "Учет книжного фонда");
            }
        }

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar)) return;
            else
                e.Handled = true;
        }
    }
}
