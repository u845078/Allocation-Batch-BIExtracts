using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class RingFence : BILayout, IRecordLayout
    {
        private string _store;
        private string _sku;

        public long ID { get; set; }
        public string Division { get; set; }

        public string Store
        {
            get
            {
                return _store;
            }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    if (value.Length <= 2)
                    {
                        _store = value.PadLeft(2, '0');
                    }
                    else
                    {
                        _store = value.PadLeft(5, '0');
                    }
                }
                else
                {
                    _store = value;
                }
            }
        }

        public string Sku
        {
            get
            {
                return _sku;
            }
            set
            {
                _sku = value.Trim();
            }
        }

        public string Size { get; set; }
        public string PO { get; set; }
        public string MFCode { get; set; }
        public int Qty { get; set; }
        public int BinQty { get; set; }
        public int CaseQty { get; set; }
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

        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|", ID, Division, Store, Sku, Size, PO, MFCode, BinQty.ToString(), CaseQty.ToString(),
                StartDateString, EndDateString, CreatedBy, CreateDateString);
        }
    }
}
