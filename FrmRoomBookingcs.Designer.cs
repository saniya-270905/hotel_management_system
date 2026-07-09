
namespace WindowsFormsApplicationProject
{
    partial class FrmRoomBookingcs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRoomBookingcs));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRoomBooking = new System.Windows.Forms.Label();
            this.panel9 = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.ErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblGuestId = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblCity = new System.Windows.Forms.Label();
            this.lblIdProof = new System.Windows.Forms.Label();
            this.lblIdNo = new System.Windows.Forms.Label();
            this.txtGuestId = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.rdoFemale = new System.Windows.Forms.RadioButton();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.cmbIdProof = new System.Windows.Forms.ComboBox();
            this.txtIdNo = new System.Windows.Forms.TextBox();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.lblRoomCategory = new System.Windows.Forms.Label();
            this.lblNoOfAdults = new System.Windows.Forms.Label();
            this.lblNoOfChild = new System.Windows.Forms.Label();
            this.lblRmType = new System.Windows.Forms.Label();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.lblNoOfDays = new System.Windows.Forms.Label();
            this.lblRoomrate = new System.Windows.Forms.Label();
            this.cmbRoomCategory = new System.Windows.Forms.ComboBox();
            this.cmbRoomType = new System.Windows.Forms.ComboBox();
            this.txtNoOfChildern = new System.Windows.Forms.TextBox();
            this.txtNoOfAdult = new System.Windows.Forms.TextBox();
            this.txtRoomRate = new System.Windows.Forms.TextBox();
            this.txtNoOfDays = new System.Windows.Forms.TextBox();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.rdoOther = new System.Windows.Forms.RadioButton();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblContactNo = new System.Windows.Forms.Label();
            this.txtContactNo = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cmbRoomNo = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ErrorProvider)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblRoomBooking);
            this.panel1.Location = new System.Drawing.Point(61, 14);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1239, 62);
            this.panel1.TabIndex = 0;
            // 
            // lblRoomBooking
            // 
            this.lblRoomBooking.BackColor = System.Drawing.Color.LightSlateGray;
            this.lblRoomBooking.Font = new System.Drawing.Font("Palatino Linotype", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomBooking.ForeColor = System.Drawing.Color.White;
            this.lblRoomBooking.Location = new System.Drawing.Point(-2, 0);
            this.lblRoomBooking.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoomBooking.Name = "lblRoomBooking";
            this.lblRoomBooking.Size = new System.Drawing.Size(1238, 61);
            this.lblRoomBooking.TabIndex = 0;
            this.lblRoomBooking.Text = "Room Booking";
            this.lblRoomBooking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.White;
            this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel9.Controls.Add(this.btnAdd);
            this.panel9.Controls.Add(this.btnCancel);
            this.panel9.Controls.Add(this.btnExit);
            this.panel9.Controls.Add(this.btnDelete);
            this.panel9.Controls.Add(this.btnUpdate);
            this.panel9.Controls.Add(this.btnSave);
            this.panel9.Controls.Add(this.btnNew);
            this.panel9.Location = new System.Drawing.Point(6, 372);
            this.panel9.Margin = new System.Windows.Forms.Padding(2);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(1215, 55);
            this.panel9.TabIndex = 21;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Tan;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAdd.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(1070, 13);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(81, 36);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Tan;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(758, 14);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(81, 36);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Tan;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(943, 14);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(81, 36);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Tan;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(572, 14);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(81, 36);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Tan;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnUpdate.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(362, 14);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(81, 36);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Tan;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(184, 14);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(81, 36);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.Tan;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnNew.Font = new System.Drawing.Font("Centaur", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(21, 14);
            this.btnNew.Margin = new System.Windows.Forms.Padding(2);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(81, 36);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // ErrorProvider
            // 
            this.ErrorProvider.ContainerControl = this;
            // 
            // lblGuestId
            // 
            this.lblGuestId.AutoSize = true;
            this.lblGuestId.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestId.Location = new System.Drawing.Point(12, 25);
            this.lblGuestId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGuestId.Name = "lblGuestId";
            this.lblGuestId.Size = new System.Drawing.Size(79, 21);
            this.lblGuestId.TabIndex = 0;
            this.lblGuestId.Text = "Guest Id";
            this.lblGuestId.Click += new System.EventHandler(this.lblGuestId_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(422, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(857, 32);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "Gender";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.Location = new System.Drawing.Point(12, 76);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(72, 21);
            this.lblAddress.TabIndex = 3;
            this.lblAddress.Text = "Address";
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCity.Location = new System.Drawing.Point(422, 76);
            this.lblCity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(45, 21);
            this.lblCity.TabIndex = 4;
            this.lblCity.Text = "City";
            // 
            // lblIdProof
            // 
            this.lblIdProof.AutoSize = true;
            this.lblIdProof.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdProof.Location = new System.Drawing.Point(422, 125);
            this.lblIdProof.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblIdProof.Name = "lblIdProof";
            this.lblIdProof.Size = new System.Drawing.Size(78, 21);
            this.lblIdProof.TabIndex = 5;
            this.lblIdProof.Text = "Id Proof";
            // 
            // lblIdNo
            // 
            this.lblIdNo.AutoSize = true;
            this.lblIdNo.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdNo.Location = new System.Drawing.Point(857, 127);
            this.lblIdNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblIdNo.Name = "lblIdNo";
            this.lblIdNo.Size = new System.Drawing.Size(110, 21);
            this.lblIdNo.TabIndex = 6;
            this.lblIdNo.Text = "Id Proof No";
            this.lblIdNo.Click += new System.EventHandler(this.lblIdNo_Click);
            // 
            // txtGuestId
            // 
            this.txtGuestId.BackColor = System.Drawing.Color.White;
            this.txtGuestId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGuestId.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGuestId.Location = new System.Drawing.Point(152, 24);
            this.txtGuestId.Margin = new System.Windows.Forms.Padding(2);
            this.txtGuestId.Name = "txtGuestId";
            this.txtGuestId.Size = new System.Drawing.Size(228, 28);
            this.txtGuestId.TabIndex = 0;
            this.txtGuestId.TextChanged += new System.EventHandler(this.txtGuestId_TextChanged);
            this.txtGuestId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGuestId_KeyDown);
            this.txtGuestId.Validating += new System.ComponentModel.CancelEventHandler(this.txtGuestId_Validating);
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(566, 29);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(232, 28);
            this.txtName.TabIndex = 10;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            this.txtName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_KeyDown);
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            this.txtName.Validating += new System.ComponentModel.CancelEventHandler(this.txtName_Validating);
            // 
            // rdoMale
            // 
            this.rdoMale.AutoSize = true;
            this.rdoMale.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoMale.Location = new System.Drawing.Point(989, 29);
            this.rdoMale.Margin = new System.Windows.Forms.Padding(2);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(68, 25);
            this.rdoMale.TabIndex = 11;
            this.rdoMale.TabStop = true;
            this.rdoMale.Text = "Male";
            this.rdoMale.UseVisualStyleBackColor = true;
            this.rdoMale.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rdoMale_KeyDown);
            this.rdoMale.Validating += new System.ComponentModel.CancelEventHandler(this.rdoMale_Validating);
            // 
            // rdoFemale
            // 
            this.rdoFemale.AutoSize = true;
            this.rdoFemale.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoFemale.Location = new System.Drawing.Point(1055, 28);
            this.rdoFemale.Margin = new System.Windows.Forms.Padding(2);
            this.rdoFemale.Name = "rdoFemale";
            this.rdoFemale.Size = new System.Drawing.Size(83, 25);
            this.rdoFemale.TabIndex = 12;
            this.rdoFemale.TabStop = true;
            this.rdoFemale.Text = "Female";
            this.rdoFemale.UseVisualStyleBackColor = true;
            this.rdoFemale.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rdoFemale_KeyDown);
            // 
            // txtAddress
            // 
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(152, 70);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(228, 28);
            this.txtAddress.TabIndex = 14;
            this.txtAddress.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddress_KeyDown);
            this.txtAddress.Validating += new System.ComponentModel.CancelEventHandler(this.txtAddress_Validating);
            // 
            // cmbIdProof
            // 
            this.cmbIdProof.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbIdProof.FormattingEnabled = true;
            this.cmbIdProof.Items.AddRange(new object[] {
            "AadharCard",
            "Pan Card",
            "Driving Licience"});
            this.cmbIdProof.Location = new System.Drawing.Point(569, 127);
            this.cmbIdProof.Margin = new System.Windows.Forms.Padding(2);
            this.cmbIdProof.Name = "cmbIdProof";
            this.cmbIdProof.Size = new System.Drawing.Size(230, 28);
            this.cmbIdProof.TabIndex = 17;
            this.cmbIdProof.SelectedIndexChanged += new System.EventHandler(this.cmbIdProof_SelectedIndexChanged);
            this.cmbIdProof.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbIdProof_KeyDown);
            this.cmbIdProof.Validating += new System.ComponentModel.CancelEventHandler(this.cmbIdProof_Validating);
            // 
            // txtIdNo
            // 
            this.txtIdNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIdNo.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIdNo.Location = new System.Drawing.Point(989, 121);
            this.txtIdNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtIdNo.Name = "txtIdNo";
            this.txtIdNo.Size = new System.Drawing.Size(228, 28);
            this.txtIdNo.TabIndex = 20;
            this.txtIdNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtIdNo_KeyDown);
            this.txtIdNo.Validating += new System.ComponentModel.CancelEventHandler(this.txtIdNo_Validating);
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomNo.Location = new System.Drawing.Point(857, 174);
            this.lblRoomNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Size = new System.Drawing.Size(90, 21);
            this.lblRoomNo.TabIndex = 22;
            this.lblRoomNo.Text = "Room No";
            this.lblRoomNo.Click += new System.EventHandler(this.lblRoomNo_Click);
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckIn.Location = new System.Drawing.Point(12, 280);
            this.lblCheckIn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(126, 21);
            this.lblCheckIn.TabIndex = 25;
            this.lblCheckIn.Text = "Check In Date";
            // 
            // lblRoomCategory
            // 
            this.lblRoomCategory.AutoSize = true;
            this.lblRoomCategory.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomCategory.Location = new System.Drawing.Point(12, 230);
            this.lblRoomCategory.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoomCategory.Name = "lblRoomCategory";
            this.lblRoomCategory.Size = new System.Drawing.Size(135, 21);
            this.lblRoomCategory.TabIndex = 26;
            this.lblRoomCategory.Text = "Room Category";
            // 
            // lblNoOfAdults
            // 
            this.lblNoOfAdults.AutoSize = true;
            this.lblNoOfAdults.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfAdults.Location = new System.Drawing.Point(12, 184);
            this.lblNoOfAdults.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNoOfAdults.Name = "lblNoOfAdults";
            this.lblNoOfAdults.Size = new System.Drawing.Size(123, 21);
            this.lblNoOfAdults.TabIndex = 27;
            this.lblNoOfAdults.Text = "No Of Adults";
            // 
            // lblNoOfChild
            // 
            this.lblNoOfChild.AutoSize = true;
            this.lblNoOfChild.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfChild.Location = new System.Drawing.Point(422, 178);
            this.lblNoOfChild.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNoOfChild.Name = "lblNoOfChild";
            this.lblNoOfChild.Size = new System.Drawing.Size(140, 21);
            this.lblNoOfChild.TabIndex = 28;
            this.lblNoOfChild.Text = "No Of Childern";
            // 
            // lblRmType
            // 
            this.lblRmType.AutoSize = true;
            this.lblRmType.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRmType.Location = new System.Drawing.Point(422, 230);
            this.lblRmType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRmType.Name = "lblRmType";
            this.lblRmType.Size = new System.Drawing.Size(105, 21);
            this.lblRmType.TabIndex = 29;
            this.lblRmType.Text = "Room Type";
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckOut.Location = new System.Drawing.Point(422, 280);
            this.lblCheckOut.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(141, 21);
            this.lblCheckOut.TabIndex = 30;
            this.lblCheckOut.Text = "Check Out Date";
            // 
            // lblNoOfDays
            // 
            this.lblNoOfDays.AutoSize = true;
            this.lblNoOfDays.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfDays.Location = new System.Drawing.Point(859, 280);
            this.lblNoOfDays.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNoOfDays.Name = "lblNoOfDays";
            this.lblNoOfDays.Size = new System.Drawing.Size(109, 21);
            this.lblNoOfDays.TabIndex = 31;
            this.lblNoOfDays.Text = "No Of Days";
            // 
            // lblRoomrate
            // 
            this.lblRoomrate.AutoSize = true;
            this.lblRoomrate.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomrate.Location = new System.Drawing.Point(857, 225);
            this.lblRoomrate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoomrate.Name = "lblRoomrate";
            this.lblRoomrate.Size = new System.Drawing.Size(101, 21);
            this.lblRoomrate.TabIndex = 32;
            this.lblRoomrate.Text = "Room Rate";
            // 
            // cmbRoomCategory
            // 
            this.cmbRoomCategory.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRoomCategory.FormattingEnabled = true;
            this.cmbRoomCategory.Items.AddRange(new object[] {
            "Single Bed",
            "Double Bed"});
            this.cmbRoomCategory.Location = new System.Drawing.Point(152, 230);
            this.cmbRoomCategory.Margin = new System.Windows.Forms.Padding(2);
            this.cmbRoomCategory.Name = "cmbRoomCategory";
            this.cmbRoomCategory.Size = new System.Drawing.Size(228, 28);
            this.cmbRoomCategory.TabIndex = 33;
            this.cmbRoomCategory.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbRoomCategory_KeyDown);
            this.cmbRoomCategory.Validating += new System.ComponentModel.CancelEventHandler(this.cmbRoomCategory_Validating);
            // 
            // cmbRoomType
            // 
            this.cmbRoomType.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRoomType.FormattingEnabled = true;
            this.cmbRoomType.Items.AddRange(new object[] {
            "Ac",
            "Non-Ac"});
            this.cmbRoomType.Location = new System.Drawing.Point(572, 225);
            this.cmbRoomType.Margin = new System.Windows.Forms.Padding(2);
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Size = new System.Drawing.Size(228, 28);
            this.cmbRoomType.TabIndex = 36;
            this.cmbRoomType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbRoomType_KeyDown);
            this.cmbRoomType.Validating += new System.ComponentModel.CancelEventHandler(this.cmbRoomType_Validating);
            // 
            // txtNoOfChildern
            // 
            this.txtNoOfChildern.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoOfChildern.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfChildern.Location = new System.Drawing.Point(572, 172);
            this.txtNoOfChildern.Margin = new System.Windows.Forms.Padding(2);
            this.txtNoOfChildern.Name = "txtNoOfChildern";
            this.txtNoOfChildern.Size = new System.Drawing.Size(228, 28);
            this.txtNoOfChildern.TabIndex = 41;
            this.txtNoOfChildern.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNoOfChildern_KeyDown);
            this.txtNoOfChildern.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNoOfChildern_KeyPress);
            // 
            // txtNoOfAdult
            // 
            this.txtNoOfAdult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoOfAdult.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfAdult.Location = new System.Drawing.Point(152, 178);
            this.txtNoOfAdult.Margin = new System.Windows.Forms.Padding(2);
            this.txtNoOfAdult.Name = "txtNoOfAdult";
            this.txtNoOfAdult.Size = new System.Drawing.Size(228, 28);
            this.txtNoOfAdult.TabIndex = 42;
            this.txtNoOfAdult.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNoOfAdult_KeyDown);
            this.txtNoOfAdult.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNoOfAdult_KeyPress);
            this.txtNoOfAdult.Validating += new System.ComponentModel.CancelEventHandler(this.txtNoOfAdult_Validating);
            // 
            // txtRoomRate
            // 
            this.txtRoomRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRoomRate.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoomRate.Location = new System.Drawing.Point(988, 219);
            this.txtRoomRate.Margin = new System.Windows.Forms.Padding(2);
            this.txtRoomRate.Name = "txtRoomRate";
            this.txtRoomRate.Size = new System.Drawing.Size(228, 28);
            this.txtRoomRate.TabIndex = 43;
            this.txtRoomRate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRoomRate_KeyDown);
            this.txtRoomRate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRoomRate_KeyPress);
            this.txtRoomRate.Validating += new System.ComponentModel.CancelEventHandler(this.txtRoomRate_Validating);
            // 
            // txtNoOfDays
            // 
            this.txtNoOfDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoOfDays.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfDays.Location = new System.Drawing.Point(989, 275);
            this.txtNoOfDays.Margin = new System.Windows.Forms.Padding(2);
            this.txtNoOfDays.Name = "txtNoOfDays";
            this.txtNoOfDays.Size = new System.Drawing.Size(228, 28);
            this.txtNoOfDays.TabIndex = 44;
            this.txtNoOfDays.TextChanged += new System.EventHandler(this.txtNoOfDays_TextChanged);
            this.txtNoOfDays.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNoOfDays_KeyDown);
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.CustomFormat = "dd-MMM-yyyy";
            this.dtpCheckIn.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckIn.Location = new System.Drawing.Point(152, 275);
            this.dtpCheckIn.Margin = new System.Windows.Forms.Padding(2);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(228, 28);
            this.dtpCheckIn.TabIndex = 45;
            this.dtpCheckIn.ValueChanged += new System.EventHandler(this.dtpCheckIn_ValueChanged);
            this.dtpCheckIn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpCheckIn_KeyDown);
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.CustomFormat = "dd-MMM-yyyy";
            this.dtpCheckOut.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckOut.Location = new System.Drawing.Point(574, 275);
            this.dtpCheckOut.Margin = new System.Windows.Forms.Padding(2);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(226, 28);
            this.dtpCheckOut.TabIndex = 46;
            this.dtpCheckOut.ValueChanged += new System.EventHandler(this.dtpCheckOut_ValueChanged);
            this.dtpCheckOut.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpCheckOut_KeyDown);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(12, 125);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(79, 21);
            this.lblEmail.TabIndex = 47;
            this.lblEmail.Text = "Email Id";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(152, 125);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(228, 28);
            this.txtEmail.TabIndex = 48;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            this.txtEmail.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmail_KeyDown);
            this.txtEmail.Leave += new System.EventHandler(this.txtEmail_Leave);
            this.txtEmail.Validating += new System.ComponentModel.CancelEventHandler(this.txtEmail_Validating);
            // 
            // rdoOther
            // 
            this.rdoOther.AutoSize = true;
            this.rdoOther.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoOther.Location = new System.Drawing.Point(1136, 29);
            this.rdoOther.Margin = new System.Windows.Forms.Padding(2);
            this.rdoOther.Name = "rdoOther";
            this.rdoOther.Size = new System.Drawing.Size(75, 25);
            this.rdoOther.TabIndex = 50;
            this.rdoOther.TabStop = true;
            this.rdoOther.Text = "Other";
            this.rdoOther.UseVisualStyleBackColor = true;
            this.rdoOther.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rdoOther_KeyDown);
            // 
            // txtCity
            // 
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCity.Location = new System.Drawing.Point(569, 76);
            this.txtCity.Margin = new System.Windows.Forms.Padding(2);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(228, 28);
            this.txtCity.TabIndex = 51;
            this.txtCity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCity_KeyDown);
            this.txtCity.Validating += new System.ComponentModel.CancelEventHandler(this.txtCity_Validating);
            // 
            // lblContactNo
            // 
            this.lblContactNo.AutoSize = true;
            this.lblContactNo.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContactNo.Location = new System.Drawing.Point(857, 76);
            this.lblContactNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblContactNo.Name = "lblContactNo";
            this.lblContactNo.Size = new System.Drawing.Size(105, 21);
            this.lblContactNo.TabIndex = 52;
            this.lblContactNo.Text = "Contact No";
            // 
            // txtContactNo
            // 
            this.txtContactNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContactNo.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactNo.Location = new System.Drawing.Point(989, 74);
            this.txtContactNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtContactNo.MaxLength = 10;
            this.txtContactNo.Name = "txtContactNo";
            this.txtContactNo.Size = new System.Drawing.Size(228, 28);
            this.txtContactNo.TabIndex = 53;
            this.txtContactNo.TextChanged += new System.EventHandler(this.txtContactNo_TextChanged);
            this.txtContactNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtContactNo_KeyDown);
            this.txtContactNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContactNo_KeyPress);
            this.txtContactNo.Leave += new System.EventHandler(this.txtContactNo_Leave);
            this.txtContactNo.Validating += new System.ComponentModel.CancelEventHandler(this.txtContactNo_Validating);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.cmbRoomNo);
            this.panel2.Controls.Add(this.txtContactNo);
            this.panel2.Controls.Add(this.panel9);
            this.panel2.Controls.Add(this.lblContactNo);
            this.panel2.Controls.Add(this.txtCity);
            this.panel2.Controls.Add(this.rdoOther);
            this.panel2.Controls.Add(this.txtEmail);
            this.panel2.Controls.Add(this.lblEmail);
            this.panel2.Controls.Add(this.dtpCheckOut);
            this.panel2.Controls.Add(this.dtpCheckIn);
            this.panel2.Controls.Add(this.txtNoOfDays);
            this.panel2.Controls.Add(this.txtRoomRate);
            this.panel2.Controls.Add(this.txtNoOfAdult);
            this.panel2.Controls.Add(this.txtNoOfChildern);
            this.panel2.Controls.Add(this.cmbRoomType);
            this.panel2.Controls.Add(this.cmbRoomCategory);
            this.panel2.Controls.Add(this.lblRoomrate);
            this.panel2.Controls.Add(this.lblNoOfDays);
            this.panel2.Controls.Add(this.lblCheckOut);
            this.panel2.Controls.Add(this.lblRmType);
            this.panel2.Controls.Add(this.lblNoOfChild);
            this.panel2.Controls.Add(this.lblNoOfAdults);
            this.panel2.Controls.Add(this.lblRoomCategory);
            this.panel2.Controls.Add(this.lblCheckIn);
            this.panel2.Controls.Add(this.lblRoomNo);
            this.panel2.Controls.Add(this.txtIdNo);
            this.panel2.Controls.Add(this.cmbIdProof);
            this.panel2.Controls.Add(this.txtAddress);
            this.panel2.Controls.Add(this.rdoFemale);
            this.panel2.Controls.Add(this.rdoMale);
            this.panel2.Controls.Add(this.txtName);
            this.panel2.Controls.Add(this.txtGuestId);
            this.panel2.Controls.Add(this.lblIdNo);
            this.panel2.Controls.Add(this.lblIdProof);
            this.panel2.Controls.Add(this.lblCity);
            this.panel2.Controls.Add(this.lblAddress);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.lblGuestId);
            this.panel2.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(60, 72);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1240, 443);
            this.panel2.TabIndex = 0;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // cmbRoomNo
            // 
            this.cmbRoomNo.Font = new System.Drawing.Font("Centaur", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRoomNo.FormattingEnabled = true;
            this.cmbRoomNo.Location = new System.Drawing.Point(989, 173);
            this.cmbRoomNo.Margin = new System.Windows.Forms.Padding(2);
            this.cmbRoomNo.Name = "cmbRoomNo";
            this.cmbRoomNo.Size = new System.Drawing.Size(228, 28);
            this.cmbRoomNo.TabIndex = 54;
            this.cmbRoomNo.SelectedIndexChanged += new System.EventHandler(this.cmbRoomNo_SelectedIndexChanged);
            this.cmbRoomNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbRoomNo_KeyDown_1);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(60, 505);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1239, 188);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // FrmRoomBookingcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1440, 758);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmRoomBookingcs";
            this.Text = "`";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmRoomBookingcs_Load);
            this.panel1.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ErrorProvider)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblRoomBooking;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.ErrorProvider ErrorProvider;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtContactNo;
        private System.Windows.Forms.Label lblContactNo;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.RadioButton rdoOther;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.TextBox txtNoOfDays;
        private System.Windows.Forms.TextBox txtRoomRate;
        private System.Windows.Forms.TextBox txtNoOfAdult;
        private System.Windows.Forms.TextBox txtNoOfChildern;
        private System.Windows.Forms.ComboBox cmbRoomType;
        private System.Windows.Forms.ComboBox cmbRoomCategory;
        private System.Windows.Forms.Label lblRoomrate;
        private System.Windows.Forms.Label lblNoOfDays;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.Label lblRmType;
        private System.Windows.Forms.Label lblNoOfChild;
        private System.Windows.Forms.Label lblNoOfAdults;
        private System.Windows.Forms.Label lblRoomCategory;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.TextBox txtIdNo;
        private System.Windows.Forms.ComboBox cmbIdProof;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.RadioButton rdoFemale;
        private System.Windows.Forms.RadioButton rdoMale;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtGuestId;
        private System.Windows.Forms.Label lblIdNo;
        private System.Windows.Forms.Label lblIdProof;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblGuestId;
        private System.Windows.Forms.ComboBox cmbRoomNo;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnAdd;
    }
}