using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace LastProject
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cs = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\omarb\\OneDrive\\سطح المكتب\\تطبيقات VS\\LastProject\\LastProject\\Database1.mdf\";Integrated Security=True";
            SqlConnection conn = new SqlConnection(cs);
            SqlCommand command = new SqlCommand("select * from CCC", conn);
            conn.Open();
            SqlDataReader dr = command.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;
            conn.Close();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1_Click(null, null);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = Row.Cells[0].Value.ToString();
                textBox2.Text = Row.Cells[1].Value.ToString();
                textBox3.Text = Row.Cells[2].Value.ToString();
                textBox5.Text = Row.Cells[3].Value.ToString();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string cs = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\omarb\\OneDrive\\سطح المكتب\\تطبيقات VS\\LastProject\\LastProject\\Database1.mdf\";Integrated Security=True";
            SqlConnection conn = new SqlConnection(cs);
            string sql = "insert into CCC values(@Id,@Name,@Age,@Mobile)";
            SqlCommand command = new SqlCommand(sql, conn);
            command.Parameters.Add("@Id",SqlDbType.Int).Value=textBox1.Text;
            command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = textBox2.Text;
            command.Parameters.Add("@Age", SqlDbType.Int).Value = textBox3.Text;
            command.Parameters.Add("@Mobile", SqlDbType.NVarChar).Value = textBox5.Text;
            conn.Open();
            command.ExecuteNonQuery();
            conn.Close();
            button1_Click(null, null);
            MessageBox.Show("تم اضافه البيانات بنجاح..");
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string cs = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\omarb\\OneDrive\\سطح المكتب\\تطبيقات VS\\LastProject\\LastProject\\Database1.mdf\";Integrated Security=True";
            SqlConnection conn = new SqlConnection(cs);
            string sql = "update CCC set name=@Name,age=@Age,mobile=@Mobile where id=@Id";
            SqlCommand command = new SqlCommand(sql, conn);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = textBox1.Text;
            command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = textBox2.Text;
            command.Parameters.Add("@Age", SqlDbType.Int).Value = textBox3.Text;
            command.Parameters.Add("@Mobile", SqlDbType.NVarChar).Value = textBox5.Text;
            conn.Open();
            command.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("تم تعديل البيانات بنجاح..");
            button1_Click(null,null);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string cs = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\omarb\\OneDrive\\سطح المكتب\\تطبيقات VS\\LastProject\\LastProject\\Database1.mdf\";Integrated Security=True";
            SqlConnection conn = new SqlConnection(cs);
            string sql = "delete from CCC where id = @Id";
            SqlCommand command = new SqlCommand(sql, conn);
            command.Parameters.Add("@Id", SqlDbType.Int).Value=textBox1.Text;
            conn.Open();
            command.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show ("تم حذف البيانات بنجاح");
            button1_Click(null, null);



        }
    }
}
