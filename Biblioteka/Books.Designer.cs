namespace Biblioteka
{
    partial class Books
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Books));
            menuStrip1 = new MenuStrip();
            менюToolStripMenuItem = new ToolStripMenuItem();
            наГлавнуюToolStripMenuItem = new ToolStripMenuItem();
            экспортToolStripMenuItem = new ToolStripMenuItem();
            экспортироватьСписокКнигToolStripMenuItem = new ToolStripMenuItem();
            экспортироватьСписокВыданныхКнигToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            radioButton9 = new RadioButton();
            radioButton8 = new RadioButton();
            radioButton5 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton7 = new RadioButton();
            radioButton6 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            button5 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            groupBox2 = new GroupBox();
            button9 = new Button();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            button6 = new Button();
            button4 = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            groupBox3 = new GroupBox();
            button8 = new Button();
            button7 = new Button();
            textBox6 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            panel3.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { менюToolStripMenuItem, экспортToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1218, 28);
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
            экспортToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { экспортироватьСписокКнигToolStripMenuItem, экспортироватьСписокВыданныхКнигToolStripMenuItem });
            экспортToolStripMenuItem.Name = "экспортToolStripMenuItem";
            экспортToolStripMenuItem.Size = new Size(79, 24);
            экспортToolStripMenuItem.Text = "Экспорт";
            // 
            // экспортироватьСписокКнигToolStripMenuItem
            // 
            экспортироватьСписокКнигToolStripMenuItem.Name = "экспортироватьСписокКнигToolStripMenuItem";
            экспортироватьСписокКнигToolStripMenuItem.Size = new Size(367, 26);
            экспортироватьСписокКнигToolStripMenuItem.Text = "Экспортировать список книг";
            экспортироватьСписокКнигToolStripMenuItem.Click += экспортироватьСписокКнигToolStripMenuItem_Click;
            // 
            // экспортироватьСписокВыданныхКнигToolStripMenuItem
            // 
            экспортироватьСписокВыданныхКнигToolStripMenuItem.Name = "экспортироватьСписокВыданныхКнигToolStripMenuItem";
            экспортироватьСписокВыданныхКнигToolStripMenuItem.Size = new Size(367, 26);
            экспортироватьСписокВыданныхКнигToolStripMenuItem.Text = "Экспортировать список выданных книг";
            экспортироватьСписокВыданныхКнигToolStripMenuItem.Click += экспортироватьСписокВыданныхКнигToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(1218, 183);
            panel1.TabIndex = 1;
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
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton9);
            groupBox1.Controls.Add(radioButton8);
            groupBox1.Controls.Add(radioButton5);
            groupBox1.Controls.Add(radioButton3);
            groupBox1.Controls.Add(radioButton7);
            groupBox1.Controls.Add(radioButton6);
            groupBox1.Controls.Add(radioButton4);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Location = new Point(395, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(459, 151);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Фильтрация";
            // 
            // radioButton9
            // 
            radioButton9.AutoSize = true;
            radioButton9.Location = new Point(278, 115);
            radioButton9.Name = "radioButton9";
            radioButton9.Size = new Size(85, 24);
            radioButton9.TabIndex = 4;
            radioButton9.TabStop = true;
            radioButton9.Text = "фэнтэзи";
            radioButton9.UseVisualStyleBackColor = true;
            radioButton9.CheckedChanged += radioButton9_CheckedChanged;
            // 
            // radioButton8
            // 
            radioButton8.AutoSize = true;
            radioButton8.Location = new Point(276, 87);
            radioButton8.Name = "radioButton8";
            radioButton8.Size = new Size(74, 24);
            radioButton8.TabIndex = 3;
            radioButton8.TabStop = true;
            radioButton8.Text = "ужасы";
            radioButton8.UseVisualStyleBackColor = true;
            radioButton8.CheckedChanged += radioButton8_CheckedChanged;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Location = new Point(150, 114);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(95, 24);
            radioButton5.TabIndex = 2;
            radioButton5.TabStop = true;
            radioButton5.Text = "мемуары";
            radioButton5.UseVisualStyleBackColor = true;
            radioButton5.CheckedChanged += radioButton5_CheckedChanged;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(150, 84);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(90, 24);
            radioButton3.TabIndex = 1;
            radioButton3.TabStop = true;
            radioButton3.Text = "комедия";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton7
            // 
            radioButton7.AutoSize = true;
            radioButton7.Location = new Point(277, 56);
            radioButton7.Name = "radioButton7";
            radioButton7.Size = new Size(169, 24);
            radioButton7.TabIndex = 0;
            radioButton7.TabStop = true;
            radioButton7.Text = "научная литература";
            radioButton7.UseVisualStyleBackColor = true;
            radioButton7.CheckedChanged += radioButton7_CheckedChanged;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.Location = new Point(277, 26);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(127, 24);
            radioButton6.TabIndex = 0;
            radioButton6.TabStop = true;
            radioButton6.Text = "публицистика";
            radioButton6.UseVisualStyleBackColor = true;
            radioButton6.CheckedChanged += radioButton6_CheckedChanged;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(150, 26);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(108, 24);
            radioButton4.TabIndex = 0;
            radioButton4.TabStop = true;
            radioButton4.Text = "фантастика";
            radioButton4.UseVisualStyleBackColor = true;
            radioButton4.CheckedChanged += radioButton4_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(150, 56);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(90, 24);
            radioButton2.TabIndex = 0;
            radioButton2.TabStop = true;
            radioButton2.Text = "детектив";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(15, 26);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(125, 24);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "без фильтров";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // button5
            // 
            button5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button5.Location = new Point(984, 94);
            button5.Name = "button5";
            button5.Size = new Size(213, 37);
            button5.TabIndex = 1;
            button5.Text = "Оформить выдачу";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click_1;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button3.Location = new Point(984, 136);
            button3.Name = "button3";
            button3.Size = new Size(213, 37);
            button3.TabIndex = 1;
            button3.Text = "Списать";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.Location = new Point(984, 51);
            button2.Name = "button2";
            button2.Size = new Size(213, 37);
            button2.TabIndex = 1;
            button2.Text = "Изменить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(984, 8);
            button1.Name = "button1";
            button1.Size = new Size(213, 37);
            button1.TabIndex = 1;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 58);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(340, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 218);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.Size = new Size(1218, 370);
            dataGridView1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(groupBox2);
            panel2.Location = new Point(299, 152);
            panel2.Name = "panel2";
            panel2.Size = new Size(612, 286);
            panel2.TabIndex = 3;
            panel2.Visible = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button9);
            groupBox2.Controls.Add(comboBox2);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(textBox5);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(button6);
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(610, 284);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Выдача книги читателю";
            // 
            // button9
            // 
            button9.Location = new Point(22, 229);
            button9.Name = "button9";
            button9.Size = new Size(177, 35);
            button9.TabIndex = 4;
            button9.Text = "Добавить читателя";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(270, 92);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(318, 28);
            comboBox2.TabIndex = 3;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(270, 37);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(318, 28);
            comboBox1.TabIndex = 3;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1.TextChanged += comboBox1_TextChanged;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(270, 170);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(318, 27);
            textBox5.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(270, 135);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(318, 27);
            textBox4.TabIndex = 2;
            // 
            // button6
            // 
            button6.Location = new Point(468, 227);
            button6.Name = "button6";
            button6.Size = new Size(120, 35);
            button6.TabIndex = 1;
            button6.Text = "ОК";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button4
            // 
            button4.Location = new Point(352, 227);
            button4.Name = "button4";
            button4.Size = new Size(110, 35);
            button4.TabIndex = 1;
            button4.Text = "Отменить";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 138);
            label5.Name = "label5";
            label5.Size = new Size(163, 20);
            label5.TabIndex = 0;
            label5.Text = "Учетный номер книги";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 173);
            label4.Name = "label4";
            label4.Size = new Size(160, 20);
            label4.TabIndex = 0;
            label4.Text = "Наименование книги";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 95);
            label3.Name = "label3";
            label3.Size = new Size(241, 20);
            label3.TabIndex = 0;
            label3.Text = "Фамилия, имя, отчество читателя";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 44);
            label2.Name = "label2";
            label2.Size = new Size(189, 20);
            label2.TabIndex = 0;
            label2.Text = "Номер карточки читателя";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.None;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(groupBox3);
            panel3.Location = new Point(354, 140);
            panel3.Name = "panel3";
            panel3.Size = new Size(522, 313);
            panel3.TabIndex = 4;
            panel3.Visible = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button8);
            groupBox3.Controls.Add(button7);
            groupBox3.Controls.Add(textBox6);
            groupBox3.Controls.Add(textBox3);
            groupBox3.Controls.Add(textBox2);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label6);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(520, 311);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Списание книги";
            // 
            // button8
            // 
            button8.Location = new Point(215, 254);
            button8.Name = "button8";
            button8.Size = new Size(132, 43);
            button8.TabIndex = 2;
            button8.Text = "Отменить";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.Location = new Point(367, 254);
            button7.Name = "button7";
            button7.Size = new Size(132, 43);
            button7.TabIndex = 2;
            button7.Text = "Списать";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(205, 109);
            textBox6.Multiline = true;
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(294, 124);
            textBox6.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(205, 70);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(294, 27);
            textBox3.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(205, 34);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(294, 27);
            textBox2.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(16, 112);
            label8.Name = "label8";
            label8.Size = new Size(142, 20);
            label8.TabIndex = 0;
            label8.Text = "Причина списания";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 73);
            label7.Name = "label7";
            label7.Size = new Size(160, 20);
            label7.TabIndex = 0;
            label7.Text = "Наименование книги";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 37);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 0;
            label6.Text = "Код книги";
            // 
            // Books
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1218, 588);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Books";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учет книжного фонда";
            Activated += Books_Activated;
            Load += Books_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel3.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem менюToolStripMenuItem;
        private ToolStripMenuItem наГлавнуюToolStripMenuItem;
        private Panel panel1;
        private GroupBox groupBox1;
        private Button button3;
        private Button button2;
        private Button button1;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private Label label1;
        private RadioButton radioButton4;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Panel panel2;
        private GroupBox groupBox2;
        private Button button4;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox textBox5;
        private TextBox textBox4;
        private Button button6;
        private Label label5;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private Button button5;
        private ToolStripMenuItem экспортToolStripMenuItem;
        private ToolStripMenuItem экспортироватьСписокКнигToolStripMenuItem;
        private ToolStripMenuItem экспортироватьСписокВыданныхКнигToolStripMenuItem;
        private Panel panel3;
        private GroupBox groupBox3;
        private Label label8;
        private Label label7;
        private Label label6;
        private Button button8;
        private Button button7;
        private TextBox textBox6;
        private TextBox textBox3;
        private TextBox textBox2;
        private RadioButton radioButton5;
        private RadioButton radioButton3;
        private RadioButton radioButton8;
        private RadioButton radioButton7;
        private RadioButton radioButton6;
        private RadioButton radioButton9;
        private Button button9;
    }
}