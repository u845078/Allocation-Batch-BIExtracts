using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public class StoreRange : BILayout, IRecordLayout
    {
        public long ID { get; set; }
        public string Division { get; set; }
        public string Store { get; set; }
        public string Sku { get; set; }
        public string Size { get; set; }
        public string Min { get; set; }
        public string Max { get; set; }
        public string Days { get; set; }
        public string InitialDemand { get; set; }
        public string Range { get; set; }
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

        public DateTime? FirstReceiptDate { get; set; }
        public string FirstReceiptDateString
        {
            get
            {
                if (FirstReceiptDate.HasValue)
                    return FirstReceiptDate.Value.ToString("M/d/yyyy h:mm:ss tt");
                else
                    return "";
            }
        }
        public string DeliveryGroupName { get; set; }

        public bool Launch { get; set; }

        public DateTime? LaunchDate { get; set; }
        public string LaunchDateString
        {
            get
            {
                if (LaunchDate.HasValue)
                    return LaunchDate.Value.ToString("M/d/yyyy h:mm:ss tt");
                else
                    return "";
            }
        }

        public string Description { get; set; }
        public string PlanType { get; set; }

        public DateTime? DeliveryGroupStartDate { get; set; }
        public string DeliveryGroupStartDateString
        {
            get
            {
                if (DeliveryGroupStartDate.HasValue)
                    return DeliveryGroupStartDate.Value.ToString("M/d/yyyy h:mm:ss tt");
                else
                    return "";
            }
        }

        public DateTime? DeliveryGroupEndDate { get; set; }
        public string DeliveryGroupEndDateString
        {
            get
            {
                if (DeliveryGroupEndDate.HasValue)
                    return DeliveryGroupEndDate.Value.ToString("M/d/yyyy h:mm:ss tt");
                else
                    return "";
            }
        }
        public long StoreCount { get; set; }

        public long DeliveryGroupStoreCount { get; set; }

        override public string GetRecordAsString()
        {
            return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|{15}|{16}|{17}|{18}|{19}|{20}|{21}|{22}|{23}|", 
                ID, Division, Store, Sku, Size, Min, Max, Days, InitialDemand, Range, 
                StartDateString, EndDateString, CreatedBy, CreateDateString, FirstReceiptDateString, DeliveryGroupName, Launch.ToString(), LaunchDateString, Description, PlanType,
                DeliveryGroupStartDateString, DeliveryGroupEndDateString, StoreCount.ToString(), DeliveryGroupStoreCount.ToString());
        }
    }
}
