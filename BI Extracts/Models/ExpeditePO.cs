using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class ExpeditePO : BILayout, IRecordLayout
    {
        public string Division { get; set; }

        public string PO { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public string DeliveryDateString
        {
            get
            {
                if (DeliveryDate.HasValue)
                    return DeliveryDate.Value.ToString("M/d/yyyy hh:mm:ss tt");
                else
                    return "";
            }
        }

        public DateTime OverrideDate { get; set; }

        public string OverrideDateString
        {
            get
            {
                return OverrideDate.ToString("M/d/yyyy hh:mm:ss tt");
            }
        }

        public string CreatedBy { get; set; }

        public DateTime? CreateDate { get; set; }

        public string CreateDateString
        {
            get
            {
                if (CreateDate.HasValue)
                    return CreateDate.Value.ToString("M/d/yyyy h:mm:ss tt");
                else
                    return "";
            }
        }

        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|", Division, PO, OverrideDateString, CreatedBy, CreateDateString);
        }
    }
}
