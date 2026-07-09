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
    public partial class FrmCheckIn : Form
    {
        string Flag = " ";
        private static string myConn = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/HotelData.accdb";

        static  OleDbConnection conn = new OleDbConnection(myConn);
        OleDbCommand cmd = new OleDbCommand();
        public void setConnection()
        {
            if(conn.State ==ConnectionState.Closed )
            {
                conn.Open();
               // MessageBox.Show("Connection open");
            }
        }
        public FrmCheckIn()
        {
            InitializeComponent();
            ctrlGotFocus();
            ctrlLostFocus();
            setConnection();
            FormClear();

        }
        private void FormClear()
        {
            foreach (Control c in panel3.Controls )
            {
                if(c is TextBox || c is ComboBox)
                {
                    c.Text = "";
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmCheckIn_Load(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            ValidateCheckIn();
            setConnection();
            cmd = new OleDbCommand("Insert Into CheckIn (GuestId,GName,RoomNo,CheckInDate,CheckOutDate,AdvancePayment)values(" + txtGuestId.Text + ",'" + txtName.Text + "'," + txtRoomNo.Text + ",#" + dtpCheckIn.Text + "#,#" + dtpCheckOut.Text + "#," + txtAdavancePayment.Text + ")", conn);
            cmd.ExecuteNonQuery();
            
            
            //cmd = new OleDbCommand("Update RoomDetail set Status='" + "Booked" +"' where RoomNo="+txtRoomNo.Text+"", conn);
            //cmd.ExecuteNonQuery();
            FormClear();
            txtGuestId.Focus();





        }
        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtGuestId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // if(Flag =="A")
                // {
                cmd = new OleDbCommand("Select * from RoomBooking where GuestId=" + txtGuestId.Text + "", conn);
                OleDbDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    txtGuestId.Text = dr["GuestId"].ToString();
                    txtName.Text = dr["GName"].ToString();
                    txtRoomNo.Text = dr["RoomNo"].ToString();
                    dtpCheckIn.Text = dr["CheckInDate"].ToString();
                    dtpCheckOut.Text = dr["CheckOutDate"].ToString();
                    
                    

                }
                    
                    
                   // Flag = "";
                   // FormClear();
                    
                //}

                txtName.Focus();
            }
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtRoomNo.Focus();
            }
        }

        private void txtRoomNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dtpCheckIn.Focus();
            }
        }

        private void dtpCheckIn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dtpCheckOut.Focus();
            }
        }

        private void dtpCheckOut_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAdavancePayment.Focus();
            }
        }

        private void txtAdavancePayment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCheckIn.Focus();
            }
        }
        private void OnFocus(object sender, EventArgs e)
        {
            var ctrl = sender as Control;
            ctrl.Tag = ctrl.BackColor;
            ctrl.BackColor = Color.LightCyan;
        }
        private void OnLostFocus(object sender, EventArgs e)
        {
            var ctrl = sender as Control;
            ctrl.Tag = ctrl.BackColor;
            ctrl.BackColor = Color.White;
        }
        private void ctrlGotFocus()
        {
            foreach (Control c in panel2.Controls)
            {
                if (c is TextBox || c is ComboBox)
                {
                    c.GotFocus += OnFocus;
                }

            }
        }
        private void ctrlLostFocus()
        {
            foreach (Control c in panel2.Controls)
            {
                if (c is TextBox || c is ComboBox)
                {
                    c.LostFocus += OnLostFocus;

                }

            }
        }
        private bool ValidateGuestId()
        {
            bool bStatus = true;
            if (txtGuestId.Text == "")
            {
                ErrorProvider.SetError(txtGuestId, "Please Enter Guest Id");
                bStatus = false;
            }
            else
            {
                ErrorProvider.SetError(txtGuestId, "");
            }
            
            return bStatus;
        }

        private void txtGuestId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGuestId_Validating(object sender, CancelEventArgs e)
        {
            ValidateGuestId();
        }
        private bool ValidateName()
        {
            bool bStatus = true;
            if(txtName.Text=="")
            {
                ErrorProvider.SetError(txtName, "Please Enter Name");
                bStatus = false;
            }
            else
            {
                ErrorProvider.SetError(txtName, "");

            }
            return bStatus;
        }

        private void txtName_Validating(object sender, CancelEventArgs e)
        {
            ValidateName();
        }
        private bool ValidateRoomNo()
        {
            bool bStatus = true;
            if (txtRoomNo.Text == "")
            {
                ErrorProvider.SetError(txtRoomNo, "Please Enter RoomNo");
                bStatus = false;
            }
            else
            {
                ErrorProvider.SetError(txtRoomNo,"");

            }
            return bStatus;
        }

        private void txtRoomNo_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomNo();
        }
        private void ValidateCheckIn()
        {
            bool bvalidGuestId = ValidateGuestId();
            bool bvalidName = ValidateRoomNo();
            bool bvalidRoomNo = ValidateRoomNo();
            if(bvalidGuestId && bvalidName && bvalidRoomNo)
            {
                MessageBox.Show("Check In Successfully...");
            }
            else
            {
                MessageBox.Show("Check In Not Successfully");
            }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter only characters...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void txtRoomNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter  number or digits only...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void txtAdavancePayment_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter number or digits only...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

