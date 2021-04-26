using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class DTSSKUFactory : IBIExtractFactory<DTSSKU>
    {
        public DTSSKU Create(IDataReader reader)
        {
            DTSSKU dtsSKU = new DTSSKU
            {
                Sku = Convert.ToString(reader["Sku"]),
                Vendor = Convert.ToString(reader["Vendor"]),
                StartDate = Convert.ToDateTime(reader["StartDate"]),
                EndDate = Convert.ToDateTime(reader["EndDate"]),
                VendorPackQty = Convert.ToInt32(reader["VendorPackQty"]),
                OrderSun = Convert.ToString(reader["OrderSun"]),
                OrderMon = Convert.ToString(reader["OrderMon"]),
                OrderTue = Convert.ToString(reader["OrderTue"]),
                OrderWed = Convert.ToString(reader["OrderWed"]),
                OrderThur = Convert.ToString(reader["OrderThur"]),
                OrderFri = Convert.ToString(reader["OrderFri"]),
                OrderSat = Convert.ToString(reader["OrderSat"]),
                CreatedBy = Convert.ToString(reader["CreatedBy"]),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"])
            };

            return dtsSKU;
        }
    }
}
