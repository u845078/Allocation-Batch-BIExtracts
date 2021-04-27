using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class HoldFactory : IBIExtractFactory<Hold>
    {
        public Hold Create(IDataReader reader)
        {
            Hold hold = new Hold
            {
                ID = Convert.ToInt64(reader["ID"]),
                Division = reader["Division"].ToString(),
                Store = reader["Store"].ToString(),
                Level = Convert.ToString(reader["Level"]),
                Value = Convert.ToString(reader["Value"]),
                StartDate = Convert.ToDateTime(reader["StartDate"]),
                EndDate = Convert.ToDateTime(reader["EndDate"]),
                ReserveInventory = Convert.ToChar(reader["ReserveInventory"]),
                Comments = Convert.ToString(reader["Comments"]),
                CreatedBy = Convert.ToString(reader["CreatedBy"]),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"]),
                Duration = Convert.ToString(reader["Duration"]),
                BISKU = Convert.ToString(reader["bisku"])
            };

            return hold;
        }
    }
}
