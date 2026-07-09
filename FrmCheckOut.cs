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
    public partial class FrmCheckOut : Form
    {

        private static string myConn = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/HotelData.accdb";
        static OleDbConnection conn = new OleDbConnection(myConn);
        OleDbCommand cmd = new OleDbCommand();
        public void setConnection()
        {
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
               // MessageBox.Show("Connection open");
            }
        }
            public FrmCheckOut()
        {
            InitializeComponent();
            ctrlGotFocus();
            ctrlLostFocus();
            setConnection();
            FormClear();
        }
        private void FormClear()
        {
            foreach (Control c in panel2.Controls)
            {
                if (c is TextBox || c is ComboBox)
                {
                    c.Text = "";
                }
            }
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtGuestId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGuestId_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode ==Keys.Enter)
            {
                setConnection();
               // if(Flag=="A")
               // {
                    cmd = new OleDbCommand("Select * from RoomBooking where GuestId=" + txtGuestId.Text + "", conn);
                    OleDbDataReader dr = cmd.ExecuteReader();
                    while(dr.Read())
                    {
                        txtGuestId.Text = dr["GuestId"].ToString();
                        txtName.Text = dr["GName"].ToString();
                        txtRoomNo.Text = dr["RoomNo"].ToString();
                        dtpCheckIn.Text = dr["CheckInDate"].ToString();
                        dtpCheckOut.Text = dr["CheckOutDate"].ToString();
                        txtNoOfDays.Text = dr["NoOfDays"].ToString();
                    }
                    
                //}
                /*setConnection();
                if (Flag == "A")
                {
                    cmd = new OleDbCommand("Update CheckOut set GName='" + txtName.Text + "',RoomNo=" + txtRoomNo.Text + ",CheckInDate=#" + dtpCheckIn.Text + "#,CheckOutDate=#" + dtpCheckOut.Text + "#,NoOfDays=" + txtNoOfDays.Text + " ", conn);
                    cmd.ExecuteNonQuery();

                    

                }
                Flag = "";
                FormClear();*/
                txtName.Focus();


            }

        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode ==Keys.Enter )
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
                txtNoOfDays.Focus();
            }
        }

        private void txtNoOfDays_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCheckOut.Focus();
            }
        }

        
        private void OnFocus(object sender, EventArgs e)
        {
            var ctrl = sender as Control;
            ctrl.Tag = ctrl.BackColor;
            ctrl.BackColor = Color.Linen;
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
            if(txtGuestId.Text  =="")
            {
                errorProvider1.SetError(txtGuestId, "please enter GuestId");
                bStatus = false;
                
            }
            else
            {
                errorProvider1.SetError(txtGuestId, "");

            }
            return bStatus;
        }

        private void txtGuestId_Validating(object sender, CancelEventArgs e)
        {
            ValidateGuestId();
        }
        private bool ValidateName()
        {
            bool bStatus = true;
            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtName, "please enter Name");

                bStatus = false;
            }
            else
            {
                errorProvider1.SetError(txtName, "");
            }
            return bStatus;
            
        
        }
        private bool ValidateRoomNo()
        {
            bool bStatus = true;
            if (txtRoomNo.Text == "")
            {
                errorProvider1.SetError(txtRoomNo, "Please Enter Room No");
                bStatus = false;
            }
            else
            {
                errorProvider1.SetError(txtRoomNo, "");

            }
            return bStatus;
        }
        private bool  ValidateCheckIn()
        {
            bool bStatus = true;
            if (dtpCheckIn.Text == "")

            {
                errorProvider1.SetError(dtpCheckIn, "please select CheckInDate");
                bStatus = false;

            }
            else
            {
                errorProvider1.SetError(dtpCheckIn, "");
            }
            return bStatus;
        }
        private bool ValidateCheckOut()
        {
            bool bStatus = true;
            if (dtpCheckOut.Text == "")

            {
                errorProvider1.SetError(dtpCheckOut, "please select CheckOutDate");
                bStatus = false;

            }
            else
            {
                errorProvider1.SetError(dtpCheckOut, "");
            }
            return bStatus;
        }
        




        private void txtName_Validating(object sender, CancelEventArgs e)
        {
            ValidateName();
        }

        private void txtRoomNo_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomNo();
        }

        private void dtpCheckIn_Validating(object sender, CancelEventArgs e)
        {
            ValidateCheckIn();
        }

        private void dtpCheckOut_Validating(object sender, CancelEventArgs e)
        {
            ValidateCheckOut();
        }

        private void txtNoOfDays_Validating(object sender, CancelEventArgs e)
        {
            

        }

        

        
        private void ValidateCheckOutDate()
        {
            bool bvalidGuestId = ValidateGuestId();
            bool bvalidName = ValidateName();
            bool bvalidRoomNo = ValidateRoomNo();
            bool bvalidCheckInDate = ValidateCheckIn();
            bool bvalidCheckOutDate = ValidateCheckOut();

            if (bvalidGuestId && bvalidName && bvalidRoomNo && bvalidCheckInDate && bvalidCheckOutDate)
            {
                MessageBox.Show("CheckOut Successfully");
            }
            else
            {
                MessageBox.Show("Check Out Not Successfully");
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            ValidateCheckOutDate();
            setConnection();
            cmd = new OleDbCommand("Insert Into CheckOut (GuestId,GName,RoomNo,CheckInDate,CheckOutDate,NoOfDays)values(" + txtGuestId.Text + ",'" + txtName.Text + "'," + txtRoomNo.Text + ",#" + dtpCheckIn.Text + "#,#" + dtpCheckOut.Text + "#," + txtNoOfDays.Text + ")", conn);
            cmd.ExecuteNonQuery();

            

            cmd = new OleDbCommand("Update RoomDetail set Status='"+"Available"+"' where RoomNo="+ txtRoomNo.Text +"", conn);
            cmd.ExecuteNonQuery();






            FormClear();
            txtGuestId.Focus();
            
            
            
            
            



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
                DialogResult da = MessageBox.Show("Enter number or digits only...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void lblCheckOut_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            GuestBill f = new GuestBill();
            f.Show();
        }

        private void FrmCheckOut_Load(object sender, EventArgs e)
        {

        }
    }
}
