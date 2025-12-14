using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using Excel = Microsoft.Office.Interop.Excel;

namespace Biblioteka
{
    public partial class Auth : Form
    {
        public Auth()
        {
            InitializeComponent();
        }

        string connectionString = @$"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {Environment.CurrentDirectory}\Библиотека.accdb";

        public string kod_sotr = "";
        public string user_name = "";

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                maskedTextBox2.UseSystemPasswordChar = false;
            }
            else
            {
                maskedTextBox2.UseSystemPasswordChar = true;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            OleDbConnection connection = new OleDbConnection(connectionString);

            connection.Open();
            OleDbCommand getUsers = new OleDbCommand($"SELECT * FROM Сотрудники WHERE Логин='{maskedTextBox1.Text}'", connection);
            OleDbDataAdapter adapter = new OleDbDataAdapter(getUsers);
            DataTable users = new DataTable();
            adapter.Fill(users);

            getUsers.Dispose();
            connection.Close();

            if (users.Rows.Count > 0)
            {
                connection.Open();
                OleDbCommand getPassword = new OleDbCommand($"SELECT Пароль FROM Сотрудники WHERE Логин='{maskedTextBox1.Text}'", connection);
                var password = getPassword.ExecuteScalar().ToString();
                getPassword.Dispose();
                connection.Close();

                if (password == maskedTextBox2.Text)
                {
                    connection.Open();
                    OleDbCommand getUsers1 = new OleDbCommand($"SELECT * FROM Сотрудники WHERE Логин='{maskedTextBox1.Text}'", connection);
                    OleDbDataAdapter adapter1 = new OleDbDataAdapter(getUsers1);
                    DataTable users1 = new DataTable();
                    adapter1.Fill(users1);

                    kod_sotr = users1.Rows[0][0].ToString();
                    user_name = $"{users1.Rows[0][1].ToString()} {users1.Rows[0][2].ToString()} {users1.Rows[0][3].ToString()}";
                    getPassword.Dispose();
                    connection.Close();

                    if (users1.Rows[0][5].ToString()=="Системный администратор" && users1.Rows[0][6].ToString()=="admin")
                    {
                        Events events = new Events();
                        events.Show();

                        
                        this.Hide();


                        events.userKod = kod_sotr;
                        events.userName = user_name;
                    }
                    else
                    {
                        Events events = new Events();
                        events.Show();


                        this.Hide();


                        events.userKod = kod_sotr;
                        events.userName = user_name;
                    }

                    

                }
                else
                {
                    MessageBox.Show("Неправильный пароль");
                }

            }
            else
            {
                MessageBox.Show("Пользователь с указанным логином не найден");
            }
        }
    }
}
