using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class StoreRangeFactory : IBIExtractFactory<StoreRange>
    {
        public StoreRange Create(IDataReader reader)
        {
            StoreRange storeRange = new StoreRange
            {
                ID = Convert.ToInt64(reader["ID"]),
                Division = Convert.ToString(reader["Division"]),
                Store = Convert.ToString(reader["Store"]),
                Sku = Convert.ToString(reader["Sku"]),
                CreatedBy = Convert.ToString(reader["CreatedBy"]),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"]),
                StartDate = Convert.IsDBNull(reader["StartDate"]) ? new DateTime() : Convert.ToDateTime(reader["StartDate"]),
                EndDate = Convert.IsDBNull(reader["EndDate"]) ? new DateTime() : Convert.ToDateTime(reader["EndDate"]),
                Size = Convert.ToString(reader["Size"]),
                Min = Convert.ToString(reader["Min"]),
                Max = Convert.ToString(reader["Max"]),
                Days = Convert.ToString(reader["Days"]),
                Range = Convert.ToString(reader["Range"]),
                InitialDemand = Convert.ToString(reader["InitialDemand"]),
                FirstReceiptDate = Convert.IsDBNull(reader["FirstReceiptDate"]) ? new DateTime?() : new DateTime?(Convert.ToDateTime(reader["FirstReceiptDate"])),
                DeliveryGroupName = Convert.ToString(reader["DeliveryGroupName"]),
                Launch = reader["Launch"].ToString() == "1",
                LaunchDate = Convert.IsDBNull(reader["LaunchDate"]) ? new DateTime?() : new DateTime?(Convert.ToDateTime(reader["LaunchDate"])),
                StoreCount = Convert.ToInt64(reader["RangePlanStoreCount"]),
                DeliveryGroupStoreCount = Convert.ToInt64(reader["DeliveryGroupStoreCount"]),
                Description = Convert.ToString(reader["PlanDescription"]),
                PlanType = Convert.ToString(reader["PlanType"]),
                DeliveryGroupStartDate = Convert.IsDBNull(reader["DeliveryGroupStartDate"]) ? new DateTime?()
                    : new DateTime?(Convert.ToDateTime(reader["DeliveryGroupStartDate"])),
                DeliveryGroupEndDate = Convert.IsDBNull(reader["DeliveryGroupEndDate"]) ? new DateTime?()
                    : new DateTime?(Convert.ToDateTime(reader["DeliveryGroupEndDate"]))
            };

            return storeRange;
        }
    }
}
