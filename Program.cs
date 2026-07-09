using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplicationProject
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
           Application.EnableVisualStyles();
           Application.SetCompatibleTextRenderingDefault(false);
         //  Application.Run(new Form1());
         // Application.Run(new FrmRoomBookingcs());
         // Application.Run(new FrmRoomsDetails());
         // Application.Run(new FrmCheckIn());
         //  Application.Run(new FrmCheckOut());
          // Application.Run(new FrmGuestDetails());
          Application.Run(new FrmLogin());
         // Application.Run(new FrmRoomList());
         // Application.Run(new FrmMainBoard());
         // Application.Run(new GuestBill());
         // Application.Run(new FrmReportscs());
         // Application.Run(new RoomBookingReports());





        }
    }
    
}
