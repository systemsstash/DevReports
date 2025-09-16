using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace DxCoreReportViewer25.Models
{

    public class Position
    {
        public long Id { get; set; }

        public long BookingId { get; set; }
        [ForeignKey("BookingId")]
        public Booking Booking { get; set; }
      

        #region beachten: die position kann entweder ein article oder ein extra sein
        public int? ArticleID { get; set; }
        public string ArticleName { get; set; }

        public int? ExtraID { get; set; }
        public string ExtraName { get; set; }

        #endregion

        public int? PaymentTypeId { get; set; }
        public string PaymentTypeName { get; set; }
        public int? TaxId { get; set; }
        public double TaxValue { get; set; }

        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }

        public decimal? QuantityFactor { get; set; }
        public decimal PricePerUnit { get; set; }
    }
    public class Booking
    {
        public long Id { get; set; }

        public DateTime TimeStampStart { get; set; }
        public DateTime Date { get; set; }

        public int UserGroupId { get; set; }
        public int GrantValue { get; set; }
        public int AttendentId { get; set; }
        /// <summary>
        /// Belegnummer: BON_ID noch in Klärung, aber scheinbar immer unterschiedlich pro Vorgang (Booking)
        /// </summary>
        public long ReceiptId { get; set; }

        /// <summary>
        /// Belegnummer: BON_NR noch in Klärung, aber scheinbar immer gleich über mehrere Vorgänge (Bookings)
        /// </summary>
        public long ReceiptNumber { get; set; }

        public List<Position> Position { get; set; }

        public int? CurrencyId { get; set; }
        public string CurrencyName { get; set; }

        public int DeviceId { get; set; } // DeviceId darf nicht nullable sein

        /// <summary>
        /// See enum BookingTypes
        /// </summary>
        public string BookingType { get; set; }

        public int? OriginCustomerId { get; set; }
        public string OriginCustomerName { get; set; }
        public string KeyCardNumber { get; set; }
        public string CostCentreNumber { get; set; }
        public decimal? KeyCardBalance { get; set; }


        public bool IsInHouse { get; set; }


        [NotMapped]
        public string Total
        {
            get
            {
                if (Position == null || Position?.Count == 0)
                    return "";
                else
                {
                    var total = Position.Sum(x => x.Price);
                    var totalAsString = $"{total:F2} EUR";

                    return totalAsString;
                }
            }

        }
        public IEnumerable<Booking> GetBookingList()
        {
            List<Booking> bl = new List<Booking>();
            List<Position> posList = new List<Position>();
            posList.Add(new Position() { TaxValue = 1, TaxId = 1, PaymentTypeName = "cheque", Price = 100 });
            posList.Add(new Position() { TaxValue = 2, TaxId = 2, PaymentTypeName = "Cash", Price = 200 });
            posList.Add(new Position() { TaxValue = 3, TaxId = 3, PaymentTypeName = "Online", Price = 300 });
            posList.Add(new Position() { TaxValue = 4, TaxId = 4, PaymentTypeName = "cheque", Price = 400 });
            posList.Add(new Position() { TaxValue = 5, TaxId = 5, PaymentTypeName = "Cash", Price = 500 });
            bl.Add(new Booking() { Id = 1, Position = posList });
            return bl;
        }
    }

    public class ArticlePosition : Position
    {
        public int ArticleCount { get; set; }
        public decimal? ArticleTotal { get; set; }
    }

    /// <summary>
    /// For using at Booking.BookingTypes
    /// </summary>
    public enum BookingTypes
    {
        /// <summary>
        /// A normal booking
        /// </summary>
        Booking,

        /// <summary>
        /// Reversal (Storno, Gegenbuchung) of a Booking => Normaler Beleg im DSFINVK (also wie Booking)
        /// </summary>
        Cancellation,

        /// <summary>
        /// Abortion of a booking - Abbruch eines Vorgangs => entspricht AVBelegabbruch DSFINV-K
        /// </summary>
        Abortion,

        /// <summary>
        /// Zahlungsmittelbestandsänderung - Wenn eine Ein- oder Auszahlung aus der Kasse vorgenommen wird
        /// </summary>
        CashChange,

        /// <summary>
        /// Bargeldbestand
        /// </summary>
        CashOnHand
    }

    public class CheckOut
    {
        public int Id { get; set; }
        public int CheckOutNumber { get; set; }
        public int ShopId { get; set; }
        public int DeviceId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public List<Booking> Bookings { get; set; }

    }

    public class CheckOutWithdrawl
    {
        public DateTime Datum { get; set; }
        public decimal Ladung { get; set; }
        public decimal Rucknahme { get; set; }
        public decimal Gesamt { get; set; }
    }
    public class KeyCardDetails
    {
        public int Kasse { get; set; }
        public long Beleg { get; set; }
        public DateTime Datum { get; set; }
        public decimal Startsaldo { get; set; }
        public decimal Buchung { get; set; }
        public decimal Endsaldo { get; set; }
        public decimal Differenz { get; set; }
    }

}


