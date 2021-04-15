using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Extracts
{
    public interface IBIExtract
    {
        void Extract();
        void Copy(string source, string target);
        void Archive(string workingPath);
    }
}
