using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Models
{
    public abstract class BILayout : IRecordLayout
    {
        public abstract string GetRecordAsString();
    }
}
