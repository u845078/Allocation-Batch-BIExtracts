using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class StoreSeasonalityFactory : IBIExtractFactory<StoreSeasonalty>
    {
        public StoreSeasonalty Create(IDataReader reader)
        {
            StoreSeasonalty storeSeasonalty = new StoreSeasonalty
            {
                ID = Convert.ToInt32(reader["ID"]),
                Division = Convert.ToString(reader["Division"]),
                Name = Convert.ToString(reader["Name"]),
                Store = Convert.ToString(reader["Store"]),
                CreatedBy = Convert.ToString(reader["CreatedBy"]),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"])
            };

            return storeSeasonalty;
        }
    }
}
