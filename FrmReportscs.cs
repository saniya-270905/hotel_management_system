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
    public partial class FrmReportscs : Form
    {
        public FrmReportscs()
        {
            InitializeComponent();
        }

        private void crystalReport21_InitReport(object sender, EventArgs e)
        {

        }

        private void crystalReport4_InitReport(object sender, EventArgs e)
        {

        }

        private void FrmReportscs_Load(object sender, EventArgs e)
        {
            ReportDocument crypt = new ReportDocument();
            crypt.Load("E:/ProjectHotelManagementSystem/WindowsFormsApplicationProject/CrystalReport4.rpt");
            crystalReportViewer1.ReportSource = crypt;
            crystalReportViewer1.Refresh();
            crystalReportViewer1.Show();


        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {


        }
    }
}
