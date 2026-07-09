
namespace WindowsFormsApplicationProject
{
    partial class FrmMainBoard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMainBoard));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.RoomDetailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.roomDetailsFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.roomBookingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.roomBookingFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkInToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkInFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkOutFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.roomDetalisReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.roomBookingReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkInReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkOutReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.guestBillReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblBestPlace = new System.Windows.Forms.Label();
            this.lblBestStay = new System.Windows.Forms.Label();
            this.cachedCrystalReport11 = new WindowsFormsApplicationProject.CachedCrystalReport1();
            this.cachedCrystalReport12 = new WindowsFormsApplicationProject.CachedCrystalReport1();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.RoomDetailToolStripMenuItem,
            this.roomBookingToolStripMenuItem,
            this.checkInToolStripMenuItem,
            this.checkOutToolStripMenuItem,
            this.reportToolStripMenuItem,
            this.logOutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1387, 39);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // RoomDetailToolStripMenuItem
            // 
            this.RoomDetailToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.roomDetailsFormToolStripMenuItem});
            this.RoomDetailToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoomDetailToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.RoomDetailToolStripMenuItem.Name = "RoomDetailToolStripMenuItem";
            this.RoomDetailToolStripMenuItem.Size = new System.Drawing.Size(224, 35);
            this.RoomDetailToolStripMenuItem.Text = "                Room Details";
            this.RoomDetailToolStripMenuItem.Click += new System.EventHandler(this.manageRoomToolStripMenuItem_Click);
            // 
            // roomDetailsFormToolStripMenuItem
            // 
            this.roomDetailsFormToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.roomDetailsFormToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.roomDetailsFormToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.roomDetailsFormToolStripMenuItem.Name = "roomDetailsFormToolStripMenuItem";
            this.roomDetailsFormToolStripMenuItem.Size = new System.Drawing.Size(257, 32);
            this.roomDetailsFormToolStripMenuItem.Text = "Room Details Form";
            this.roomDetailsFormToolStripMenuItem.Click += new System.EventHandler(this.roomDetailsFormToolStripMenuItem_Click);
            // 
            // roomBookingToolStripMenuItem
            // 
            this.roomBookingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.roomBookingFormToolStripMenuItem});
            this.roomBookingToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.roomBookingToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.roomBookingToolStripMenuItem.Name = "roomBookingToolStripMenuItem";
            this.roomBookingToolStripMenuItem.Size = new System.Drawing.Size(235, 35);
            this.roomBookingToolStripMenuItem.Text = "               Room Booking";
            // 
            // roomBookingFormToolStripMenuItem
            // 
            this.roomBookingFormToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.roomBookingFormToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.roomBookingFormToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.roomBookingFormToolStripMenuItem.Name = "roomBookingFormToolStripMenuItem";
            this.roomBookingFormToolStripMenuItem.Size = new System.Drawing.Size(272, 32);
            this.roomBookingFormToolStripMenuItem.Text = "Room Booking Form";
            this.roomBookingFormToolStripMenuItem.Click += new System.EventHandler(this.roomBookingFormToolStripMenuItem_Click);
            // 
            // checkInToolStripMenuItem
            // 
            this.checkInToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.checkInFormToolStripMenuItem});
            this.checkInToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkInToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.checkInToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkInToolStripMenuItem.Name = "checkInToolStripMenuItem";
            this.checkInToolStripMenuItem.Size = new System.Drawing.Size(177, 35);
            this.checkInToolStripMenuItem.Text = "               Check In";
            // 
            // checkInFormToolStripMenuItem
            // 
            this.checkInFormToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.checkInFormToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkInFormToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.checkInFormToolStripMenuItem.Name = "checkInFormToolStripMenuItem";
            this.checkInFormToolStripMenuItem.Size = new System.Drawing.Size(218, 32);
            this.checkInFormToolStripMenuItem.Text = "Check In Form";
            this.checkInFormToolStripMenuItem.Click += new System.EventHandler(this.checkInFormToolStripMenuItem_Click);
            // 
            // checkOutToolStripMenuItem
            // 
            this.checkOutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.checkOutFormToolStripMenuItem});
            this.checkOutToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkOutToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.checkOutToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkOutToolStripMenuItem.Name = "checkOutToolStripMenuItem";
            this.checkOutToolStripMenuItem.Size = new System.Drawing.Size(198, 35);
            this.checkOutToolStripMenuItem.Text = "               Check Out";
            this.checkOutToolStripMenuItem.Click += new System.EventHandler(this.checkOutToolStripMenuItem_Click);
            // 
            // checkOutFormToolStripMenuItem
            // 
            this.checkOutFormToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.checkOutFormToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkOutFormToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.checkOutFormToolStripMenuItem.Name = "checkOutFormToolStripMenuItem";
            this.checkOutFormToolStripMenuItem.Size = new System.Drawing.Size(238, 32);
            this.checkOutFormToolStripMenuItem.Text = "Check Out Form";
            this.checkOutFormToolStripMenuItem.Click += new System.EventHandler(this.checkOutFormToolStripMenuItem_Click);
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.roomDetalisReportToolStripMenuItem,
            this.roomBookingReportsToolStripMenuItem,
            this.checkInReportsToolStripMenuItem,
            this.checkOutReportsToolStripMenuItem,
            this.guestBillReportsToolStripMenuItem});
            this.reportToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(162, 35);
            this.reportToolStripMenuItem.Text = "                 Report";
            this.reportToolStripMenuItem.Click += new System.EventHandler(this.reportToolStripMenuItem_Click);
            // 
            // roomDetalisReportToolStripMenuItem
            // 
            this.roomDetalisReportToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.roomDetalisReportToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.roomDetalisReportToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.roomDetalisReportToolStripMenuItem.Name = "roomDetalisReportToolStripMenuItem";
            this.roomDetalisReportToolStripMenuItem.Size = new System.Drawing.Size(300, 32);
            this.roomDetalisReportToolStripMenuItem.Text = "Room-Detalis Report";
            this.roomDetalisReportToolStripMenuItem.Click += new System.EventHandler(this.roomDetalisReportToolStripMenuItem_Click);
            // 
            // roomBookingReportsToolStripMenuItem
            // 
            this.roomBookingReportsToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.roomBookingReportsToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.roomBookingReportsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.roomBookingReportsToolStripMenuItem.Name = "roomBookingReportsToolStripMenuItem";
            this.roomBookingReportsToolStripMenuItem.Size = new System.Drawing.Size(300, 32);
            this.roomBookingReportsToolStripMenuItem.Text = "Room-Booking Reports";
            this.roomBookingReportsToolStripMenuItem.Click += new System.EventHandler(this.roomBookingReportsToolStripMenuItem_Click);
            // 
            // checkInReportsToolStripMenuItem
            // 
            this.checkInReportsToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.checkInReportsToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkInReportsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.checkInReportsToolStripMenuItem.Name = "checkInReportsToolStripMenuItem";
            this.checkInReportsToolStripMenuItem.Size = new System.Drawing.Size(300, 32);
            this.checkInReportsToolStripMenuItem.Text = "Check-In Reports";
            this.checkInReportsToolStripMenuItem.Click += new System.EventHandler(this.checkInReportsToolStripMenuItem_Click);
            // 
            // checkOutReportsToolStripMenuItem
            // 
            this.checkOutReportsToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.checkOutReportsToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkOutReportsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.checkOutReportsToolStripMenuItem.Name = "checkOutReportsToolStripMenuItem";
            this.checkOutReportsToolStripMenuItem.Size = new System.Drawing.Size(300, 32);
            this.checkOutReportsToolStripMenuItem.Text = "Check-Out Reports";
            this.checkOutReportsToolStripMenuItem.Click += new System.EventHandler(this.checkOutReportsToolStripMenuItem_Click);
            // 
            // guestBillReportsToolStripMenuItem
            // 
            this.guestBillReportsToolStripMenuItem.BackColor = System.Drawing.Color.LightSteelBlue;
            this.guestBillReportsToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guestBillReportsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.guestBillReportsToolStripMenuItem.Name = "guestBillReportsToolStripMenuItem";
            this.guestBillReportsToolStripMenuItem.Size = new System.Drawing.Size(300, 32);
            this.guestBillReportsToolStripMenuItem.Text = "Guest-Bill Reports";
            this.guestBillReportsToolStripMenuItem.Click += new System.EventHandler(this.guestBillReportsToolStripMenuItem_Click);
            // 
            // logOutToolStripMenuItem
            // 
            this.logOutToolStripMenuItem.Font = new System.Drawing.Font("Poor Richard", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOutToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            this.logOutToolStripMenuItem.Size = new System.Drawing.Size(222, 35);
            this.logOutToolStripMenuItem.Text = "                            Log Out";
            this.logOutToolStripMenuItem.Click += new System.EventHandler(this.logOutToolStripMenuItem_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Poor Richard", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.Black;
            this.lblWelcome.Location = new System.Drawing.Point(602, 85);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(286, 28);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome to  RainForest Resort";
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            // 
            // lblBestPlace
            // 
            this.lblBestPlace.AutoSize = true;
            this.lblBestPlace.BackColor = System.Drawing.Color.Transparent;
            this.lblBestPlace.Font = new System.Drawing.Font("Centaur", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBestPlace.ForeColor = System.Drawing.Color.Transparent;
            this.lblBestPlace.Location = new System.Drawing.Point(388, 304);
            this.lblBestPlace.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBestPlace.Name = "lblBestPlace";
            this.lblBestPlace.Size = new System.Drawing.Size(0, 27);
            this.lblBestPlace.TabIndex = 2;
            // 
            // lblBestStay
            // 
            this.lblBestStay.AutoSize = true;
            this.lblBestStay.BackColor = System.Drawing.Color.Transparent;
            this.lblBestStay.Font = new System.Drawing.Font("Poor Richard", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBestStay.ForeColor = System.Drawing.Color.Transparent;
            this.lblBestStay.Location = new System.Drawing.Point(442, 127);
            this.lblBestStay.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBestStay.Name = "lblBestStay";
            this.lblBestStay.Size = new System.Drawing.Size(563, 73);
            this.lblBestStay.TabIndex = 3;
            this.lblBestStay.Text = "The Best Place To Stay";
            // 
            // FrmMainBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1387, 662);
            this.Controls.Add(this.lblBestStay);
            this.Controls.Add(this.lblBestPlace);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmMainBoard";
            this.Text = "FrmMainBoard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMainBoard_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem RoomDetailToolStripMenuItem;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblBestPlace;
        private System.Windows.Forms.Label lblBestStay;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem roomBookingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkInToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkInFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkOutFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem roomDetailsFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem roomBookingFormToolStripMenuItem;
        private CachedCrystalReport1 cachedCrystalReport11;
        private CachedCrystalReport1 cachedCrystalReport12;
        private System.Windows.Forms.ToolStripMenuItem roomDetalisReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem roomBookingReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkInReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkOutReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem guestBillReportsToolStripMenuItem;
    }
}