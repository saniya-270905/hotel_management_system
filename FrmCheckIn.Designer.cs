
namespace WindowsFormsApplicationProject
{
    partial class FrmCheckIn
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCheckIn));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtAdavancePayment = new System.Windows.Forms.TextBox();
            this.lblAdvancePay = new System.Windows.Forms.Label();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtGuestId = new System.Windows.Forms.TextBox();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblCheckOutDate = new System.Windows.Forms.Label();
            this.lblCheckInDate = new System.Windows.Forms.Label();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblGuestId = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblcheckIn = new System.Windows.Forms.Label();
            this.ErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ErrorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(160, 30);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1007, 590);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.btnExit);
            this.panel4.Controls.Add(this.btnCheckIn);
            this.panel4.Location = new System.Drawing.Point(9, 497);
            this.panel4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(986, 79);
            this.panel4.TabIndex = 1;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.BurlyWood;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Century", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(735, 16);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(178, 42);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.BackColor = System.Drawing.Color.BurlyWood;
            this.btnCheckIn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCheckIn.Font = new System.Drawing.Font("Century", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckIn.ForeColor = System.Drawing.Color.White;
            this.btnCheckIn.Location = new System.Drawing.Point(445, 16);
            this.btnCheckIn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(178, 42);
            this.btnCheckIn.TabIndex = 0;
            this.btnCheckIn.Text = "Check In";
            this.btnCheckIn.UseVisualStyleBackColor = false;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.txtAdavancePayment);
            this.panel3.Controls.Add(this.lblAdvancePay);
            this.panel3.Controls.Add(this.txtRoomNo);
            this.panel3.Controls.Add(this.txtName);
            this.panel3.Controls.Add(this.txtGuestId);
            this.panel3.Controls.Add(this.dtpCheckOut);
            this.panel3.Controls.Add(this.dtpCheckIn);
            this.panel3.Controls.Add(this.lblCheckOutDate);
            this.panel3.Controls.Add(this.lblCheckInDate);
            this.panel3.Controls.Add(this.lblRoomNo);
            this.panel3.Controls.Add(this.lblName);
            this.panel3.Controls.Add(this.lblGuestId);
            this.panel3.Location = new System.Drawing.Point(9, 95);
            this.panel3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(985, 397);
            this.panel3.TabIndex = 1;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // txtAdavancePayment
            // 
            this.txtAdavancePayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdavancePayment.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdavancePayment.Location = new System.Drawing.Point(682, 300);
            this.txtAdavancePayment.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAdavancePayment.Name = "txtAdavancePayment";
            this.txtAdavancePayment.Size = new System.Drawing.Size(262, 35);
            this.txtAdavancePayment.TabIndex = 45;
            this.txtAdavancePayment.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAdavancePayment_KeyDown);
            this.txtAdavancePayment.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAdavancePayment_KeyPress);
            // 
            // lblAdvancePay
            // 
            this.lblAdvancePay.AutoSize = true;
            this.lblAdvancePay.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdvancePay.Location = new System.Drawing.Point(507, 301);
            this.lblAdvancePay.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAdvancePay.Name = "lblAdvancePay";
            this.lblAdvancePay.Size = new System.Drawing.Size(169, 27);
            this.lblAdvancePay.TabIndex = 44;
            this.lblAdvancePay.Text = "Advance Payment";
            // 
            // txtRoomNo
            // 
            this.txtRoomNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRoomNo.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoomNo.Location = new System.Drawing.Point(192, 179);
            this.txtRoomNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRoomNo.Name = "txtRoomNo";
            this.txtRoomNo.Size = new System.Drawing.Size(267, 35);
            this.txtRoomNo.TabIndex = 43;
            this.txtRoomNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRoomNo_KeyDown);
            this.txtRoomNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRoomNo_KeyPress);
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(677, 67);
            this.txtName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(267, 35);
            this.txtName.TabIndex = 37;
            this.txtName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_KeyDown);
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // txtGuestId
            // 
            this.txtGuestId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGuestId.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGuestId.Location = new System.Drawing.Point(192, 68);
            this.txtGuestId.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtGuestId.Name = "txtGuestId";
            this.txtGuestId.Size = new System.Drawing.Size(267, 35);
            this.txtGuestId.TabIndex = 36;
            this.txtGuestId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGuestId_KeyDown);
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.CustomFormat = "dd-MMM-yyyy";
            this.dtpCheckOut.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckOut.Location = new System.Drawing.Point(192, 294);
            this.dtpCheckOut.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(267, 35);
            this.dtpCheckOut.TabIndex = 35;
            this.dtpCheckOut.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpCheckOut_KeyDown);
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.CustomFormat = "dd-MMM-yyyy";
            this.dtpCheckIn.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckIn.Location = new System.Drawing.Point(682, 180);
            this.dtpCheckIn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(262, 35);
            this.dtpCheckIn.TabIndex = 34;
            this.dtpCheckIn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpCheckIn_KeyDown);
            // 
            // lblCheckOutDate
            // 
            this.lblCheckOutDate.AutoSize = true;
            this.lblCheckOutDate.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckOutDate.Location = new System.Drawing.Point(32, 301);
            this.lblCheckOutDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCheckOutDate.Name = "lblCheckOutDate";
            this.lblCheckOutDate.Size = new System.Drawing.Size(157, 27);
            this.lblCheckOutDate.TabIndex = 10;
            this.lblCheckOutDate.Text = "Check Out Date";
            // 
            // lblCheckInDate
            // 
            this.lblCheckInDate.AutoSize = true;
            this.lblCheckInDate.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckInDate.Location = new System.Drawing.Point(507, 186);
            this.lblCheckInDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCheckInDate.Name = "lblCheckInDate";
            this.lblCheckInDate.Size = new System.Drawing.Size(140, 27);
            this.lblCheckInDate.TabIndex = 9;
            this.lblCheckInDate.Text = "Check In Date";
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomNo.Location = new System.Drawing.Point(48, 186);
            this.lblRoomNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Size = new System.Drawing.Size(103, 27);
            this.lblRoomNo.TabIndex = 5;
            this.lblRoomNo.Text = "Room No";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(507, 68);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(66, 27);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Name";
            // 
            // lblGuestId
            // 
            this.lblGuestId.AutoSize = true;
            this.lblGuestId.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestId.Location = new System.Drawing.Point(48, 68);
            this.lblGuestId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGuestId.Name = "lblGuestId";
            this.lblGuestId.Size = new System.Drawing.Size(89, 27);
            this.lblGuestId.TabIndex = 0;
            this.lblGuestId.Text = "Guest Id";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblcheckIn);
            this.panel2.Location = new System.Drawing.Point(9, 11);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(985, 80);
            this.panel2.TabIndex = 0;
            // 
            // lblcheckIn
            // 
            this.lblcheckIn.BackColor = System.Drawing.Color.LightSlateGray;
            this.lblcheckIn.Font = new System.Drawing.Font("Palatino Linotype", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcheckIn.ForeColor = System.Drawing.Color.White;
            this.lblcheckIn.Location = new System.Drawing.Point(2, 0);
            this.lblcheckIn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblcheckIn.Name = "lblcheckIn";
            this.lblcheckIn.Size = new System.Drawing.Size(980, 80);
            this.lblcheckIn.TabIndex = 0;
            this.lblcheckIn.Text = "   Check In Form";
            this.lblcheckIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ErrorProvider
            // 
            this.ErrorProvider.ContainerControl = this;
            // 
            // FrmCheckIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1381, 811);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmCheckIn";
            this.Text = "FrmCheckIn";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmCheckIn_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ErrorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblcheckIn;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtRoomNo;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtGuestId;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblCheckOutDate;
        private System.Windows.Forms.Label lblCheckInDate;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblGuestId;
        private System.Windows.Forms.TextBox txtAdavancePayment;
        private System.Windows.Forms.Label lblAdvancePay;
        private System.Windows.Forms.ErrorProvider ErrorProvider;
    }
}