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
    public class RingFenceExtract : BaseExtract, IBIExtract
    {
        readonly RingFenceFactory ringFenceFactory;

        public RingFenceExtract(LogService log, ApplicationConfig appConfig, IBIExtractDAO biExtractDAO)
            : base(log, appConfig, biExtractDAO)
        {
            _extractStoredProcedure = "dbo.getRingFencesBIExtract";
            ringFenceFactory = new RingFenceFactory();
            _factory = ringFenceFactory;
        }
    }
}
