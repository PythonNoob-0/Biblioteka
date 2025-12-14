namespace Biblioteka
{
    partial class History
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(History));
            menuStrip1 = new MenuStrip();
            менюToolStripMenuItem = new ToolStripMenuItem();
            наГлавнуюToolStripMenuItem = new ToolStripMenuItem();
            экспортToolStripMenuItem = new ToolStripMenuItem();
            экспортНевозвращенныхКнигToolStripMenuItem = new ToolStripMenuItem();
            экспортВозвращенныхВыдачToolStripMenuItem = new ToolStripMenuItem();
            экспортВыдачВТекущемМесяцеToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            label7 = new Label();
            groupBox1 = new GroupBox();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label1 = new Label();
            button2 = new Button();
            button1 = new Button();
            textBox1 = new TextBox();
            panel2 = new Panel();
            textBox3 = new TextBox();
            textBox6 = new TextBox();
            comboBox1 = new ComboBox();
            button3 = new Button();
            button5 = new Button();
            button4 = new Button();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox2 = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { менюToolStripMenuItem, экспортToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1185, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // менюToolStripMenuItem
            // 
            менюToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { наГлавнуюToolStripMenuItem });
            менюToolStripMenuItem.Name = "менюToolStripMenuItem";
            менюToolStripMenuItem.Size = new Size(65, 24);
            менюToolStripMenuItem.Text = "Меню";
            // 
            // наГлавнуюToolStripMenuItem
            // 
            наГлавнуюToolStripMenuItem.Name = "наГлавнуюToolStripMenuItem";
            наГлавнуюToolStripMenuItem.Size = new Size(173, 26);
            наГлавнуюToolStripMenuItem.Text = "На главную";
            наГлавнуюToolStripMenuItem.Click += наГлавнуюToolStripMenuItem_Click;
            // 
            // экспортToolStripMenuItem
            // 
            экспортToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { экспортНевозвращенныхКнигToolStripMenuItem, экспортВозвращенныхВыдачToolStripMenuItem, экспортВыдачВТекущемМесяцеToolStripMenuItem });
            экспортToolStripMenuItem.Name = "экспортToolStripMenuItem";
            экспортToolStripMenuItem.Size = new Size(79, 24);
            экспортToolStripMenuItem.Text = "Экспорт";
            // 
            // экспортНевозвращенныхКнигToolStripMenuItem
            // 
            экспортНевозвращенныхКнигToolStripMenuItem.Name = "экспортНевозвращенныхКнигToolStripMenuItem";
            экспортНевозвращенныхКнигToolStripMenuItem.Size = new Size(325, 26);
            экспортНевозвращенныхКнигToolStripMenuItem.Text = "Экспорт невозвращенных выдач";
            экспортНевозвращенныхКнигToolStripMenuItem.Click += экспортНевозвращенныхКнигToolStripMenuItem_Click;
            // 
            // экспортВозвращенныхВыдачToolStripMenuItem
            // 
            экспортВозвращенныхВыдачToolStripMenuItem.Name = "экспортВозвращенныхВыдачToolStripMenuItem";
            экспортВозвращенныхВыдачToolStripMenuItem.Size = new Size(325, 26);
            экспортВозвращенныхВыдачToolStripMenuItem.Text = "Экспорт возвращенных выдач";
            экспортВозвращенныхВыдачToolStripMenuItem.Click += экспортВозвращенныхВыдачToolStripMenuItem_Click;
            // 
            // экспортВыдачВТекущемМесяцеToolStripMenuItem
            // 
            экспортВыдачВТекущемМесяцеToolStripMenuItem.Name = "экспортВыдачВТекущемМесяцеToolStripMenuItem";
            экспортВыдачВТекущемМесяцеToolStripMenuItem.Size = new Size(325, 26);
            экспортВыдачВТекущемМесяцеToolStripMenuItem.Text = "Экспорт выдач в текущем месяце";
            экспортВыдачВТекущемМесяцеToolStripMenuItem.Click += экспортВыдачВТекущемМесяцеToolStripMenuItem_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 177);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.Size = new Size(1185, 366);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(label7);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(1185, 149);
            panel1.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(946, 15);
            label7.Name = "label7";
            label7.Size = new Size(227, 80);
            label7.TabIndex = 5;
            label7.Text = "Примечание: красным цветом \r\nвыделены те записи, выдача \r\nкоторых произошла более \r\nмесяца назад";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton3);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Location = new Point(311, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(315, 123);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Фильтрация";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(170, 75);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(119, 24);
            radioButton3.TabIndex = 0;
            radioButton3.Text = "возвращены";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(170, 28);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(134, 24);
            radioButton2.TabIndex = 0;
            radioButton2.Text = "еще на выдаче";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(16, 26);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(148, 24);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "сбросить фильтр";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 23);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 3;
            label1.Text = "Поиск";
            // 
            // button2
            // 
            button2.Location = new Point(632, 66);
            button2.Name = "button2";
            button2.Size = new Size(197, 37);
            button2.TabIndex = 1;
            button2.Text = "Отправить уведомление";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(632, 15);
            button1.Name = "button1";
            button1.Size = new Size(197, 37);
            button1.TabIndex = 1;
            button1.Text = "Изменить статус";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 58);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(285, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(textBox6);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(textBox5);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(335, 127);
            panel2.Name = "panel2";
            panel2.Size = new Size(523, 309);
            panel2.TabIndex = 7;
            panel2.Visible = false;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(206, 62);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(287, 27);
            textBox3.TabIndex = 1;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(225, 65);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(125, 27);
            textBox6.TabIndex = 5;
            textBox6.Visible = false;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "На выдаче", "Возвращена" });
            comboBox1.Location = new Point(206, 206);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(287, 28);
            comboBox1.TabIndex = 4;
            // 
            // button3
            // 
            button3.Location = new Point(225, 256);
            button3.Name = "button3";
            button3.Size = new Size(268, 36);
            button3.TabIndex = 2;
            button3.Text = "Отправить уведомление на email";
            button3.UseVisualStyleBackColor = true;
            button3.Visible = false;
            button3.Click += button3_Click;
            // 
            // button5
            // 
            button5.Location = new Point(22, 256);
            button5.Name = "button5";
            button5.Size = new Size(123, 36);
            button5.TabIndex = 2;
            button5.Text = "Отменить";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(370, 256);
            button4.Name = "button4";
            button4.Size = new Size(123, 36);
            button4.TabIndex = 3;
            button4.Text = "OK";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(206, 156);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(287, 27);
            textBox5.TabIndex = 1;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(206, 108);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(287, 27);
            textBox4.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(206, 20);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(287, 27);
            textBox2.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 206);
            label6.Name = "label6";
            label6.Size = new Size(52, 20);
            label6.TabIndex = 0;
            label6.Text = "Статус";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 159);
            label5.Name = "label5";
            label5.Size = new Size(97, 20);
            label5.TabIndex = 0;
            label5.Text = "Дата выдачи";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 111);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 0;
            label4.Text = "Читатель";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 65);
            label3.Name = "label3";
            label3.Size = new Size(160, 20);
            label3.TabIndex = 0;
            label3.Text = "Наименование книги";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 23);
            label2.Name = "label2";
            label2.Size = new Size(147, 20);
            label2.TabIndex = 0;
            label2.Text = "№ записи о выдаче";
            // 
            // History
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1185, 543);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "History";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "История выдачи книг";
            Load += History_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem менюToolStripMenuItem;
        private ToolStripMenuItem наГлавнуюToolStripMenuItem;
        private DataGridView dataGridView1;
        private Panel panel1;
        private GroupBox groupBox1;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label1;
        private Button button1;
        private TextBox textBox1;
        private Panel panel2;
        private TextBox textBox2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox comboBox1;
        private Button button5;
        private Button button4;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox6;
        private ToolStripMenuItem экспортToolStripMenuItem;
        private ToolStripMenuItem экспортНевозвращенныхКнигToolStripMenuItem;
        private ToolStripMenuItem экспортВозвращенныхВыдачToolStripMenuItem;
        private ToolStripMenuItem экспортВыдачВТекущемМесяцеToolStripMenuItem;
        private Label label7;
        private Button button2;
        private Button button3;
    }
}