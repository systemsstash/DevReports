using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using DevExpress.XtraReports.UI;
using DxCoreReportViewer25.Models;

namespace DxCoreReportViewer25.reps
{
    public partial class CashierReport : DevExpress.XtraReports.UI.XtraReport
    {
        public List<Booking> dsBookings { get; set; }

        public CashierReport()
        {
            InitializeComponent();
        }

        private void CashierReport_BeforePrint(object sender, CancelEventArgs e)
        {
            int AttendentId = Convert.ToInt32(this.GetCurrentColumnValue("Id"));
            var positionlst = dsBookings.Where(x => x.AttendentId == AttendentId).SelectMany(x => x.Position).ToList();
            this.subreport1.ReportSource.DataSource = positionlst.GroupBy(p => p.PaymentTypeName, (key, g) => new { PaymentTypeName = key, Price = g.Sum(a => a.Price) });

            var cancelList = dsBookings.Where(a => a.BookingType.ToLower() == "cancel" && a.AttendentId == AttendentId).ToList();
            var totalSum = cancelList.SelectMany(a => a.Position).Sum(a => a.Price);
            var totalCount = cancelList.Count();
            this.subreport2.ReportSource.DataSource = new List<dynamic> { new { Id = cancelList.Count(), Total = totalSum } };
        }
    }
}
