using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplicationProject
{
    public partial class FrmMainBoard : Form
    {
        public FrmMainBoard()
        {
            InitializeComponent();
        }

        private void checkOutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageRoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRoomsDetails f = new FrmRoomsDetails();
            f.Show();
        }

        private void FrmMainBoard_Load(object sender, EventArgs e)
        {
          
        }

        private void roomListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRoomList f = new FrmRoomList();
            f.Show();
        }

        private void checkInFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCheckIn f = new FrmCheckIn();
            f.Show();

        }

        private void checkOutFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCheckOut f = new FrmCheckOut();
            f.Show();
        }

    
        
            
           
   
        private void roomDetailsFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRoomsDetails f = new FrmRoomsDetails();
            f.Show();
        }

        private void roomBookingFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRoomBookingcs f = new FrmRoomBookingcs();
            f.Show();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void roomDetalisReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmReportscs r = new FrmReportscs();
            r.Show();
            
        }

        private void checkInReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckInReports c = new CheckInReports();
            c.Show();
        }

        private void checkOutReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckOutReports o = new CheckOutReports();
            o.Show();

        }

        private void roomBookingReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RoomBookingReports r = new RoomBookingReports();
            r.Show();

        }

        private void guestBillReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BillReports g = new BillReports();
            g.Show();

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}
