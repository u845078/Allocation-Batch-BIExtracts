using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class FOQ : BILayout, IRecordLayout
    {
        public int PullId { get; set; }
        public DateTime SessionDate { get; set; }
        public string SessionDateString
        {
            get
            {
                return SessionDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }
        public long RangeSessionId { get; set; }
        public int RawQty { get; set; }
        public int DCQty { get; set; }
        public decimal Ratio { get; set; }
        public string RatioString
        {
            get
            {
                return string.Format("{0:0.00}", Ratio);
            }
        }
        public int QtyAdjustment { get; set; }
        public int FinalQty { get; set; }
        public DateTime WeekStartDate { get; set; }
        public string WeekStartDateString
        {
            get
            {
                return WeekStartDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }
        public long ItemId { get; set; }
        public string MerchantSku { get; set; }
        public string Size { get; set; }
        public string Division { get; set; }
        public string Store { get; set; }

        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|", 
                PullId, SessionDateString, RangeSessionId.ToString(), RawQty.ToString(), DCQty.ToString(), RatioString, QtyAdjustment.ToString(), 
                FinalQty.ToString(), WeekStartDateString, ItemId.ToString(), MerchantSku, Size, Division, Store);
        }
    }
}
