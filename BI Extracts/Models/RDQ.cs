using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class RDQ : BILayout, IRecordLayout
    {
        public long ID { get; set; }
        public string Division { get; set; }
        public string Store { get; set; }
        public string Sku { get; set; }
        public string Size { get; set; }
        public int Qty { get; set; }
        public int BinQty { get; set; }
        public int CaseQty { get; set; }
        public string DCID { get; set; }
        public string PO { get; set; }
        public string Type { get; set; }
        public string DestinationType { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateDateString
        {
            get
            {
                return CreateDate.ToString("M/d/yyyy h:mm:ss tt");
            }
        }
        public string ActiveInd { get; set; }
        public DateTime? ExpectedShipDate { get; set; }
        public string ExpectedShipDateString
        {
            get
            {
                if (ExpectedShipDate.HasValue)
                    return ExpectedShipDate.Value.ToString("M/d/yyyy h:mm:ss tt");
                else
                    return "";
            }
        }
        public DateTime? ExpectedReceiptDate { get; set; }
        public string ExpectedReceiptDateString
        {
            get
            {
                if (ExpectedReceiptDate.HasValue)
                    return ExpectedReceiptDate.Value.ToString("M/d/yyyy h:mm:ss tt");
                else
                    return "";
            }
        }
        public int NeedQty { get; set; }
        public int TargetQty { get; set; }
        public int ForecastQty { get; set; }
        public string OptimalQty { get; set; }
        public string UserRequestedQty { get; set; }
        public string RequestedQty { get; set; }

        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|{15}|{16}|{17}|{18}|{19}|{20}|{21}|{22}|", 
                ID, Division, Store, Sku, Size, BinQty.ToString(), CaseQty.ToString(), DCID, PO, Type, DestinationType, Status, CreatedBy, CreateDateString, ActiveInd,
                ExpectedShipDateString, ExpectedReceiptDateString, NeedQty.ToString(), TargetQty.ToString(), ForecastQty.ToString(), OptimalQty, UserRequestedQty, RequestedQty);
        }
    }
}
