using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using DevExpress.XtraReports.UI;
using DxCoreReportViewer25.Models;

namespace DxCoreReportViewer25.reps
{
    public partial class TaxByCostCenter_Main : DevExpress.XtraReports.UI.XtraReport
    {
        public List<Booking> dsBookings { get; set; }
        public TaxByCostCenter_Main()
        {
            InitializeComponent();
        }

        private void TaxByCostCenter_Main_BeforePrint(object sender, CancelEventArgs e)
        {
            string CostCentreNumber = Convert.ToString(this.GetCurrentColumnValue("CostCentreNumber"));
            var bookinglst = dsBookings.Where(x => x.CostCentreNumber == CostCentreNumber).Select(z => new { ReceiptNumber = z.ReceiptNumber, Date = z.Date, DeviceId = z.DeviceId, PriceTotal = z.Position.Sum(a => a.Price) });
            this.subreport1.ReportSource.DataSource = bookinglst;

            List<Position> positionlst = dsBookings.Where(x => x.CostCentreNumber == CostCentreNumber).SelectMany(a => a.Position).ToList();
            this.subreport2.ReportSource.DataSource = positionlst.GroupBy(p => p.TaxValue, (key, g) => new { TaxValue = key, Price = g.Sum(a => a.Price) });

        }
    }
}
