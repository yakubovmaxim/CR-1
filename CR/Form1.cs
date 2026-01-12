using CR.ModelEF;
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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Model1 model = new Model1();
        private void button1_Click(object sender, EventArgs e)
        {
            var user = model.Workers.FirstOrDefault(x => x.Login == textBox1.Text && x.Password == textBox2.Text);

            if (user != null && user.Role != "Удален")
            {
                MessageBox.Show("Успешная авторизация");

                string fullName = $"{user.Second_Name} {user.First_Name} {user.Middle_Name}";
                string role = user.Role;

                CurrentUser.FIO = fullName;
                CurrentUser.Role = role;

                Form2 form2 = new Form2();
                form2.ShowDialog();
                this.Hide();


            }
            else if (user != null && user.Role == "Удален")
            {
                MessageBox.Show("К сожалению доступ отсутствует");
            }
            else
            {
                MessageBox.Show("Невернвй логин или пароль");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
