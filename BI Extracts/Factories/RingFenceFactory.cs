using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class RingFenceFactory : IBIExtractFactory<RingFence>
    {
        public RingFence Create(IDataReader reader)
        {
            RingFence ringFence = new RingFence
            {
                ID = Convert.ToInt64(reader["ID"]),
                Division = reader["Division"].ToString(),
                Store = Convert.IsDBNull(reader["Store"]) ? string.Empty : reader["Store"].ToString(),
                Sku = Convert.IsDBNull(reader["Sku"]) ? string.Empty : reader["Sku"].ToString(),
                Size = Convert.IsDBNull(reader["Size"]) ? string.Empty : reader["Size"].ToString(),
                PO = Convert.IsDBNull(reader["PO"]) ? string.Empty : reader["PO"].ToString(),
                MFCode = reader["MFCode"].ToString(),
                Qty = Convert.ToInt32(reader["Qty"]),
                BinQty = Convert.ToInt32(reader["BinQty"]),
                CaseQty = Convert.ToInt32(reader["CaseQty"]),
                StartDate = Convert.ToDateTime(reader["StartDate"].ToString()),
                EndDate = Convert.ToDateTime(reader["EndDate"].ToString()),
                CreatedBy = reader["CreatedBy"].ToString(),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"].ToString())
            };

            return ringFence;
        }
    }
}
