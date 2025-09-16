using DevExpress.XtraReports.UI;
using DxCoreReportViewer25.Models;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace DxCoreReportViewer25.reps
{
    public partial class VendingMachine_Main : DevExpress.XtraReports.UI.XtraReport
    {
        public VendingMachine_Main()
        {
            InitializeComponent();
        }

        public List<CheckOut> dsCheckOutList { get; set; }
       
        private void VendingMachine_Main_BeforePrint(object sender, CancelEventArgs e)
        {
            int deviceId = Convert.ToInt32(this.GetCurrentColumnValue("DeviceId"));
            var checkOutList = dsCheckOutList.Where(x => x.DeviceId == deviceId).Select(x => new CheckOutWithdrawl()
            {
                Datum = x.EndTime.Value,
                Ladung = x.Bookings.SelectMany(a => a.Position).Where(a => a.Price > 0).Sum(a => a.Price),
                Rucknahme = Math.Abs(x.Bookings.SelectMany(a => a.Position).Where(a => a.Price < 0).Sum(a => a.Price)),
                Gesamt = x.Bookings.SelectMany(a => a.Position).Where(a => a.Price > 0).Sum(a => a.Price) + x.Bookings.SelectMany(a => a.Position).Where(a => a.Price < 0).Sum(a => a.Price),
            }).ToList();
            this.subreport1.ReportSource.DataSource = checkOutList;
        }
    }
}
