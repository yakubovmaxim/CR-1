using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CR
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 formarend = new Form3();
            formarend.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 formtc = new Form4();
            formtc.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            label3.Text = CurrentUser.FIO;
            label2.Text = CurrentUser.Role;
            if (label2.Text == "Администратор")
            {
                button3.Hide();
                button2.Show();+
            }
            if (label3.Text.StartsWith("Менеджер"))
            {
                button3.Show();
                button2.Hide();
            }
        }
    }
}
