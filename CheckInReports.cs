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
    public partial class CheckInReports : Form
    {
        public CheckInReports()
        {
            InitializeComponent();
        }

        private void CheckInReports_Load(object sender, EventArgs e)
        {
            ReportDocument crypt = new ReportDocument();
            crypt.Load("E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/CrystalReport1.rpt");
            crystalReportViewer1.ReportSource = crypt;
            crystalReportViewer1.Refresh();
            crystalReportViewer1.Show();

        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
