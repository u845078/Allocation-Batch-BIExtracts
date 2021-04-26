using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class Hold : BILayout, IRecordLayout
    {
        public long ID { get; set; }
        public string Division { get; set; }
        public string Store { get; set; }
        public string Level { get; set; }
        public string Value { get; set; }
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
        public char ReserveInventory { get; set; }
        public string Duration { get; set; }
        public string Comments { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateDateString
        {
            get
            {
                return CreateDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }
        public string BISKU { get; set; }


        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|", ID, Division, Store, Level, Value, StartDateString, EndDateString, ReserveInventory, Duration,
                Comments, CreatedBy, CreateDateString, BISKU);
        }
    }
}
