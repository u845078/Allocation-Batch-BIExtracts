using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class DTSSKU : BILayout, IRecordLayout
    {
        public string Sku { get; set; }
        public string Vendor { get; set; }
        public DateTime StartDate { get; set; }
        public string StartDateString
        {
            get
            {
                return StartDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }

        public DateTime EndDate { get; set; }
        public string EndDateString
        {
            get
            {
                return EndDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }
        public int VendorPackQty { get; set; }
        public string OrderSun { get; set; }
        public string OrderMon { get; set; }
        public string OrderTue { get; set; }
        public string OrderWed { get; set; }
        public string OrderThur { get; set; }
        public string OrderFri { get; set; }
        public string OrderSat { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateDateString
        {
            get
            {
                return CreateDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }
        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|", Sku, Vendor, StartDateString, EndDateString, VendorPackQty.ToString(), OrderSun,
                OrderMon, OrderTue, OrderWed, OrderThur, OrderFri, OrderSat, CreatedBy, CreateDateString);
        }
    }
}
