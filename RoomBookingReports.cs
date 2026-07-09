using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace WindowsFormsApplicationProject
{
    public partial class RoomBookingReports : Form
    {
        public RoomBookingReports()
        {
            InitializeComponent();
        }

        private void RoomBookingReports_Load(object sender, EventArgs e)
        {
            ReportDocument crypt = new ReportDocument();
            //crypt.Load()
            //crypt.Load("C: /Users/HP/source/repos/ProjectHotelManagementSystem/WindowsFormsApplicationProject/CrystalReport3.rpt");
            crypt.Load("E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/crystalreport3.rpt");

            crystalReportViewer1.ReportSource = crypt;
            crystalReportViewer1.Refresh();
            crystalReportViewer1.Show();
                

        }
    }
}
