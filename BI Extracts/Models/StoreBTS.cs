using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class StoreBTS : BILayout, IRecordLayout
    {
        public int ID { get; set; }
        public string Division { get; set; }
        public string Store { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }
        public string TYLY { get; set; }
        public int Count { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateDateString
        {
            get
            {
                return CreateDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }
        public int TY { get; set; }

        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|", ID, Division, Store, Name, Year.ToString(), TYLY, Count.ToString(), CreatedBy, CreateDateString, TY.ToString());
        }
    }
}
