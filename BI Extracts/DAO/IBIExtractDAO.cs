using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using System.Data;

namespace Footlocker.Logistics.Allocation.BI_Extracts.DAO
{
    public interface IBIExtractDAO
    {
        IDataReader GetData(string storedProcedure);
    }
}
