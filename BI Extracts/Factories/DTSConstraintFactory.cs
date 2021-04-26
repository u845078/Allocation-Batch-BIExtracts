using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class DTSConstraintFactory : IBIExtractFactory<DTSConstraint>
    {
        public DTSConstraint Create(IDataReader reader)
        {
            DTSConstraint dtsConstraint = new DTSConstraint
            {
                Sku = Convert.ToString(reader["Sku"]),
                Size = Convert.ToString(reader["Size"]),
                MaxQty = Convert.ToInt32(reader["MaxQty"]),
                StartDate = Convert.ToDateTime(reader["StartDate"]),
                EndDate = Convert.ToDateTime(reader["EndDate"]),
                CreatedBy = Convert.ToString(reader["CreatedBy"]),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"]),
                VendorPackQty = Convert.ToInt32(reader["VendorPackQty"])
            };

            return dtsConstraint;
        }
    }
}
