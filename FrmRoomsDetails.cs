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
    public partial class FrmRoomsDetails : Form
    {
        string Flag = "";

        private static string myConn = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/HotelData.accdb";
        static OleDbConnection conn = new OleDbConnection(myConn);
        OleDbCommand cmd = new OleDbCommand();
        public void SetConnection()
        {
            if(conn.State==ConnectionState.Closed)
            {
                conn.Open();
                //MessageBox.Show("Connection Open");
            }
        }

        public FrmRoomsDetails()
        {
            InitializeComponent();
            SetConnection();
            ctrlGotFocus();
            ctrlLostFocus();

        }
        OleDbDataReader dr;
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

        private void lblRoomRate_Click(object sender, EventArgs e)
        {

        }

        private void cmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtRoomRate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRoomNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (Flag == "M" || Flag == "D")
                {
                    SetConnection();
                    cmd = new OleDbCommand("Select * from RoomDetail where RoomNo=" + txtRoomNo.Text + "", conn);
                    OleDbDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        txtRoomNo.Text = dr["RoomNo"].ToString();
                        cmbRoomCategory.Text = dr["RoomCategory"].ToString();
                        cmbRoomType.Text = dr["RoomType"].ToString();
                        txtRoomRate.Text = dr["RoomRate"].ToString();
                        cmbStatus.Text = dr["Status"].ToString();
                    }


                    if (Flag == "D")
                    {
                        string msg = "You Want To Delete??";
                        DialogResult result = MessageBox.Show(msg, "Confirm Deletion", MessageBoxButtons.YesNo);
                        if (result == DialogResult.Yes)
                        {
                            cmd = new OleDbCommand("Delete from RoomDetail where RoomNo=" + txtRoomNo.Text + "", conn);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Record Delete...");
                            FormClear();
                            Flag = "";
                            btnNew.Focus();
                        }
                        else
                        {
                            FormClear();
                            Flag = "";
                            btnNew.Focus();
                        }
                    }
                }
                if(Flag=="A"|| Flag=="M")
                {
                    cmbRoomCategory.Focus();

                }
               
                
               
            }
        }

        private void cmbRoomCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmbRoomType.Focus();
            }
        }

        private void cmbRoomType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtRoomRate.Focus();
            }
        }

        private void txtRoomRate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmbStatus.Focus();
            }
        }

        private void cmbStatus_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();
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

        private void FrmRoomsDetails_Load(object sender, EventArgs e)
        {
            
        }
        
        private bool ValidateRoomNo()
        {
            bool bStatus = true;
            if (txtRoomNo.Text == "")
            {
                ErrorProvider.SetError(txtRoomNo, "Please Enter Room No");
                bStatus = false;
            }
            else
            {
                ErrorProvider.SetError(txtRoomNo, "");

            }
            return bStatus;
        }

        private void lblManageRoom_Click(object sender, EventArgs e)
        {

        }

        private void txtRoomNo_Validated(object sender, EventArgs e)
        {

        }

        private void txtRoomNo_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomNo();
        }
        private bool ValidateRoomCategory()
        {
            bool bSatus = true;
            if (cmbRoomCategory.SelectedIndex < 0)
            {
                ErrorProvider.SetError(cmbRoomCategory, "Please Select Room Category");
                bSatus = false;
            }
            else
            {
                ErrorProvider.SetError(cmbRoomCategory, "");
            }
            return bSatus;
        }

        private void cmbRoomCategory_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomCategory();
        }
        private bool ValidateRoomType()
        {
            bool bStatus = true;
            if (cmbRoomType.SelectedIndex < 0)
            {
                ErrorProvider.SetError(cmbRoomType, "please select RoomType");
                bStatus = false;
            }
            else
            {
                ErrorProvider.SetError(cmbRoomType, "");
            }
            return bStatus;
        }
       
               


        private void ValidateRoomsDetails()
        {
            bool bValidNumber = ValidateRoomNo();
            bool bValidCategory = ValidateRoomCategory();
        bool bValidRoomType = ValidateRoomType();
            bool bValidRate = ValidateRoomRate();
            bool bValidateStatus = ValidateStatus();
            if(bValidNumber && bValidCategory && bValidRoomType && bValidRate && bValidateStatus)
            {
                MessageBox.Show("Data will be saved");
            }
            else
            {
                MessageBox.Show("Please enter valid data");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ValidateRoomsDetails();
            SetConnection();
            if (Flag == "A")
            {
                cmd = new OleDbCommand("Insert Into RoomDetail(RoomNo,RoomCategory,RoomType,RoomRate,Status)values(" + txtRoomNo.Text + ",'" + cmbRoomCategory.Text + "','" + cmbRoomType.Text + "'," + txtRoomRate.Text + ",'" + cmbStatus.Text + "')", conn);
                cmd.ExecuteNonQuery();
                
            }
            else if(Flag=="M")
            {
                cmd = new OleDbCommand("Update RoomDetail set RoomCategory='" + cmbRoomCategory.Text + "',RoomType='" + cmbRoomType.Text + "',RoomRate=" + txtRoomRate.Text + ",Status='" + cmbStatus.Text +  "' where RoomNo=" +txtRoomNo.Text+"", conn);
                cmd.ExecuteNonQuery();
            }
            Flag = "";
            FormClear();
            btnNew.Focus();
           
            
                
        }

        private void cmbRoomType_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomType();
        }
        private bool ValidateRoomRate()
        {
            bool bStatus = true;
            if (txtRoomRate.Text == "")
            {
                ErrorProvider.SetError(txtRoomRate, "please enter a RoomRate");
                bStatus = false;
            }
            else
            {
                ErrorProvider.SetError(txtRoomRate, "");


            }
            return bStatus;
        }

        private void txtRoomRate_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomRate();
        }
        private bool ValidateStatus()
        {
            bool bStatus = true;
            if(cmbStatus.SelectedIndex<0)
            {
                ErrorProvider.SetError(cmbStatus, "Please select Status");
                bStatus = false;
            }
            else
            {
                ErrorProvider.SetError(cmbStatus, "");

            }
            return bStatus;
        }

        private void cmbStatus_Validating(object sender, CancelEventArgs e)
        {
            ValidateStatus();
        }

        private void txtRoomNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar)&&!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show(" Enter Number or Digits Only...", "errer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtRoomNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRoomRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar)&&!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter Number or Digits Only...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Flag = "A";
            SetConnection();
            cmd = new OleDbCommand("Select max(RoomNo) from RoomDetail", conn);
            if(System.DBNull.Value==cmd.ExecuteScalar())
            {
                txtRoomNo.Text = Convert.ToString(1);
            }
            else
            {
                int i = Convert.ToInt32(cmd.ExecuteScalar());
                txtRoomNo.Text = Convert.ToString(i + 1);
            }
            conn.Close();
            txtRoomNo.Focus();

           

        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            FormClear();
            Flag = "M";
            txtRoomNo.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            FormClear();
            Flag = "D";
            txtRoomNo.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


