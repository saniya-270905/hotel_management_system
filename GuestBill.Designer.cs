
namespace WindowsFormsApplicationProject
{
    partial class GuestBill
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblguestbill = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.txtCGSTAmt = new System.Windows.Forms.TextBox();
            this.txtSGSTAmt = new System.Windows.Forms.TextBox();
            this.txtAmtInWords = new System.Windows.Forms.TextBox();
            this.txtBalanceAmt = new System.Windows.Forms.TextBox();
            this.txtAdvanceAmt = new System.Windows.Forms.TextBox();
            this.txtCGST = new System.Windows.Forms.TextBox();
            this.txtSGST = new System.Windows.Forms.TextBox();
            this.lblBalAmt = new System.Windows.Forms.Label();
            this.lblBillAmtWord = new System.Windows.Forms.Label();
            this.lblAdvancedPay = new System.Windows.Forms.Label();
            this.lblCGST = new System.Windows.Forms.Label();
            this.lblSGST = new System.Windows.Forms.Label();
            this.txtSubTotal = new System.Windows.Forms.TextBox();
            this.lblSubTotal = new System.Windows.Forms.Label();
            this.txtExtraPersonCharges = new System.Windows.Forms.TextBox();
            this.lblExtraPersonCharges = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblBillNo = new System.Windows.Forms.Label();
            this.lblBillDate = new System.Windows.Forms.Label();
            this.lblGuestId = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.lblRoomRate = new System.Windows.Forms.Label();
            this.lblNoOfDays = new System.Windows.Forms.Label();
            this.lblToTalRoomCharges = new System.Windows.Forms.Label();
            this.lblRoomServices = new System.Windows.Forms.Label();
            this.lblLaundaryCharges = new System.Windows.Forms.Label();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.txtGuestId = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.txtNoOfDays = new System.Windows.Forms.TextBox();
            this.txtTotRoomCharges = new System.Windows.Forms.TextBox();
            this.txtRoomServices = new System.Windows.Forms.TextBox();
            this.txtLaundaryCharges = new System.Windows.Forms.TextBox();
            this.txtRoomRate = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtpBillDate = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.txtBillNo = new System.Windows.Forms.TextBox();
            this.txtNoOfPerson = new System.Windows.Forms.TextBox();
            this.panel8 = new System.Windows.Forms.Panel();
            this.txtExtraPersonNo = new System.Windows.Forms.TextBox();
            this.txtFoodCharges = new System.Windows.Forms.TextBox();
            this.lblFoodCharges = new System.Windows.Forms.Label();
            this.lblNoOfPerson = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblguestbill);
            this.panel1.Location = new System.Drawing.Point(9, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1350, 58);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblguestbill
            // 
            this.lblguestbill.BackColor = System.Drawing.Color.LightSlateGray;
            this.lblguestbill.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblguestbill.Font = new System.Drawing.Font("Century", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblguestbill.ForeColor = System.Drawing.Color.White;
            this.lblguestbill.Location = new System.Drawing.Point(0, 0);
            this.lblguestbill.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblguestbill.Name = "lblguestbill";
            this.lblguestbill.Size = new System.Drawing.Size(1350, 58);
            this.lblguestbill.TabIndex = 0;
            this.lblguestbill.Text = "   Guest Bill";
            this.lblguestbill.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.lblTotalAmount);
            this.panel3.Controls.Add(this.txtTotalAmount);
            this.panel3.Controls.Add(this.txtCGSTAmt);
            this.panel3.Controls.Add(this.txtSGSTAmt);
            this.panel3.Controls.Add(this.txtAmtInWords);
            this.panel3.Controls.Add(this.txtBalanceAmt);
            this.panel3.Controls.Add(this.txtAdvanceAmt);
            this.panel3.Controls.Add(this.txtCGST);
            this.panel3.Controls.Add(this.txtSGST);
            this.panel3.Controls.Add(this.lblBalAmt);
            this.panel3.Controls.Add(this.lblBillAmtWord);
            this.panel3.Controls.Add(this.lblAdvancedPay);
            this.panel3.Controls.Add(this.lblCGST);
            this.panel3.Controls.Add(this.lblSGST);
            this.panel3.Location = new System.Drawing.Point(2, 283);
            this.panel3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1343, 95);
            this.panel3.TabIndex = 2;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.Location = new System.Drawing.Point(346, 14);
            this.lblTotalAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(139, 27);
            this.lblTotalAmount.TabIndex = 63;
            this.lblTotalAmount.Text = "Total Amount";
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalAmount.Location = new System.Drawing.Point(532, 11);
            this.txtTotalAmount.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.Size = new System.Drawing.Size(205, 32);
            this.txtTotalAmount.TabIndex = 62;
            this.txtTotalAmount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTotalAmount_KeyDown);
            // 
            // txtCGSTAmt
            // 
            this.txtCGSTAmt.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCGSTAmt.Location = new System.Drawing.Point(208, 51);
            this.txtCGSTAmt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCGSTAmt.Name = "txtCGSTAmt";
            this.txtCGSTAmt.Size = new System.Drawing.Size(84, 32);
            this.txtCGSTAmt.TabIndex = 61;
            this.txtCGSTAmt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCGSTAmt_KeyDown);
            // 
            // txtSGSTAmt
            // 
            this.txtSGSTAmt.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSGSTAmt.Location = new System.Drawing.Point(208, 11);
            this.txtSGSTAmt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSGSTAmt.Name = "txtSGSTAmt";
            this.txtSGSTAmt.Size = new System.Drawing.Size(84, 32);
            this.txtSGSTAmt.TabIndex = 60;
            this.txtSGSTAmt.TextChanged += new System.EventHandler(this.txtSGSTAmt_TextChanged);
            this.txtSGSTAmt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSGSTAmt_KeyDown);
            // 
            // txtAmtInWords
            // 
            this.txtAmtInWords.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmtInWords.Location = new System.Drawing.Point(1009, 50);
            this.txtAmtInWords.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAmtInWords.Name = "txtAmtInWords";
            this.txtAmtInWords.Size = new System.Drawing.Size(255, 32);
            this.txtAmtInWords.TabIndex = 59;
            this.txtAmtInWords.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAmtInWords_KeyDown);
            // 
            // txtBalanceAmt
            // 
            this.txtBalanceAmt.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBalanceAmt.Location = new System.Drawing.Point(1009, 11);
            this.txtBalanceAmt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtBalanceAmt.Name = "txtBalanceAmt";
            this.txtBalanceAmt.Size = new System.Drawing.Size(171, 32);
            this.txtBalanceAmt.TabIndex = 58;
            this.txtBalanceAmt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBalanceAmt_KeyDown);
            // 
            // txtAdvanceAmt
            // 
            this.txtAdvanceAmt.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdvanceAmt.Location = new System.Drawing.Point(532, 50);
            this.txtAdvanceAmt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAdvanceAmt.Name = "txtAdvanceAmt";
            this.txtAdvanceAmt.Size = new System.Drawing.Size(205, 32);
            this.txtAdvanceAmt.TabIndex = 57;
            this.txtAdvanceAmt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAdvanceAmt_KeyDown);
            // 
            // txtCGST
            // 
            this.txtCGST.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCGST.Location = new System.Drawing.Point(104, 50);
            this.txtCGST.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCGST.Name = "txtCGST";
            this.txtCGST.Size = new System.Drawing.Size(84, 32);
            this.txtCGST.TabIndex = 56;
            this.txtCGST.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCGST_KeyDown);
            // 
            // txtSGST
            // 
            this.txtSGST.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSGST.Location = new System.Drawing.Point(104, 11);
            this.txtSGST.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSGST.Name = "txtSGST";
            this.txtSGST.Size = new System.Drawing.Size(84, 32);
            this.txtSGST.TabIndex = 55;
            this.txtSGST.TextChanged += new System.EventHandler(this.txtSGST_TextChanged);
            this.txtSGST.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSGST_KeyDown);
            // 
            // lblBalAmt
            // 
            this.lblBalAmt.AutoSize = true;
            this.lblBalAmt.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBalAmt.Location = new System.Drawing.Point(778, 11);
            this.lblBalAmt.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBalAmt.Name = "lblBalAmt";
            this.lblBalAmt.Size = new System.Drawing.Size(155, 27);
            this.lblBalAmt.TabIndex = 14;
            this.lblBalAmt.Text = "Balance Amount";
            // 
            // lblBillAmtWord
            // 
            this.lblBillAmtWord.AutoSize = true;
            this.lblBillAmtWord.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillAmtWord.Location = new System.Drawing.Point(778, 54);
            this.lblBillAmtWord.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBillAmtWord.Name = "lblBillAmtWord";
            this.lblBillAmtWord.Size = new System.Drawing.Size(214, 27);
            this.lblBillAmtWord.TabIndex = 9;
            this.lblBillAmtWord.Text = "Bill Amount In Words";
            // 
            // lblAdvancedPay
            // 
            this.lblAdvancedPay.AutoSize = true;
            this.lblAdvancedPay.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdvancedPay.Location = new System.Drawing.Point(346, 51);
            this.lblAdvancedPay.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAdvancedPay.Name = "lblAdvancedPay";
            this.lblAdvancedPay.Size = new System.Drawing.Size(165, 27);
            this.lblAdvancedPay.TabIndex = 13;
            this.lblAdvancedPay.Text = "Advance Amount";
            // 
            // lblCGST
            // 
            this.lblCGST.AutoSize = true;
            this.lblCGST.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCGST.Location = new System.Drawing.Point(18, 51);
            this.lblCGST.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCGST.Name = "lblCGST";
            this.lblCGST.Size = new System.Drawing.Size(70, 27);
            this.lblCGST.TabIndex = 12;
            this.lblCGST.Text = "CGST";
            this.lblCGST.Click += new System.EventHandler(this.lblCGST_Click);
            // 
            // lblSGST
            // 
            this.lblSGST.AutoSize = true;
            this.lblSGST.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSGST.Location = new System.Drawing.Point(18, 19);
            this.lblSGST.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSGST.Name = "lblSGST";
            this.lblSGST.Size = new System.Drawing.Size(66, 27);
            this.lblSGST.TabIndex = 11;
            this.lblSGST.Text = "SGST";
            // 
            // txtSubTotal
            // 
            this.txtSubTotal.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubTotal.Location = new System.Drawing.Point(1097, 53);
            this.txtSubTotal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSubTotal.Name = "txtSubTotal";
            this.txtSubTotal.Size = new System.Drawing.Size(188, 32);
            this.txtSubTotal.TabIndex = 54;
            this.txtSubTotal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSubTotal_KeyDown);
            // 
            // lblSubTotal
            // 
            this.lblSubTotal.AutoSize = true;
            this.lblSubTotal.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTotal.Location = new System.Drawing.Point(907, 54);
            this.lblSubTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new System.Drawing.Size(100, 27);
            this.lblSubTotal.TabIndex = 10;
            this.lblSubTotal.Text = "Sub Total";
            // 
            // txtExtraPersonCharges
            // 
            this.txtExtraPersonCharges.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExtraPersonCharges.Location = new System.Drawing.Point(1097, 14);
            this.txtExtraPersonCharges.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtExtraPersonCharges.Name = "txtExtraPersonCharges";
            this.txtExtraPersonCharges.Size = new System.Drawing.Size(158, 32);
            this.txtExtraPersonCharges.TabIndex = 53;
            this.txtExtraPersonCharges.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtExtraPersonCharges_KeyDown);
            // 
            // lblExtraPersonCharges
            // 
            this.lblExtraPersonCharges.AutoSize = true;
            this.lblExtraPersonCharges.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtraPersonCharges.Location = new System.Drawing.Point(907, 16);
            this.lblExtraPersonCharges.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblExtraPersonCharges.Name = "lblExtraPersonCharges";
            this.lblExtraPersonCharges.Size = new System.Drawing.Size(202, 27);
            this.lblExtraPersonCharges.TabIndex = 16;
            this.lblExtraPersonCharges.Text = "Extra Person Charges";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.btnNew);
            this.panel4.Controls.Add(this.btnSave);
            this.panel4.Controls.Add(this.btnDelete);
            this.panel4.Controls.Add(this.btnCancel);
            this.panel4.Controls.Add(this.btnExit);
            this.panel4.Location = new System.Drawing.Point(2, 382);
            this.panel4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1343, 61);
            this.panel4.TabIndex = 3;
            // 
            // btnNew
            // 
            this.btnNew.Font = new System.Drawing.Font("Centaur", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.Location = new System.Drawing.Point(515, 11);
            this.btnNew.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(133, 36);
            this.btnNew.TabIndex = 5;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Centaur", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(682, 11);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(133, 36);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Centaur", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(848, 11);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(133, 36);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Centaur", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(1009, 11);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(133, 36);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Centaur", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(1166, 11);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(133, 36);
            this.btnExit.TabIndex = 0;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblBillNo
            // 
            this.lblBillNo.AutoSize = true;
            this.lblBillNo.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillNo.Location = new System.Drawing.Point(71, 19);
            this.lblBillNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBillNo.Name = "lblBillNo";
            this.lblBillNo.Size = new System.Drawing.Size(78, 27);
            this.lblBillNo.TabIndex = 0;
            this.lblBillNo.Text = "Bill No";
            // 
            // lblBillDate
            // 
            this.lblBillDate.AutoSize = true;
            this.lblBillDate.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillDate.Location = new System.Drawing.Point(875, 19);
            this.lblBillDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBillDate.Name = "lblBillDate";
            this.lblBillDate.Size = new System.Drawing.Size(90, 27);
            this.lblBillDate.TabIndex = 1;
            this.lblBillDate.Text = "Bill Date";
            // 
            // lblGuestId
            // 
            this.lblGuestId.AutoSize = true;
            this.lblGuestId.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestId.Location = new System.Drawing.Point(38, 65);
            this.lblGuestId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGuestId.Name = "lblGuestId";
            this.lblGuestId.Size = new System.Drawing.Size(89, 27);
            this.lblGuestId.TabIndex = 2;
            this.lblGuestId.Text = "Guest Id";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(416, 61);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(66, 27);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Name";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.Location = new System.Drawing.Point(812, 61);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(84, 27);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "Address";
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomNo.Location = new System.Drawing.Point(38, 109);
            this.lblRoomNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Size = new System.Drawing.Size(103, 27);
            this.lblRoomNo.TabIndex = 11;
            this.lblRoomNo.Text = "Room No";
            // 
            // lblRoomRate
            // 
            this.lblRoomRate.AutoSize = true;
            this.lblRoomRate.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomRate.Location = new System.Drawing.Point(416, 109);
            this.lblRoomRate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoomRate.Name = "lblRoomRate";
            this.lblRoomRate.Size = new System.Drawing.Size(114, 27);
            this.lblRoomRate.TabIndex = 14;
            this.lblRoomRate.Text = "Room Rate";
            // 
            // lblNoOfDays
            // 
            this.lblNoOfDays.AutoSize = true;
            this.lblNoOfDays.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfDays.Location = new System.Drawing.Point(812, 152);
            this.lblNoOfDays.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNoOfDays.Name = "lblNoOfDays";
            this.lblNoOfDays.Size = new System.Drawing.Size(123, 27);
            this.lblNoOfDays.TabIndex = 15;
            this.lblNoOfDays.Text = "No Of Days";
            this.lblNoOfDays.Click += new System.EventHandler(this.lblNoOfDays_Click);
            // 
            // lblToTalRoomCharges
            // 
            this.lblToTalRoomCharges.AutoSize = true;
            this.lblToTalRoomCharges.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToTalRoomCharges.Location = new System.Drawing.Point(16, 12);
            this.lblToTalRoomCharges.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblToTalRoomCharges.Name = "lblToTalRoomCharges";
            this.lblToTalRoomCharges.Size = new System.Drawing.Size(198, 27);
            this.lblToTalRoomCharges.TabIndex = 18;
            this.lblToTalRoomCharges.Text = "Total Room Charges";
            // 
            // lblRoomServices
            // 
            this.lblRoomServices.AutoSize = true;
            this.lblRoomServices.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomServices.Location = new System.Drawing.Point(471, 19);
            this.lblRoomServices.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoomServices.Name = "lblRoomServices";
            this.lblRoomServices.Size = new System.Drawing.Size(211, 27);
            this.lblRoomServices.TabIndex = 19;
            this.lblRoomServices.Text = "Room Service Charges";
            // 
            // lblLaundaryCharges
            // 
            this.lblLaundaryCharges.AutoSize = true;
            this.lblLaundaryCharges.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLaundaryCharges.Location = new System.Drawing.Point(478, 54);
            this.lblLaundaryCharges.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLaundaryCharges.Name = "lblLaundaryCharges";
            this.lblLaundaryCharges.Size = new System.Drawing.Size(172, 27);
            this.lblLaundaryCharges.TabIndex = 20;
            this.lblLaundaryCharges.Text = "Laundary Charges";
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckIn.Location = new System.Drawing.Point(38, 151);
            this.lblCheckIn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(92, 27);
            this.lblCheckIn.TabIndex = 21;
            this.lblCheckIn.Text = "Check In";
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckOut.Location = new System.Drawing.Point(416, 149);
            this.lblCheckOut.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(109, 27);
            this.lblCheckOut.TabIndex = 22;
            this.lblCheckOut.Text = "Check Out";
            // 
            // txtGuestId
            // 
            this.txtGuestId.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGuestId.Location = new System.Drawing.Point(147, 61);
            this.txtGuestId.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtGuestId.Name = "txtGuestId";
            this.txtGuestId.Size = new System.Drawing.Size(228, 32);
            this.txtGuestId.TabIndex = 0;
            this.txtGuestId.TextChanged += new System.EventHandler(this.txtGuestId_TextChanged);
            this.txtGuestId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGuestId_KeyDown);
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(532, 61);
            this.txtName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(228, 32);
            this.txtName.TabIndex = 43;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            this.txtName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_KeyDown);
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(965, 61);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(228, 32);
            this.txtAddress.TabIndex = 45;
            this.txtAddress.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddress_KeyDown);
            // 
            // txtRoomNo
            // 
            this.txtRoomNo.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoomNo.Location = new System.Drawing.Point(147, 105);
            this.txtRoomNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRoomNo.Name = "txtRoomNo";
            this.txtRoomNo.Size = new System.Drawing.Size(228, 32);
            this.txtRoomNo.TabIndex = 50;
            this.txtRoomNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRoomNo_KeyDown);
            // 
            // txtNoOfDays
            // 
            this.txtNoOfDays.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfDays.Location = new System.Drawing.Point(967, 148);
            this.txtNoOfDays.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNoOfDays.Name = "txtNoOfDays";
            this.txtNoOfDays.Size = new System.Drawing.Size(226, 32);
            this.txtNoOfDays.TabIndex = 51;
            this.txtNoOfDays.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNoOfDays_KeyDown);
            // 
            // txtTotRoomCharges
            // 
            this.txtTotRoomCharges.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotRoomCharges.Location = new System.Drawing.Point(225, 14);
            this.txtTotRoomCharges.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTotRoomCharges.Name = "txtTotRoomCharges";
            this.txtTotRoomCharges.Size = new System.Drawing.Size(204, 32);
            this.txtTotRoomCharges.TabIndex = 52;
            this.txtTotRoomCharges.TextChanged += new System.EventHandler(this.txtTotRoomCharges_TextChanged);
            this.txtTotRoomCharges.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTotRoomCharges_KeyDown);
            // 
            // txtRoomServices
            // 
            this.txtRoomServices.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoomServices.Location = new System.Drawing.Point(684, 14);
            this.txtRoomServices.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRoomServices.Name = "txtRoomServices";
            this.txtRoomServices.Size = new System.Drawing.Size(204, 32);
            this.txtRoomServices.TabIndex = 53;
            this.txtRoomServices.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRoomServices_KeyDown);
            // 
            // txtLaundaryCharges
            // 
            this.txtLaundaryCharges.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLaundaryCharges.Location = new System.Drawing.Point(684, 54);
            this.txtLaundaryCharges.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLaundaryCharges.Name = "txtLaundaryCharges";
            this.txtLaundaryCharges.Size = new System.Drawing.Size(204, 32);
            this.txtLaundaryCharges.TabIndex = 54;
            this.txtLaundaryCharges.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtLaundaryCharges_KeyDown);
            // 
            // txtRoomRate
            // 
            this.txtRoomRate.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoomRate.Location = new System.Drawing.Point(532, 105);
            this.txtRoomRate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRoomRate.Name = "txtRoomRate";
            this.txtRoomRate.Size = new System.Drawing.Size(228, 32);
            this.txtRoomRate.TabIndex = 57;
            this.txtRoomRate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRoomRate_KeyDown);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.dtpBillDate);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.dtpCheckOut);
            this.panel2.Controls.Add(this.dtpCheckIn);
            this.panel2.Controls.Add(this.txtBillNo);
            this.panel2.Controls.Add(this.txtNoOfPerson);
            this.panel2.Controls.Add(this.panel8);
            this.panel2.Controls.Add(this.lblNoOfPerson);
            this.panel2.Controls.Add(this.txtRoomRate);
            this.panel2.Controls.Add(this.txtNoOfDays);
            this.panel2.Controls.Add(this.txtRoomNo);
            this.panel2.Controls.Add(this.txtAddress);
            this.panel2.Controls.Add(this.txtName);
            this.panel2.Controls.Add(this.txtGuestId);
            this.panel2.Controls.Add(this.lblCheckIn);
            this.panel2.Controls.Add(this.lblCheckOut);
            this.panel2.Controls.Add(this.lblNoOfDays);
            this.panel2.Controls.Add(this.lblRoomRate);
            this.panel2.Controls.Add(this.lblRoomNo);
            this.panel2.Controls.Add(this.lblAddress);
            this.panel2.Controls.Add(this.lblName);
            this.panel2.Controls.Add(this.lblGuestId);
            this.panel2.Controls.Add(this.lblBillDate);
            this.panel2.Controls.Add(this.lblBillNo);
            this.panel2.Location = new System.Drawing.Point(10, 71);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1350, 449);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint_1);
            // 
            // dtpBillDate
            // 
            this.dtpBillDate.CalendarFont = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpBillDate.CustomFormat = "dd-MMM-yyyy";
            this.dtpBillDate.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBillDate.Location = new System.Drawing.Point(1009, 15);
            this.dtpBillDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpBillDate.Name = "dtpBillDate";
            this.dtpBillDate.Size = new System.Drawing.Size(226, 32);
            this.dtpBillDate.TabIndex = 66;
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.CalendarFont = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckOut.CustomFormat = "dd-MMM-yyyy";
            this.dtpCheckOut.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckOut.Location = new System.Drawing.Point(536, 148);
            this.dtpCheckOut.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(226, 32);
            this.dtpCheckOut.TabIndex = 65;
            this.dtpCheckOut.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpCheckOut_KeyDown);
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.CalendarFont = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckIn.CustomFormat = "dd-MMM-yyyy";
            this.dtpCheckIn.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckIn.Location = new System.Drawing.Point(145, 148);
            this.dtpCheckIn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(230, 32);
            this.dtpCheckIn.TabIndex = 64;
            this.dtpCheckIn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpCheckIn_KeyDown);
            // 
            // txtBillNo
            // 
            this.txtBillNo.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillNo.Location = new System.Drawing.Point(147, 11);
            this.txtBillNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtBillNo.Name = "txtBillNo";
            this.txtBillNo.Size = new System.Drawing.Size(151, 32);
            this.txtBillNo.TabIndex = 63;
            this.txtBillNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBillNo_KeyDown);
            // 
            // txtNoOfPerson
            // 
            this.txtNoOfPerson.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfPerson.Location = new System.Drawing.Point(965, 105);
            this.txtNoOfPerson.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNoOfPerson.Name = "txtNoOfPerson";
            this.txtNoOfPerson.Size = new System.Drawing.Size(226, 32);
            this.txtNoOfPerson.TabIndex = 60;
            this.txtNoOfPerson.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNOFPerson_KeyDown);
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.txtExtraPersonNo);
            this.panel8.Controls.Add(this.txtFoodCharges);
            this.panel8.Controls.Add(this.lblFoodCharges);
            this.panel8.Controls.Add(this.lblToTalRoomCharges);
            this.panel8.Controls.Add(this.lblRoomServices);
            this.panel8.Controls.Add(this.lblLaundaryCharges);
            this.panel8.Controls.Add(this.txtTotRoomCharges);
            this.panel8.Controls.Add(this.txtSubTotal);
            this.panel8.Controls.Add(this.txtExtraPersonCharges);
            this.panel8.Controls.Add(this.txtLaundaryCharges);
            this.panel8.Controls.Add(this.txtRoomServices);
            this.panel8.Controls.Add(this.lblExtraPersonCharges);
            this.panel8.Controls.Add(this.lblSubTotal);
            this.panel8.Location = new System.Drawing.Point(2, 184);
            this.panel8.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1342, 94);
            this.panel8.TabIndex = 59;
            // 
            // txtExtraPersonNo
            // 
            this.txtExtraPersonNo.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExtraPersonNo.Location = new System.Drawing.Point(1259, 14);
            this.txtExtraPersonNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtExtraPersonNo.Name = "txtExtraPersonNo";
            this.txtExtraPersonNo.Size = new System.Drawing.Size(26, 32);
            this.txtExtraPersonNo.TabIndex = 57;
            this.txtExtraPersonNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtExtraPersonNo_KeyDown);
            // 
            // txtFoodCharges
            // 
            this.txtFoodCharges.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFoodCharges.Location = new System.Drawing.Point(225, 53);
            this.txtFoodCharges.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtFoodCharges.Name = "txtFoodCharges";
            this.txtFoodCharges.Size = new System.Drawing.Size(204, 32);
            this.txtFoodCharges.TabIndex = 56;
            this.txtFoodCharges.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFoodCharges_KeyDown);
            // 
            // lblFoodCharges
            // 
            this.lblFoodCharges.AutoSize = true;
            this.lblFoodCharges.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFoodCharges.Location = new System.Drawing.Point(20, 50);
            this.lblFoodCharges.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFoodCharges.Name = "lblFoodCharges";
            this.lblFoodCharges.Size = new System.Drawing.Size(134, 27);
            this.lblFoodCharges.TabIndex = 55;
            this.lblFoodCharges.Text = "Food Charges";
            // 
            // lblNoOfPerson
            // 
            this.lblNoOfPerson.AutoSize = true;
            this.lblNoOfPerson.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfPerson.Location = new System.Drawing.Point(812, 109);
            this.lblNoOfPerson.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNoOfPerson.Name = "lblNoOfPerson";
            this.lblNoOfPerson.Size = new System.Drawing.Size(145, 27);
            this.lblNoOfPerson.TabIndex = 58;
            this.lblNoOfPerson.Text = "No Of Person ";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(14, 524);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1342, 192);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // GuestBill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1384, 726);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "GuestBill";
            this.Text = "GuestBill";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.GuestBill_Load);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblguestbill;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblCGST;
        private System.Windows.Forms.Label lblSGST;
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label lblBillAmtWord;
        private System.Windows.Forms.Label lblBalAmt;
        private System.Windows.Forms.Label lblAdvancedPay;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblExtraPersonCharges;
        private System.Windows.Forms.Label lblBillNo;
        private System.Windows.Forms.Label lblBillDate;
        private System.Windows.Forms.Label lblGuestId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.Label lblRoomRate;
        private System.Windows.Forms.Label lblNoOfDays;
        private System.Windows.Forms.Label lblToTalRoomCharges;
        private System.Windows.Forms.Label lblRoomServices;
        private System.Windows.Forms.Label lblLaundaryCharges;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.TextBox txtGuestId;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtRoomNo;
        private System.Windows.Forms.TextBox txtNoOfDays;
        private System.Windows.Forms.TextBox txtTotRoomCharges;
        private System.Windows.Forms.TextBox txtRoomServices;
        private System.Windows.Forms.TextBox txtLaundaryCharges;
        private System.Windows.Forms.TextBox txtRoomRate;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtNoOfPerson;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label lblNoOfPerson;
        private System.Windows.Forms.TextBox txtAmtInWords;
        private System.Windows.Forms.TextBox txtBalanceAmt;
        private System.Windows.Forms.TextBox txtAdvanceAmt;
        private System.Windows.Forms.TextBox txtCGST;
        private System.Windows.Forms.TextBox txtSGST;
        private System.Windows.Forms.TextBox txtSubTotal;
        private System.Windows.Forms.TextBox txtExtraPersonCharges;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.TextBox txtBillNo;
        private System.Windows.Forms.TextBox txtFoodCharges;
        private System.Windows.Forms.Label lblFoodCharges;
        private System.Windows.Forms.TextBox txtCGSTAmt;
        private System.Windows.Forms.TextBox txtSGSTAmt;
        private System.Windows.Forms.TextBox txtExtraPersonNo;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.DateTimePicker dtpBillDate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}