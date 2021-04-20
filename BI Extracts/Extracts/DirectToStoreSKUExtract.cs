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
    public class DirectToStoreSKUExtract : BaseExtract, IBIExtract
    {
        readonly ExpeditePOFactory dtsSKUFactory;

        public DirectToStoreSKUExtract(LogService log, ApplicationConfig appConfig, IBIExtractDAO biExtractDAO)
            : base(log, appConfig, biExtractDAO)
        {
            _extractStoredProcedure = "dbo.getDirectToStoreSkusBIExtract";
            dtsSKUFactory = new ExpeditePOFactory();
            _factory = dtsSKUFactory;
        }
    }
}
