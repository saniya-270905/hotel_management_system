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

namespace WindowsFormsApplicationProject
{
    public partial class FrmLogin : Form
    {

        private static string myConn = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/HotelData.accdb";
        public OleDbConnection conn = new OleDbConnection(myConn);
        OleDbCommand cmd = new OleDbCommand();
        private object Connection;

        public void setConnection()
        {
            if (conn.State==ConnectionState.Closed)
            {
                conn.Open();
                // MessageBox.Show("Connection open");
            }
            else
            {
                return;
                conn.Open();
                // MessageBox.Show("Connection open");
            }
        }
        public FrmLogin()
        {
            InitializeComponent();
            setConnection();
            FormClear();
        }
        private void FormClear()
        {
            foreach (Control c in panel1.Controls)
            {
                if (c is TextBox || c is ComboBox)
                {
                    c.Text = "";
                }
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(100, 0, 0, 0);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar==(char)Keys.Enter)
            {
                btnLogin.Focus();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            setConnection();
            cmd = new OleDbCommand("Select * from Login where UserName='" + txtUserName.Text + "' and '" + txtPassword.Text + "'", conn);
            OleDbDataReader dr = cmd.ExecuteReader();
            if(dr.HasRows==true)
            {
                MessageBox.Show("Correct Login");
            }
            else
            {
                MessageBox.Show("Incorrect Login");
            }
            FrmMainBoard f = new FrmMainBoard();
            f.Show();
        }
    }
}
