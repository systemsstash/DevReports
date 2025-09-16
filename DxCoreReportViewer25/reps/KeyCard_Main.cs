using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using DevExpress.XtraReports.UI;
using DxCoreReportViewer25.Models;

namespace DxCoreReportViewer25.reps
{
    public partial class KeyCard_Main : DevExpress.XtraReports.UI.XtraReport
    {
        public List<Booking> dsBookings { get; set; }
        public KeyCard_Main()
        {
            InitializeComponent();
        }

        private void KeyCard_Main_BeforePrint(object sender, CancelEventArgs e)
        {
            int KeyCardNumber = Convert.ToInt32(this.GetCurrentColumnValue("KeyCardNumber"));
            List<KeyCardDetails> keyCardDetails = new List<KeyCardDetails>();
            KeyCardDetails KeyCardModel = new KeyCardDetails();
            decimal balance = 0;
            foreach (var model in dsBookings.Where(a => a.KeyCardNumber == Convert.ToString(KeyCardNumber)).OrderBy(a => a.Date).ToList())
            {
                KeyCardModel = new KeyCardDetails();
                KeyCardModel.Datum = model.Date;
                KeyCardModel.Kasse = model.DeviceId;
                KeyCardModel.Beleg = model.ReceiptId;
                KeyCardModel.Startsaldo = model.KeyCardBalance.Value - model.Position.Sum(a => a.Price);
                KeyCardModel.Buchung = model.Position.Sum(a => a.Price);
                KeyCardModel.Endsaldo = model.KeyCardBalance.Value;
                KeyCardModel.Differenz = (model.KeyCardBalance.Value - model.Position.Sum(a => a.Price)) - balance;
                balance = model.KeyCardBalance.Value;
                keyCardDetails.Add(KeyCardModel);
            }
            this.subreport1.ReportSource.DataSource = keyCardDetails;
        }
    }
}
