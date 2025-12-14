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

namespace Biblioteka
{
    public partial class Sprav : Form
    {
        public Sprav()
        {
            InitializeComponent();
        }

        Auth auth = new Auth();
        Events eventsForm = new Events();

        public string userKod = "";
        public string userName = "";
        public string userStatus = "";


        public void LoadData()
        {
            string connectionString = eventsForm.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            //Тематики
            {
                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Тематики мероприятий]", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView1.DataSource = books;

                if (dataGridView1.Rows.Count > 0)
                {
                    textBox4.Text = dataGridView1.Rows[0].Cells[0].Value.ToString();
                    textBox3.Text = dataGridView1.Rows[0].Cells[1].Value.ToString();
                }

            }
            //Виды
            {
                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Виды мероприятий]", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView2.DataSource = books;

                if (dataGridView2.Rows.Count > 0)
                {
                    textBox6.Text = dataGridView2.Rows[0].Cells[0].Value.ToString();
                    textBox5.Text = dataGridView2.Rows[0].Cells[1].Value.ToString();
                }
            }
            //Внешние организации
            {
                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Внешние организации]", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView3.DataSource = books;

                if (dataGridView3.Rows.Count > 0)
                {
                    textBox8.Text = dataGridView3.Rows[0].Cells[0].Value.ToString();
                    textBox7.Text = dataGridView3.Rows[0].Cells[1].Value.ToString();
                    comboBox1.Text = dataGridView3.Rows[0].Cells[2].Value.ToString();
                    textBox9.Text = dataGridView3.Rows[0].Cells[3].Value.ToString();
                    textBox10.Text = dataGridView3.Rows[0].Cells[4].Value.ToString();
                    textBox11.Text = dataGridView3.Rows[0].Cells[5].Value.ToString();
                }
            }
            //Должности
            {
                connection.Open();
                OleDbCommand getBooks = new OleDbCommand($"SELECT * FROM [Должности]", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getBooks);
                DataTable books = new DataTable();
                adapter.Fill(books);

                getBooks.Dispose();
                connection.Close();

                dataGridView4.DataSource = books;

                if (dataGridView4.Rows.Count > 0)
                {
                    textBox1.Text = dataGridView4.Rows[0].Cells[0].Value.ToString();
                    textBox2.Text = dataGridView4.Rows[0].Cells[1].Value.ToString();
                }
            }
        }

        private void наГлавнуюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Sprav_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        //Вывод данных DataGrid в поля
        #region

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                textBox4.Text = dataGridView1.Rows[0].Cells[0].Value.ToString();
                textBox3.Text = dataGridView1.Rows[0].Cells[1].Value.ToString();
            }
        }
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.Rows.Count > 0)
            {
                textBox6.Text = dataGridView2.Rows[0].Cells[0].Value.ToString();
                textBox5.Text = dataGridView2.Rows[0].Cells[1].Value.ToString();
            }
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView3.Rows.Count > 0)
            {
                textBox8.Text = dataGridView3.Rows[0].Cells[0].Value.ToString();
                textBox7.Text = dataGridView3.Rows[0].Cells[1].Value.ToString();
                comboBox1.Text = dataGridView3.Rows[0].Cells[2].Value.ToString();
                textBox9.Text = dataGridView3.Rows[0].Cells[3].Value.ToString();
                textBox10.Text = dataGridView3.Rows[0].Cells[4].Value.ToString();
                textBox11.Text = dataGridView3.Rows[0].Cells[5].Value.ToString();
            }
        }
        private void dataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView4.Rows.Count > 0)
            {
                textBox1.Text = dataGridView4.Rows[0].Cells[0].Value.ToString();
                textBox2.Text = dataGridView4.Rows[0].Cells[1].Value.ToString();
            }
        }
        #endregion

        //Тематики мероприятий
        #region
        private void button6_Click(object sender, EventArgs e)
        {
            if (button6.Text == "Добавить")
            {
                textBox4.Text = "";
                textBox3.Text = "";

                button6.Text = "Сохранить";
            }
            else
            {
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand addJanr = new OleDbCommand("INSERT INTO [Тематики мероприятий] (Название) " +
                    $"VALUES ('{textBox3.Text}')", connection);

                try
                {
                    connection.Open();
                    addJanr.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Запись успешно добавлена");
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string connectionString = eventsForm.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            OleDbCommand addJanr = new OleDbCommand($"UPDATE [Тематики мероприятий] SET Название='{textBox3.Text}' " +
                $"WHERE [№ п/п]={dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString()}",
                connection);

            try
            {
                connection.Open();
                addJanr.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Запись успешно обновлена");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double kodBook = Convert.ToDouble(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString());

            DialogResult res = MessageBox.Show($"Вы действительно хотите удалить тематику №{kodBook}?",
                "Удаление жанра", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (res == DialogResult.OK)
            {
                //Открываем соединение с базой данных
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand deleteData = new OleDbCommand($"DELETE FROM [Тематики мероприятий] WHERE [№ п/п]={kodBook.ToString()}", connection);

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
        #endregion

        //Виды мероприятий
        #region
        private void button9_Click(object sender, EventArgs e)
        {
            if (button9.Text == "Добавить")
            {
                textBox4.Text = "";
                textBox3.Text = "";

                button9.Text = "Сохранить";
            }
            else
            {
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand addJanr = new OleDbCommand("INSERT INTO [Виды мероприятий] (Название) " +
                    $"VALUES ('{textBox5.Text}')", connection);

                try
                {
                    connection.Open();
                    addJanr.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Запись успешно добавлена");
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string connectionString = eventsForm.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            OleDbCommand addJanr = new OleDbCommand($"UPDATE [Виды мероприятий] SET Название='{textBox5.Text}' " +
                $"WHERE [№ п/п]={dataGridView2.Rows[dataGridView2.CurrentCell.RowIndex].Cells[0].Value.ToString()}",
                connection);

            try
            {
                connection.Open();
                addJanr.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Запись успешно обновлена");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            double kodBook = Convert.ToDouble(dataGridView2.Rows[dataGridView2.CurrentCell.RowIndex].Cells[0].Value.ToString());

            DialogResult res = MessageBox.Show($"Вы действительно хотите удалить вид №{kodBook}?",
                "Удаление поджанра", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (res == DialogResult.OK)
            {
                //Открываем соединение с базой данных
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand deleteData = new OleDbCommand($"DELETE FROM [Виды мероприятий] WHERE [№ п/п]={kodBook.ToString()}", connection);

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
        #endregion
        //Внешние организации
        #region
        private void button12_Click(object sender, EventArgs e)
        {
            if (button12.Text == "Добавить")
            {
                textBox4.Text = "";
                textBox3.Text = "";

                button12.Text = "Сохранить";
            }
            else
            {
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand addJanr = new OleDbCommand("INSERT INTO [Внешние организации] " +
                    "(Название, Тип, Телефон, Email, [Контактное лицо]) " +
                    $"VALUES (" +
                    $"'{textBox7.Text}', " +
                    $"'{comboBox1.Text}', " +
                    $"'{textBox9.Text}', " +
                    $"'{textBox10.Text}', " +
                    $"'{textBox11.Text}')", connection);

                try
                {
                    connection.Open();
                    addJanr.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Запись успешно добавлена");
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string connectionString = eventsForm.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            OleDbCommand addJanr = new OleDbCommand($"UPDATE [Внешние организации] SET Название='{textBox7.Text}', " +
                $"Тип='{comboBox1.Text}', Телефон='{textBox9.Text}', Email='{textBox10.Text}', [Контактное лицо]='{textBox11.Text}'" +
                $"WHERE [№ п/п]={dataGridView3.Rows[dataGridView3.CurrentCell.RowIndex].Cells[0].Value.ToString()}",
                connection);

            try
            {
                connection.Open();
                addJanr.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Запись успешно обновлена");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            double kodBook = Convert.ToDouble(dataGridView4.Rows[dataGridView4.CurrentCell.RowIndex].Cells[0].Value.ToString());

            DialogResult res = MessageBox.Show($"Вы действительно хотите удалить внешнюю организацию №{kodBook}?",
                "Удаление организации", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (res == DialogResult.OK)
            {
                //Открываем соединение с базой данных
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand deleteData = new OleDbCommand($"DELETE FROM [ВНешние организации] WHERE [№ п/п]={kodBook.ToString()}", connection);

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
        #endregion
        //Книжные серии
        #region
        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "Добавить")
            {
                textBox4.Text = "";
                textBox3.Text = "";

                button1.Text = "Сохранить";
            }
            else
            {
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand addJanr = new OleDbCommand("INSERT INTO [Должности] (Должность) " +
                    $"VALUES ('{textBox2.Text}')", connection);

                try
                {
                    connection.Open();
                    addJanr.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Запись успешно добавлена");
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = eventsForm.connectionString;
            OleDbConnection connection = new OleDbConnection(connectionString);

            OleDbCommand addJanr = new OleDbCommand($"UPDATE [Должности] SET Должность='{textBox2.Text}' " +
                $"WHERE [№ п/п]={dataGridView4.Rows[dataGridView4.CurrentCell.RowIndex].Cells[0].Value.ToString()}",
                connection);

            try
            {
                connection.Open();
                addJanr.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Запись успешно обновлена");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double kodBook = Convert.ToDouble(dataGridView4.Rows[dataGridView4.CurrentCell.RowIndex].Cells[0].Value.ToString());

            DialogResult res = MessageBox.Show($"Вы действительно хотите удалить должность №{kodBook}?",
                "Удаление серии", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (res == DialogResult.OK)
            {
                //Открываем соединение с базой данных
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand deleteData = new OleDbCommand($"DELETE FROM Должности] WHERE [№ п/п]={kodBook.ToString()}", connection);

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
        #endregion

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
