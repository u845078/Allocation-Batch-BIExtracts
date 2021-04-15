using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public class ExpeditePOFactory : IBIExtractFactory<ExpeditePO>
    {
        public ExpeditePO Create(IDataReader reader)
        {
            ExpeditePO expeditePO = new ExpeditePO
            {
                Division = reader["Division"].ToString(),
                PO = reader["PO"].ToString(),
                DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"].ToString()),
                OverrideDate = Convert.ToDateTime(reader["OverrideDate"].ToString()),
                CreatedBy = reader["CreatedBy"].ToString(),
                CreateDate = Convert.ToDateTime(reader["CreateDTTM"].ToString())
            };

            return expeditePO;
        }
    }
}
