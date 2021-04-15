using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Factories
{
    public interface IBIExtractFactory<out T> where T : BILayout
    {
        /// <summary>
        /// Create a new business intelligence extract.
        /// </summary>
        /// <param name="reader">The data reader containing the business intelligence extract's properties.</param>
        /// <returns>The new business intelligence extract.</returns>
        T Create(IDataReader reader);
    }
}
