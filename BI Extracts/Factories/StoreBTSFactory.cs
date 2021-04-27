using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class StoreBTSFactory : IBIExtractFactory<StoreBTS>
    {
        public StoreBTS Create(IDataReader reader)
        {
            StoreBTS storeBTS = new StoreBTS
            {
                ID = Convert.ToInt32(reader["ID"]),
                Division = Convert.ToString(reader["Division"]),
                Store = Convert.ToString(reader["Store"]),
                Name = Convert.ToString(reader["Name"]),
                Count = Convert.ToInt32(reader["Count"]),
                Year = Convert.ToInt32(reader["Year"]),
                TYLY = Convert.ToString(reader["TY/LY"]),
                CreatedBy = Convert.ToString(reader["CreatedBy"]),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"]),
                TY = Convert.ToInt32(reader["TY"])
            };

            return storeBTS;
        }
    }
}
