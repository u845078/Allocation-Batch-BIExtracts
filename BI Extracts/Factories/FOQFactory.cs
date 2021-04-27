using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class FOQFactory : IBIExtractFactory<FOQ>
    {
        public FOQ Create(IDataReader reader)
        {
            FOQ foq = new FOQ
            {
                PullId = Convert.ToInt32(reader["pullid"]),
                Division = Convert.ToString(reader["StoreDivision"]),
                Store = Convert.ToString(reader["Store"]),
                DCQty = Convert.ToInt32(reader["DCQty"]),
                FinalQty = Convert.ToInt32(reader["FinalQty"]),
                RawQty = Convert.ToInt32(reader["RawQty"]),
                Ratio = Convert.ToDecimal(reader["Ratio"]),
                ItemId = Convert.ToInt64(reader["ItemID"]),
                MerchantSku = Convert.ToString(reader["MerchantSku"]),
                Size = Convert.ToString(reader["Size"]),
                SessionDate = Convert.ToDateTime(reader["SessionDate"]),
                WeekStartDate = Convert.ToDateTime(reader["WeekStartDate"]),
                RangeSessionId = Convert.ToInt64(reader["RangeSessionId"]),
                QtyAdjustment = Convert.ToInt32(reader["QtyAdjustment"])
            };

            return foq;
        }
    }
}
