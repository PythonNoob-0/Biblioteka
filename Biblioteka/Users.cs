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
    public partial class Users : Form
    {
        public Users()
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

            connection.Open();
            OleDbCommand getUsers = new OleDbCommand($"SELECT * FROM Сотрудники", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getUsers);
            DataTable users = new DataTable();
            adapter.Fill(users);

            getUsers.Dispose();
            connection.Close();

            dataGridView1.DataSource = users;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void Users_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                connection.Open();
                OleDbCommand getUsers = new OleDbCommand($"SELECT * FROM Сотрудники WHERE " +
                    $"[Фамилия] LIKE '%{textBox1.Text}%' OR [Должность] LIKE '%{textBox1.Text}%'", connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(getUsers);
                DataTable users = new DataTable();
                adapter.Fill(users);

                getUsers.Dispose();
                connection.Close();

                dataGridView1.DataSource = users;
            }
            else
            {
                LoadData();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            comboBox1.Text = "Библиотекарь";
            dateTimePicker1.Value = DateTime.Now;
            groupBox1.Text = "Добавление пользователя";
            panel2.Visible = true;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                int currentCell = dataGridView1.CurrentCell.RowIndex;
                groupBox1.Text = "Изменение данных пользователя";
                textBox2.Text = dataGridView1.Rows[currentCell].Cells[0].Value.ToString();
                textBox3.Text = dataGridView1.Rows[currentCell].Cells[1].Value.ToString();
                textBox4.Text = dataGridView1.Rows[currentCell].Cells[2].Value.ToString();
                textBox5.Text = dataGridView1.Rows[currentCell].Cells[3].Value.ToString();
                textBox6.Text = dataGridView1.Rows[currentCell].Cells[6].Value.ToString();
                textBox7.Text = dataGridView1.Rows[currentCell].Cells[7].Value.ToString();
                comboBox1.Text = dataGridView1.Rows[currentCell].Cells[5].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.Rows[currentCell].Cells[4].Value.ToString());
                panel2.Visible = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (groupBox1.Text == "Добавление пользователя")
            {
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand addUser = new OleDbCommand($"INSERT INTO [Сотрудники] " +
                    $"(Фамилия, Имя, Отчество, [Дата рождения], Должность, Логин, Пароль) " +
                    $"VALUES ('{textBox3.Text}','{textBox4.Text}','{textBox5.Text}'," +
                    $"'{dateTimePicker1.Value.ToShortDateString()}','{comboBox1.Text}'," +
                    $"'{textBox6.Text}','{textBox7.Text}')", connection);
                try
                {
                    connection.Open();
                    addUser.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Пользователь успешно добавлен", "Учет книжного фонда");
                    panel2.Visible = false;
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                string connectionString = eventsForm.connectionString;
                OleDbConnection connection = new OleDbConnection(connectionString);

                OleDbCommand updateUser = new OleDbCommand($"UPDATE [Сотрудники] SET " +
                    $"Фамилия='{textBox3.Text}', " +
                    $"Имя='{textBox4.Text}', " +
                    $"Отчество='{textBox5.Text}', " +
                    $"[Дата рождения]='{dateTimePicker1.Value.ToShortDateString()}', " +
                    $"Должность='{comboBox1.Text}', " +
                    $"Логин='{textBox6.Text}', " +
                    $"Пароль='{textBox7.Text}' " +
                    $"WHERE [Код сотрудника]={textBox2.Text}", connection);
                try
                {
                    connection.Open();
                    updateUser.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Данные пользователя обновлены", "Учет книжного фонда");
                    panel2.Visible = false;
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void наГлавнуюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string userStatus = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[5].Value.ToString();
            string userLogin = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[6].Value.ToString();
            if (userStatus =="Системный администратор" &&  userLogin =="admin")
            {
                MessageBox.Show("Нельзя удалить учетную запись администратора!", "Учет книжного фонда",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                var currentUser = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
                var dialogResult = MessageBox.Show($"Вы действительно хотите удалить пользователя " +
                    $"№{currentUser}?",
                    "Учет книжного фонда", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {

                    string connectionString = eventsForm.connectionString;
                    OleDbConnection connection = new OleDbConnection(connectionString);

                    OleDbCommand deleteUser = new OleDbCommand($"DELETE FROM [Сотрудники] " +
                        $"WHERE [Код сотрудника]={currentUser}", connection);
                    try
                    {
                        connection.Open();
                        deleteUser.ExecuteNonQuery();
                        connection.Close();
                        MessageBox.Show("Пользователь успешно удален", "Учет книжного фонда");
                        panel2.Visible = false;
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            
        }
    }
}
