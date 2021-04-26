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
    public class DirectToStoreConstraintExtract : BaseExtract, IBIExtract
    {
        readonly DTSConstraintFactory dtsConstraintFactory;

        public DirectToStoreConstraintExtract(LogService log, ApplicationConfig appConfig, IBIExtractDAO biExtractDAO)
            : base(log, appConfig, biExtractDAO)
        {
            _extractStoredProcedure = "dbo.getDirectToStoreConstraintsBIExtract";
            dtsConstraintFactory = new DTSConstraintFactory();
            _factory = dtsConstraintFactory;
        }
    }
}
