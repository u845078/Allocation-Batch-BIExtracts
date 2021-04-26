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
    public class StoreSeasonalityExtract : BaseExtract, IBIExtract
    {
        readonly StoreSeasonalityFactory storeSeasonalityFactory;

        public StoreSeasonalityExtract(LogService log, ApplicationConfig appConfig, IBIExtractDAO biExtractDAO)
            : base(log, appConfig, biExtractDAO)
        {
            _extractStoredProcedure = "dbo.getStoreSeasonalityBIExtract";
            storeSeasonalityFactory = new StoreSeasonalityFactory();
            _factory = storeSeasonalityFactory;
        }
    }
}
