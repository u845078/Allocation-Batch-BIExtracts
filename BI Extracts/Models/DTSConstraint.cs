using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class DTSConstraint : BILayout, IRecordLayout
    {
        public string Sku { get; set; }

        public string Size { get; set; }
        public int MaxQty { get; set; }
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
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateDateString
        {
            get
            {
                return CreateDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }
        public int VendorPackQty { get; set; }


        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|", Sku, Size, MaxQty.ToString(), StartDateString, EndDateString, CreatedBy, CreateDateString, VendorPackQty.ToString());
        }
    }
}
