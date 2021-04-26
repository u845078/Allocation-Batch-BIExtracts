using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class StoreSeasonalty : BILayout, IRecordLayout
    {
        public int ID { get; set; }
        public string Division { get; set; }
        public string Store { get; set; }
        public string Name { get; set; }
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
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|", ID, Division, Store, Name, CreatedBy, CreateDateString);
        }
    }
}
