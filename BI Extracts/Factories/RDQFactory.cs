using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class RDQFactory : IBIExtractFactory<RDQ>
    {
        public RDQ Create(IDataReader reader)
        {
            RDQ rdq = new RDQ
            {
                ID = Convert.ToInt64(reader["ID"]),
                Division = Convert.ToString(reader["Division"]),
                Store = Convert.ToString(reader["ToStore"]),
                DCID = Convert.ToString(reader["FromWarehouse"]),
                PO = Convert.ToString(reader["PO"]),
                Sku = Convert.ToString(reader["Sku"]),
                Size = Convert.ToString(reader["Size"]),
                Qty = Convert.ToInt32(reader["Qty"]),
                BinQty = Convert.ToInt32(reader["BinQty"]),
                CaseQty = Convert.ToInt32(reader["CaseQty"]),
                CreatedBy = Convert.ToString(reader["CreatedBy"]),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"]),
                Type = Convert.ToString(reader["Type"]),
                DestinationType = Convert.ToString(reader["DestinationType"]),
                Status = Convert.ToString(reader["Status"]),
                ActiveInd = Convert.ToString(reader["ActiveInd"]),
                ExpectedShipDate = Convert.IsDBNull(reader["ExpectedShipDate"]) ? new DateTime?() : new DateTime?(Convert.ToDateTime(reader["ExpectedShipDate"])),
                ExpectedReceiptDate = Convert.IsDBNull(reader["ExpectedReceiptDate"]) ? new DateTime?() : new DateTime?(Convert.ToDateTime(reader["ExpectedReceiptDate"])),
                NeedQty = Convert.ToInt32(reader["NeedQty"]),
                TargetQty = Convert.ToInt32(reader["TargetQty"]),
                ForecastQty = Convert.ToInt32(reader["ForecastQty"]),
                OptimalQty = Convert.ToString(reader["OptimalQty"]),
                UserRequestedQty = Convert.ToString(reader["UserRequestedQty"]),
                RequestedQty = Convert.ToString(reader["RequestedQty"])
            };

            return rdq;
        }
    }
}
