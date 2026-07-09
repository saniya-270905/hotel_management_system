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
    public partial class GuestBill : Form
    {

        string Flag = "";

        private static string myConn = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/HotelData.accdb";
        static   OleDbConnection conn = new OleDbConnection(myConn);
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


        public GuestBill()
        {
            SetConnection();
            InitializeComponent();
            ctrlGotFocus();
            ctrlLostFocus();
            DataBind();
            FormClear();

            
        }
        public void DataBind()
        {
            SetConnection();
            OleDbCommand cmd = new OleDbCommand();
            DataTable dt = new DataTable();
            cmd = new OleDbCommand("Select BillNo,BillDate,GuestId,GName,Address,RoomNo,RoomRate,NoOfPerson,CheckInDate,CheckOutDate,NoOfDays,TotalRoomCharges,RoomServiceCharges,ExtraPersonCharges,ExtraPersonNo,FoodCharges,LaundaryCharges,SubTotal,SGST,SGSTAmount,CGST,CGSTAmount,TotalAmount,AdvanceAmount,BalanceAmount,BillAmountInWord from GuestBill", conn);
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
            foreach (Control c in panel3.Controls)
            {
                if (c is TextBox || c is ComboBox)
                {
                    c.Text = "";
                }
            }
           // dataGridView1.DataSource = null;
        }
        private void GuestBill_Load(object sender, EventArgs e)
        {
         
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel18_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblNoOfDays_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCGST_Click(object sender, EventArgs e)
        {

        }

        private void txtBillNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (Flag =="D")
                {
                    SetConnection();
                    cmd = new OleDbCommand("Select * from GuestBill where BillNo=" + txtBillNo.Text + "", conn);
                    OleDbDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        txtBillNo.Text = dr["BillNo"].ToString();
                        dtpBillDate.Text = dr["BillDate"].ToString();
                        txtGuestId.Text = dr["GuestId"].ToString();
                        txtName.Text = dr["GName"].ToString();
                        txtAddress.Text = dr["Address"].ToString();
                        txtRoomNo.Text = dr["RoomNo"].ToString();
                        txtRoomRate.Text = dr["RoomRate"].ToString();
                        txtNoOfPerson.Text = dr["NoOfPerson"].ToString();
                        dtpCheckIn.Text = dr["CheckInDate"].ToString();
                        dtpCheckOut.Text = dr["CheckOutDate"].ToString();
                        txtNoOfDays.Text = dr["NoOfDays"].ToString();
                        txtTotRoomCharges.Text = dr["TotalRoomCharges"].ToString();
                        txtRoomServices.Text = dr["RoomServiceCharges"].ToString();
                        txtExtraPersonCharges.Text = dr["ExtraPersonCharges"].ToString();
                        txtExtraPersonNo.Text = dr["ExtraPersonNo"].ToString();
                        txtFoodCharges.Text = dr["FoodCharges"].ToString();
                        txtLaundaryCharges.Text = dr["LaundaryCharges"].ToString();
                        txtSubTotal.Text = dr["SubTotal"].ToString();
                        txtSGST.Text = dr["SGST"].ToString();
                        txtSGSTAmt.Text = dr["SGSTAmount"].ToString();
                        txtCGST.Text = dr["CGST"].ToString();
                        txtCGSTAmt.Text = dr["CGSTAmount"].ToString();
                        txtTotalAmount.Text = dr["TotalAmount"].ToString();
                        txtAdvanceAmt.Text = dr["AdvanceAmount"].ToString();
                        txtBalanceAmt.Text = dr["BalanceAmount"].ToString();
                        txtAmtInWords.Text = dr["BillAmountInWord"].ToString();
                    }
                    if (Flag == "D")
                    {
                        string msg = "You Want To Delete??";
                        DialogResult result = MessageBox.Show(msg, "Confirm Deletion", MessageBoxButtons.YesNo);
                        if (result == DialogResult.Yes)
                        {
                            cmd = new OleDbCommand("Delete from GuestBill where BillNo=" + txtBillNo.Text + "", conn);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Record Delete...");
                            FormClear();
                            Flag = "";
                            btnNew.Focus();
                        }
                       /* else
                        {
                            FormClear();
                            Flag = "";
                            btnNew.Focus();
                        }*/
                    }
                }
                if (Flag == "A" )
                {
                    dtpBillDate.Focus();
                    /* dr.Close();
                     SetConnection();
                     cmd = new OleDbCommand("Select from GuestBill where BillNo=" + txtBillNo.Text + "", conn);
                     dr = cmd.ExecuteReader();
                     while (dr.Read())
                     {
                         dr1.dt
                         dr1["GuestId"]= dr["GuestId"];
                          = dr["GName"];
                          = dr["Address"];
                          = dr["RoomNo"];
                          = dr["RoomRate"];
                          = dr["NoOfPerson"];
                          = dr["CheckInDate"];
                          = dr["CheckOutDate"];
                          = dr["NoOfDays"];
                          = dr["TotalRoomCharges"];

                     }*/
                }
                
            }
        }

        private void txtBillDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtGuestId.Focus();
            }
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddress.Focus();

            }
        }

        private void txtAddress_KeyDown(object sender, KeyEventArgs e)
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
                txtRoomRate.Focus();
            }
        }

        private void txtRoomRate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtNoOfPerson.Focus();
            }
        }

        private void txtNOFPerson_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                
               
               // txtNoOfPerson.Text = (Convert.ToInt32(txtNoOfAdults.Text) + Convert.ToInt32(txtNoOfChildern.Text)).ToString();
                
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

                txtTotRoomCharges.Focus();
            }
        }

        private void txtTotRoomCharges_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               
               
                
                txtTotRoomCharges.Text = (Convert.ToInt32(txtRoomRate.Text) * Convert.ToInt32(txtNoOfDays.Text)).ToString();
                txtRoomServices.Focus();
            }
        }

        private void txtRoomServices_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtRoomServices.Text = (Convert.ToInt32(txtRoomServices.Text) * Convert.ToInt32(txtNoOfDays.Text)).ToString();
                txtExtraPersonCharges.Focus();
            }
        }

        private void txtExtraPersonCharges_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                /*string Food = "";
                
                SetConnection();
                cmd = new OleDbCommand("Select * from RoomBooking where GuestId=" + txtGuestId.Text + "", conn);
                OleDbDataReader dr = cmd.ExecuteReader();
                int a, b, c;
                while (dr.Read())
                {
                    a = Convert.ToInt32((dr["BreakFast"]).ToString());
                    b = Convert.ToInt32((dr["Lunch"]).ToString());
                    c = Convert.ToInt32((dr["Dinner"]).ToString());*/

                  /* if(Convert.ToInt32((dr["BreakFast"]).ToString()) && Convert.ToInt32((dr["Lunch"]).ToString()))
                    {
                        txtFoodCharges.Text = (a + b).ToString();

                      
                    }
                    if (a & c)
                    {
                        txtFoodCharges.Text = (a + c).ToString();
                    }
                    if ( b + c)
                    {
                        txtFoodCharges.Text = (b + c).ToString();
                    }
                    if(a+b+c)
                    {
                        txtFoodCharges.Text = (a + b+c).ToString();
                    }*/
                //}
                txtExtraPersonNo.Focus();
            }
        }

        private void txtFoodCharges_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtLaundaryCharges.Focus();
            }
        }

        private void txtLaundaryCharges_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtLaundaryCharges.Text = (Convert.ToInt32(txtLaundaryCharges.Text) * Convert.ToInt32(txtNoOfDays.Text)).ToString();
                txtSubTotal.Text = (Convert.ToInt32(txtTotRoomCharges.Text) + Convert.ToInt32(txtRoomServices.Text) + Convert.ToInt32(txtExtraPersonCharges.Text) + Convert.ToInt32(txtFoodCharges.Text) + Convert.ToInt32(txtLaundaryCharges.Text)).ToString();
               
                txtSubTotal.Focus();
            }
        }

        private void txtSubTotal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                
                txtSGST.Focus();
            }
        }

        private void txtSGST_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                
                    txtSGST.Text = "6";
                txtSGSTAmt.Text = (Convert.ToInt32(txtSubTotal.Text) * Convert.ToInt32(txtSGST.Text) / 100).ToString();
                txtSGSTAmt.Focus();
            }
        }

        private void txtSGSTAmt_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSGSTAmt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtCGST.Focus();
            }
        }

        private void txtCGST_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtCGST.Text = "6";
                txtCGSTAmt.Text = (Convert.ToInt32(txtSubTotal.Text) * Convert.ToInt32(txtCGST.Text) / 100).ToString();
                
                txtCGSTAmt.Focus();
            }
        }

        private void txtCGSTAmt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtTotalAmount.Text = (Convert.ToInt32(txtSubTotal.Text) + (Convert.ToInt32(txtSGSTAmt.Text) + Convert.ToInt32(txtCGSTAmt.Text))).ToString();
                txtTotalAmount.Focus();
            }
        }

        private void txtTotalAmount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SetConnection();
                cmd = new OleDbCommand("Select * from CheckIn where GuestId=" + txtGuestId.Text + "", conn);
                OleDbDataReader dr = cmd.ExecuteReader();
                int a;
                while (dr.Read())
                {
                    a=Convert.ToInt32((dr["AdvancePayment"]).ToString());
                    txtAdvanceAmt.Text = (a).ToString();
                }
                txtAdvanceAmt.Focus();
            }
        }

        private void txtAdvanceAmt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtBalanceAmt.Text = (Convert.ToInt32(txtTotalAmount.Text) - Convert.ToInt32(txtAdvanceAmt.Text)).ToString();
               
                txtBalanceAmt.Focus();
            }
        }
        public static string NumberToWords(int number)
        {
            if(number==0) return "Zero";
            if (number < 0) return "minus"+NumberToWords(Math.Abs(number));
            string Words = "";
            if((number/1000000)>0)
            {
                Words += NumberToWords(number / 1000000) + "million";
                number %= 1000000;

            }

            if ((number / 1000) > 0)
            {
                Words += NumberToWords(number / 1000) + "thousand";
                number %= 1000;

            }
            if ((number / 100) > 0)
            {
                Words += NumberToWords(number / 100) + "hundred";
                number %= 100;

            }
            if(number>0)
            {
                if (Words != "") Words += "and";
                var unitsMap = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
                var tensMap = new[] { "ten", "twenty", "thirty", "fourty", "fifty", "sixty", "seventy", "eighty", "ninety" };
                if(number<20)
                {
                    Words += unitsMap[number];

                }
                else
                {
                    Words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        Words += "-" + unitsMap[number % 10];

                }
            }
            return Words;





        }

        private void txtBalanceAmt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtBalanceAmt.Text = (Convert.ToInt32(txtTotalAmount.Text) - Convert.ToInt32(txtAdvanceAmt.Text)).ToString();
                txtAmtInWords.Text = NumberToWords(Convert.ToInt32(txtBalanceAmt.Text));
                txtAmtInWords.Focus();
            }
        }

        private void txtAmtInWords_KeyDown(object sender, KeyEventArgs e)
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

        private void txtExtraPersonNo_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                txtFoodCharges.Focus();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SetConnection();
            if (Flag == "A")
            {
                
                cmd = new OleDbCommand("Insert Into GuestBill (BillNo,BillDate,GuestId,GName,Address,RoomNo,RoomRate,NoOfPerson,CheckInDate,CheckOutDate,NoOfDays,TotalRoomCharges,RoomServiceCharges,ExtraPersonCharges,ExtraPersonNo,FoodCharges,LaundaryCharges,SubTotal,SGST,SGSTAmount,CGST,CGSTAmount,TotalAmount,AdvanceAmount,BalanceAmount,BillAmountInWord)values(" + txtBillNo.Text + ",#" + dtpBillDate.Text + "#," + txtGuestId.Text + ",'" + txtName.Text + "','" + txtAddress.Text + "'," + txtRoomNo.Text + ", " + txtRoomRate.Text + ", " + txtNoOfPerson.Text + ",#" + dtpCheckIn.Text + "#,#" + dtpCheckOut.Text + "#," + txtNoOfDays.Text + "," + txtTotRoomCharges.Text + "," + txtRoomServices.Text + "," + txtExtraPersonCharges.Text + "," + txtExtraPersonNo.Text + "," + txtFoodCharges.Text + "," + txtLaundaryCharges.Text + "," + txtSubTotal.Text + "," + txtSGST.Text + "," + txtSGSTAmt.Text + "," + txtCGST.Text + "," + txtCGSTAmt.Text + "," + txtTotalAmount.Text + "," + txtAdvanceAmt.Text + "," + txtBalanceAmt.Text + ",'" + txtAmtInWords.Text + "')", conn);
                cmd.ExecuteNonQuery();
            }
            /*else if(Flag=="M")
            {
               // SetConnection();
                cmd = new OleDbCommand("Update GuestBill set  GuestId=" + txtGuestId.Text + ",GName='" + txtName.Text + "',Address='" + txtAddress.Text + "',RoomNo=" + txtRoomNo + ",RoomRate=" + txtRoomRate.Text + ",NoOfPerson=" + txtNoOfPerson.Text + ",CheckInDate=#" + dtpCheckIn.Text + "#,CheckOutDate=#" + dtpCheckOut.Text + "#,NoOfDays=" + txtNoOfDays.Text + ",TotalRoomCharges=" + txtTotRoomCharges.Text + ",RoomServiceCharges=" + txtRoomServices.Text + ",ExtraPersonCharges=" + txtExtraPersonCharges.Text + ",ExtraPersonNo=" + txtExtraPersonNo.Text + ",FoodCharges=" + txtFoodCharges.Text + ",LaundaryCharges=" + txtLaundaryCharges.Text + ",SubTotal=" + txtSubTotal.Text + ",SGST=" + txtSGST.Text + ",SGSTAmount=" + txtSGSTAmt.Text + ",CGST=" + txtCGST.Text + ",CGSTAmount=" + txtCGSTAmt.Text + ",TotalAmount=" + txtTotalAmount.Text + ",AdvanceAmount=" + txtAdvanceAmt.Text + ",BalanceAmount=" + txtBalanceAmt.Text + ",BillAmountInWord='" + txtAmtInWords.Text + "' where BillNo="+txtBillNo.Text+" ", conn);
                cmd.ExecuteNonQuery(); 

            }*/
            
           //dataGridView1.DataSource = dt;
            Flag = "";
            FormClear();
            btnNew.Focus();
            


        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Flag = "A";
            SetConnection();
            cmd = new OleDbCommand("Select max(BillNo) from GuestBill", conn);
            if (System.DBNull.Value == cmd.ExecuteScalar())
            {
                txtBillNo.Text = Convert.ToString(1);
            }
            else
            {
                int i = Convert.ToInt32(cmd.ExecuteScalar());
                txtBillNo.Text = Convert.ToString(i + 1);
            }
            conn.Close();
            dtpBillDate.Focus();



        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtGuestId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                SetConnection();
                cmd = new OleDbCommand("Select * from RoomBooking where GuestId=" + txtGuestId.Text + "", conn);
                OleDbDataReader dr = cmd.ExecuteReader();
                int a, c;
                while (dr.Read())
                {
                    txtGuestId.Text = dr["GuestId"].ToString();
                    txtName.Text = dr["GName"].ToString();
                    txtAddress.Text = dr["Address"].ToString();
                    txtRoomNo.Text = dr["RoomNo"].ToString();
                    txtRoomRate.Text = dr["RoomRate"].ToString();
                    dtpCheckIn.Text = dr["CheckInDate"].ToString();
                    dtpCheckOut.Text = dr["CheckOutDate"].ToString();
                    txtNoOfDays.Text = dr["NoOfDays"].ToString();
                    a = Convert.ToInt32((dr["NoOfAdults"]).ToString());
                    c = Convert.ToInt32((dr["NoOfChildern"]).ToString());
                    txtNoOfPerson.Text = (a+ c).ToString();




                }
             
                
                    
                




                txtName.Focus();

            }

        }
            
                       // cmd = new OleDbCommand("Select * from RoomBooking where  NoOfAdults=" + txtNoOfAdults.Text + ",NoOfChildern=" + txtNoOfChildern.Text + " ", conn);
                
            

        

        private void txtSGST_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotRoomCharges_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGuestId_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            FormClear();
            Flag = "D";
            txtBillNo.Focus();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            /*FormClear();
            Flag = "M";
            txtBillNo.Focus();*/
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Flag = "";
            FormClear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        /*private void button1_Click(object sender, EventArgs e)
        {
            int b = 0;
            b--;

            txtExtraPersonNo.Text = b.ToString();

        }*/

        /*private void btnIncrement_Click(object sender, EventArgs e)
        {
            
            a++;
            
            txtExtraPersonNo.Text = a.ToString();
            int Counter = int.Parse(txtExtraPersonNo.Text);
            Counter++;
            txtExtraPersonNo.Text = Counter.ToString();
        } */
    }
}
