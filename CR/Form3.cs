using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CR.ModelEF;

namespace CR
{
    public partial class Form3 : Form
    {
        public Model1 db { get; set; }
        public Form3()
        {
            InitializeComponent();
            db = new Model1();
        }
        void StartLoad()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = db.Tenants.ToList();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "rent_MallDataSet1.Tenants". При необходимости она может быть перемещена или удалена.
            this.tenantsTableAdapter.Fill(this.rent_MallDataSet1.Tenants);
            StartLoad();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Close();
        }
    }
}
