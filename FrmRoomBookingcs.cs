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
using System.Text.RegularExpressions;

namespace WindowsFormsApplicationProject
{
    public partial class FrmRoomBookingcs : Form
    {

        /*public static string setValuetext1;
        public static string setValuetext2;*/
        string Flag = "";

        private static string myConn = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/HotelData.accdb";
        static OleDbConnection conn = new OleDbConnection(myConn);
        OleDbCommand cmd = new OleDbCommand();
        DataTable dt = new DataTable();
        DataRow dr1;


        public void SetConnection()
        {
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
                //MessageBox.Show("Connection Open");
            }
        }



        public FrmRoomBookingcs()
        {
            InitializeComponent();
            SetConnection();
            ctrlGotFocus();
            DataBind();
            ctrlLostFocus();
        }
        public void DataBind()
        {
             
            SetConnection();
            OleDbCommand cmd = new OleDbCommand();
            cmd = new OleDbCommand("Select GuestId,GName,Gender,Address,City,ContactNo,EmailId,IdProof,IdProofNo,NoOfAdults,NoOfChildern, RoomNo,RoomCategory,RoomType,CheckInDate,CheckOutDate,NoOfDays,RoomRate from RoomBooking", conn);


            dt.Load(cmd.ExecuteReader());
            dataGridView1.DataSource = dt;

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

        private void lblGuestId_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmRoomBookingcs_Load(object sender, EventArgs e)
        {
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Poor Richard", 16, FontStyle.Bold);
            DataColumn GuestId;
            DataColumn GName;
            DataColumn Gender;
            DataColumn Address;
            DataColumn City;
            DataColumn ContactNo;
            DataColumn EmailId;
            DataColumn IdProof;
            DataColumn IdProofNo;
            DataColumn NoOfAdult;
            DataColumn NoOfChildern;
            DataColumn RoomNo;
            DataColumn RoomCategory;
            DataColumn RoomType;
            DataColumn CheckInDate;
            DataColumn CheckOutDate;
            DataColumn NoOfDays;
            DataColumn RoomRate;

            dt = new DataTable();

            GuestId = new DataColumn("GuestId", Type.GetType("System.Int32"));
            GName = new DataColumn("GName", Type.GetType("System.String"));
            Gender = new DataColumn("Gender", Type.GetType("System.String"));
            Address = new DataColumn("Address", Type.GetType("System.String"));
            City = new DataColumn("City", Type.GetType("System.String"));
            ContactNo = new DataColumn("ContactNo", Type.GetType("System.String"));
            EmailId = new DataColumn("EmailId", Type.GetType("System.String"));
            IdProof = new DataColumn("IdProof", Type.GetType("System.String"));
            IdProofNo = new DataColumn("IdProofNo", Type.GetType("System.String"));
            NoOfAdult = new DataColumn("NoOfAdults", Type.GetType("System.Int32"));
            NoOfChildern = new DataColumn("NoOfChildern", Type.GetType("System.Int32"));
            RoomNo = new DataColumn("RoomNo", Type.GetType("System.Int32"));
            RoomCategory = new DataColumn("RoomCategory", Type.GetType("System.String"));
            RoomType = new DataColumn("RoomType", Type.GetType("System.String"));
            CheckInDate = new DataColumn("CheckInDate", Type.GetType("System.String"));
            CheckOutDate = new DataColumn("CheckOutDate", Type.GetType("System.String"));
            NoOfDays = new DataColumn("NoOfDays", Type.GetType("System.Int32"));
            RoomRate = new DataColumn("RoomRate", Type.GetType("System.Int32"));
            //Food = new DataColumn("Food",Type.GetType("System.String"));

            dt.Columns.Add(GuestId);
            dt.Columns.Add(GName);
            dt.Columns.Add(Gender);
            dt.Columns.Add(Address);
            dt.Columns.Add(City);
            dt.Columns.Add(ContactNo);
            dt.Columns.Add(EmailId);
            dt.Columns.Add(IdProof);
            dt.Columns.Add(IdProofNo);
            dt.Columns.Add(NoOfAdult);
            dt.Columns.Add(NoOfChildern);
            dt.Columns.Add(RoomNo);
            dt.Columns.Add(RoomCategory);
            dt.Columns.Add(RoomType);
            dt.Columns.Add(CheckInDate);
            dt.Columns.Add(CheckOutDate);
            dt.Columns.Add(NoOfDays);
            dt.Columns.Add(RoomRate);
            //  dt.Columns.Add(Food);

        }

        private void lblRoomNo_Click(object sender, EventArgs e)
        {

        }

        private void txtGuestId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (Flag == "M" || Flag == "D")
                {

                    SetConnection();
                    cmd = new OleDbCommand("Select * from RoomBooking where GuestId=" + txtGuestId.Text + "", conn);
                    OleDbDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        txtGuestId.Text = dr["GuestId"].ToString();
                        txtName.Text = dr["GName"].ToString();
                        if (dr["Gender"].ToString() == "Male")
                        {
                            rdoMale.Checked = true;
                        }
                        else if (dr["Gender"].ToString() == "Female")
                        {
                            rdoFemale.Checked = true;
                        }
                        else if (dr["Gender"].ToString() == "Other")
                        {
                            rdoOther.Checked = true;
                        }
                        txtAddress.Text = dr["Address"].ToString();
                        txtCity.Text = dr["City"].ToString();
                        txtContactNo.Text = dr["ContactNo"].ToString();
                        txtEmail.Text = dr["EmailId"].ToString();
                        cmbIdProof.Text = dr["IdProof"].ToString();
                        txtIdNo.Text = dr["IdProofNo"].ToString();
                        txtNoOfAdult.Text = dr["NoOfAdults"].ToString();
                        txtNoOfChildern.Text = dr["NoOfChildern"].ToString();
                        cmbRoomNo.Text = dr["RoomNo"].ToString();
                        cmbRoomCategory.Text = dr["RoomCategory"].ToString();
                        cmbRoomType.Text = dr["RoomType"].ToString();
                        dtpCheckIn.Text = dr["CheckInDate"].ToString();
                        dtpCheckOut.Text = dr["CheckOutDate"].ToString();
                        txtNoOfDays.Text = dr["NoOfDays"].ToString();
                        txtRoomRate.Text = dr["RoomRate"].ToString();
                        /* string Food = "";
                         if (dr["Food"].ToString() == "BreakFast")
                         {
                             chkBreakFast.Checked = true;

                         }
                         if (dr["Food"].ToString() == "Lunch")
                         {
                             chkLunch.Checked = true;

                         }
                         if (dr["Food"].ToString() == "Dinner")
                         {
                             chkDinner.Checked = true;

                         }*/
                    }


                    if (Flag == "D")
                    {
                        string msg = "You want to delete??";
                        DialogResult result = MessageBox.Show(msg, "Confirm Deletion", MessageBoxButtons.YesNo);
                        if (result == DialogResult.Yes)
                        {
                            cmd = new OleDbCommand("Delete from RoomBooking where GuestId=" + txtGuestId.Text + "", conn);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Record Deleted...");
                            FormClear();
                            Flag = "";
                            btnNew.Focus();
                        }




                    }
                }


                if (Flag == "A" || Flag == "M")
                {
                    txtName.Focus();

                }
            }



        }

    






        private void txtAddress_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                txtCity.Focus();
            }
        }

        private void lblIdNo_Click(object sender, EventArgs e)
        {

        }

        private void txtCity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtContactNo.Focus();
            }

        }









        private void txtContactNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmail.Focus();
            }
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmbIdProof.Focus();
            }

        }

        private void cmbIdProof_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtIdNo.Focus();
            }
        }

        private void txtIdNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {



                txtNoOfAdult.Focus();
            }
        }

        private void txtNoOfAdult_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               
               txtNoOfChildern.Focus();
            }
        }

        private void txtNoOfChildern_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                
               cmbRoomCategory.Focus();
            }
        }

        private void cmbRoomNo_KeyDown(object sender, KeyEventArgs e)
        {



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

                SetConnection();
                cmd = new OleDbCommand("Select RoomNo   from RoomDetail where RoomCategory='" + cmbRoomCategory.Text + "' and  RoomType='" + cmbRoomType.Text + "'  and  Status='" + "Available" + "'", conn);
                OleDbDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {


                    cmbRoomNo.Items.Add(dr["RoomNo"]);
                }

                cmbRoomNo.Focus();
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
                DateTime date1 = dtpCheckIn.Value.Date;
                DateTime date2 = dtpCheckOut.Value.Date;
                int dateiff = ((TimeSpan)(date2 - date1)).Days;
                txtNoOfDays.Text = dateiff.ToString();

                txtNoOfDays.Focus();
            }
        }

        private void txtNoOfDays_KeyDown(object sender, KeyEventArgs e)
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
        private bool ValidateName()
        {
            bool bStatus = true;
            if (txtName.Text == "")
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
        private bool ValidateGender()
        {
            bool bStatus = true;
            if (rdoMale.Text == "")
            {
                ErrorProvider.SetError(rdoMale, "Please Select Gender");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(rdoMale, "");
            }
            return bStatus;
        }
        private bool ValidateAddress()
        {
            bool bStatus = true;
            if (txtAddress.Text == "")
            {
                ErrorProvider.SetError(txtAddress, "Please Enter Address");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(txtAddress, "");
            }
            return bStatus;
        }
        private bool ValidateCity()
        {
            bool bStatus = true;
            if (txtCity.Text == "")
            {
                ErrorProvider.SetError(txtCity, "Please Enter City");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(txtCity, "");
            }
            return bStatus;
        }
        private bool ValidateContactNo()
        {
            bool bStatus = true;
            if (txtContactNo.Text == "")
            {
                ErrorProvider.SetError(txtContactNo, "Please Enter Contact No.");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(txtContactNo, "");
            }
            return bStatus;
        }
        private bool ValidateEmailId()
        {
            bool bStatus = true;
            if (txtEmail.Text == "")
            {
                ErrorProvider.SetError(txtEmail, "Please Enter Email Id");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(txtEmail, "");
            }
            return bStatus;
        }
        private bool ValidateIdProof()
        {
            bool bStatus = true;
            if (cmbIdProof.SelectedIndex < 0)
            {
                ErrorProvider.SetError(cmbIdProof, "Please Select Proper Data");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(cmbIdProof, "");
            }
            return bStatus;
        }
        private bool ValidateIdProofNo()
        {
            bool bStatus = true;
            if (txtIdNo.Text == "")
            {
                ErrorProvider.SetError(txtIdNo, "Please Enter Id Proof No.");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(txtIdNo, "");
            }
            return bStatus;

        }
        private bool ValidateNoOfAdults()
        {
            bool bStatus = true;
            if (txtNoOfAdult.Text == "")
            {
                ErrorProvider.SetError(txtNoOfAdult, "Please Enter No Of Adults");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(txtNoOfAdult, "");
            }
            return bStatus;
        }
        private bool ValidateRoomNo()
        {
            bool bStatus = true;
            if (cmbRoomNo.Text == "")
            {
                ErrorProvider.SetError(cmbRoomNo, "Please Enter Room No");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(cmbRoomNo, "");
            }
            return bStatus;
        }
        private bool ValidateRoomCategory()
        {
            bool bStatus = true;
            if (cmbRoomCategory.SelectedIndex < 0)
            {
                ErrorProvider.SetError(cmbRoomCategory, "Please Select Proper Data");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(cmbRoomCategory, "");
            }
            return bStatus;
        }
        private bool ValidateRoomType()
        {
            bool bStatus = true;
            if (cmbRoomType.SelectedIndex < 0)
            {
                ErrorProvider.SetError(cmbRoomType, "Please Select Proper Data");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(cmbRoomType, "");
            }
            return bStatus;
        }
        private bool ValidateRoomRate()
        {
            bool bStatus = true;
            if (txtRoomRate.Text == "")
            {
                ErrorProvider.SetError(txtRoomRate, "Please Enter Room Rate");
                bStatus = false;

            }
            else
            {
                ErrorProvider.SetError(txtRoomRate, "");
            }
            return bStatus;
        }











        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter only characters...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

        }

        private void txtNoOfAdult_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter Number or Digits only... ", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtNoOfChildern_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter Number or Digits only...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void txtContactNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter Number or Digit only...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtRoomNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter Number or Digit only...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtRoomRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                DialogResult da = MessageBox.Show("Enter Number or Digit only...", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void txtGuestId_Validating(object sender, CancelEventArgs e)
        {
            ValidateGuestId();
        }

        private void txtName_Validating(object sender, CancelEventArgs e)
        {
            ValidateName();
        }

        private void rdoMale_Validating(object sender, CancelEventArgs e)
        {
            ValidateGender();
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            ValidateAddress();
        }

        private void txtCity_Validating(object sender, CancelEventArgs e)
        {
            ValidateCity();
        }

        private void txtContactNo_Validating(object sender, CancelEventArgs e)
        {
            ValidateContactNo();
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            ValidateEmailId();
        }

        private void cmbIdProof_Validating(object sender, CancelEventArgs e)
        {
            ValidateIdProof();
        }

        private void txtIdNo_Validating(object sender, CancelEventArgs e)
        {
            ValidateIdProofNo();
        }

        private void txtNoOfAdult_Validating(object sender, CancelEventArgs e)
        {
            ValidateNoOfAdults();
        }

        private void txtRoomNo_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomNo();
        }

        private void cmbRoomCategory_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomCategory();
        }

        private void cmbRoomType_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomType();
        }

        private void txtRoomRate_Validating(object sender, CancelEventArgs e)
        {
            ValidateRoomRate();
        }
        private void ValidateRoomBooking()
        {
            bool bvalidGuestId = ValidateGuestId();
            bool bvalidName = ValidateName();
            bool bvalidGender = ValidateGender();
            bool bvalidAddress = ValidateAddress();
            bool bvalidCity = ValidateCity();
            bool bvalidContactNo = ValidateContactNo();
            bool bvalidIdProof = ValidateIdProof();
            bool bvalidIdProofNo = ValidateIdProofNo();
            bool bvalidatNoOfAdults = ValidateNoOfAdults();
            bool bvalidRoomNo = ValidateRoomNo();
            bool bvalidRoomCategory = ValidateRoomCategory();
            bool bvalidRoomType = ValidateRoomType();
            bool bvalidRoomRate = ValidateRoomRate();
            if (bvalidGuestId && bvalidName && bvalidGender && bvalidAddress && bvalidCity && bvalidContactNo && bvalidIdProof && bvalidIdProofNo && bvalidatNoOfAdults && bvalidRoomNo && bvalidRoomCategory && bvalidRoomType && bvalidRoomRate)
            {
                MessageBox.Show("Data will be saved...");
            }



            else
            {
                MessageBox.Show("Please enter valid data");
            }



        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ValidateRoomBooking();
            SetConnection();
            cmd = new OleDbCommand("Update RoomDetail set Status='" + "Booked" + "' where RoomNo=" + cmbRoomNo.Text + "", conn);
            cmd.ExecuteNonQuery();
            if (Flag == "A")
            {
                String Gender = "";
                
                if (rdoMale.Checked == true)
                {
                    Gender = rdoMale.Text;

                }
                if (rdoFemale.Checked == true)
                {
                    Gender = rdoFemale.Text;

                }
                if (rdoOther.Checked == true)

                {
                    Gender = rdoOther.Text;
                }


                cmd = new OleDbCommand("Insert Into RoomBooking(GuestId,GName,Gender,Address,City,ContactNo,EmailId,IdProof,IdProofNo,NoOfAdults,NoOfChildern, RoomNo,RoomCategory,RoomType,CheckInDate,CheckOutDate,NoOfDays,RoomRate)values(" + txtGuestId.Text + ",'" + txtName.Text + "','" + Gender + "','" + txtAddress.Text + "','" + txtCity.Text + "','" + txtContactNo.Text + "','" + txtEmail.Text + "','" + cmbIdProof.Text + "','" + txtIdNo.Text + "'," + txtNoOfAdult.Text + "," + txtNoOfChildern.Text + "," + cmbRoomNo.Text + ",'" + cmbRoomCategory.Text + "','" + cmbRoomType.Text + "',#" + dtpCheckIn.Text + "#,#" + dtpCheckOut.Text + "#," + txtNoOfDays.Text + "," + txtRoomRate.Text + " )", conn);
                cmd.ExecuteNonQuery();
            }
               
            

           else if (Flag == "M")
            {
               String Gender = "";
                if (rdoMale.Checked == true)
                {
                    Gender = rdoMale.Text;

                }
                if (rdoFemale.Checked == true)
                {
                    Gender = rdoFemale.Text;

                }
                if (rdoOther.Checked == true)

                {
                    Gender = rdoOther.Text;
                }

                cmd = new OleDbCommand("Update RoomBooking set GName='" + txtName.Text + "',Gender='" + Gender + "',Address='" + txtAddress.Text + "',City='" + txtCity.Text + "',ContactNo='" + txtContactNo.Text + "',EmailId='" + txtEmail.Text + "',IdProof='" + cmbIdProof.Text + "',IdProofNo='" + txtIdNo.Text + "',NoOfAdults=" + txtNoOfAdult.Text + ",NoOfChildern=" + txtNoOfChildern.Text + ",RoomNo=" + cmbRoomNo.Text + ",RoomCategory='" + cmbRoomCategory.Text + "',RoomType='" + cmbRoomType.Text + "',CheckInDate=#" + dtpCheckIn.Text + "#,CheckOutDate=#" + dtpCheckOut.Text + "#,NoOfDays=" + txtNoOfDays.Text + ",RoomRate=" + txtRoomRate.Text+" where GuestId="+txtGuestId.Text+"", conn);
                cmd.ExecuteNonQuery();
            }
           
            Flag = "";
            FormClear();
            btnNew.Focus();

            
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Flag = "A";
            SetConnection();
            cmd = new OleDbCommand("Select max(GuestId) from RoomBooking", conn);
            if(System.DBNull.Value==cmd.ExecuteScalar())
            {
                txtGuestId.Text = Convert.ToString(1);

            }
            else
            {
                int i = Convert.ToInt32(cmd.ExecuteScalar());
                txtGuestId.Text = Convert.ToString(i + 1);
            }
            conn.Close();
            txtGuestId.Focus();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        { 
            FormClear();
            Flag = "M";
            txtGuestId.Focus();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            FormClear();
            Flag = "D";
            txtGuestId.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Flag = "";
            FormClear();
            btnNew.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbRoomNo_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                

                    dtpCheckIn.Focus();
            }

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (!Regex.Match(txtEmail.Text, "^[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+[.][A-Za-z]{2,}$").Success)
                MessageBox.Show("Invalid Email", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            cmbIdProof.Focus();
            return;
        }

        private void txtContactNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtContactNo_Leave(object sender, EventArgs e)
        {
            if (!Regex.Match(txtContactNo.Text, "^[0-9]{10}$").Success)
            
                MessageBox.Show("Invalid ContactNo", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            
            txtEmail.Focus();
            return;
        }

        private void cmbRoomNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetConnection();
            cmd = new OleDbCommand("Select RoomRate from RoomDetail where RoomNo=" + cmbRoomNo.Text + "", conn);
            cmd.ExecuteNonQuery();
            OleDbDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                txtRoomRate.Text = dr["RoomRate"].ToString();
            }

        }

        private void cmbIdProof_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void rdoFemale_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                txtAddress.Focus();
            }
        }

        private void rdoOther_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddress.Focus();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

           
            
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            if(DateTime.Today>dtpCheckIn.Value)
            {
                MessageBox.Show("Invalid Date |||", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtpCheckIn.Value = DateTime.Today;
            }
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            if (DateTime.Today > dtpCheckOut.Value)
            {
                MessageBox.Show("Invalid Date |||", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtpCheckOut.Value = DateTime.Today;
            }

        }

        private void txtNoOfDays_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkBreakFast_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                btnSave.Focus();

            }
        }

        private void chkLunch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();

            }

        }

        private void chkDinner_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();

            }
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                rdoMale.Focus();

            }

        }

        private void rdoMale_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddress.Focus();

            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkBreakFast_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                
                
                
                
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            String Gender = "";
            
            dr1 = dt.NewRow();
            dr1["GuestId"] = Convert.ToInt32(txtGuestId.Text);
            dr1["GName"] = txtName.Text;
            dr1["Gender"] = Gender;

            if (rdoMale.Checked == true)
            {
                dr1["Gender"] = "Male";
                
            }
            else if (rdoFemale.Checked == true)
            {
                
                dr1["Gender"] = "Female";
            }
            else if (rdoOther.Checked ==true)
            {
                dr1["Gender"] = "Other";
            }

            /*String Food = "";
            int Amount = 0;
            dr1["Food"] = Food;
            if (chkBreakFast.Checked == true)
            {
                Amount += 150;
                dr1["Food"] = Food+chkBreakFast.Text+" ,";
            }
            else if (chkLunch.Checked == true)
            {
                Amount += 250;
                dr1["Food"] =Food+chkLunch.Text+  ", ";
            }
            else if (chkDinner.Checked == true)
            {
                Amount += 300;
                dr1["Food"] =Food+chkDinner+  ",";
            }*/
            dr1["Address"] = txtAddress.Text;
            dr1["City"] = txtCity.Text;
            dr1["ContactNo"] = txtContactNo.Text;
            dr1["EmailId"] = txtEmail.Text;
            dr1["IdProof"] = cmbIdProof.Text;
            dr1["IdProofNo"] = txtIdNo.Text;
            dr1["NoOfAdults"] = Convert.ToInt32(txtNoOfAdult.Text);
            dr1["NoOfChildern"] = Convert.ToInt32(txtNoOfChildern.Text);
            dr1["RoomNo"] = cmbRoomNo.Text;
            dr1["RoomCategory"] = cmbRoomCategory.Text;
            dr1["RoomType"] = cmbRoomType.Text;
            dr1["CheckInDate"] = dtpCheckIn.Text;
            dr1["CheckOutDate"] = dtpCheckOut.Text;
            dr1["NoOfDays"] = Convert.ToInt32(txtNoOfDays.Text);
            dr1["RoomRate"] = Convert.ToInt32(txtRoomRate.Text);
            dt.Rows.Add(dr1);

            dataGridView1.DataSource = dt;


            txtGuestId.Focus();
        }

        private void txtGuestId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


        


            
        


