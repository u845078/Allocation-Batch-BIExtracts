using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Common.Utilities;
using Footlocker.Logistics.Allocation.BI_Extracts.DAO;
using Footlocker.Logistics.Allocation.BI_Extracts.Factories;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Extracts
{
    public class StoreRangeExtract : BaseExtract, IBIExtract
    {
        readonly StoreRangeFactory storeRangeFactory;

        public StoreRangeExtract(LogService log, ApplicationConfig appConfig, IBIExtractDAO biExtractDAO)
            : base(log, appConfig, biExtractDAO)
        {
            _extractStoredProcedure = "dbo.getStoreRangesBIExtract";
            storeRangeFactory = new StoreRangeFactory();
            _factory = storeRangeFactory;
        }
    }
}
