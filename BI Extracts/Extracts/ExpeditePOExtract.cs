using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Common.Utilities;
using Footlocker.Logistics.Allocation.BI_Extracts.DAO;
using Footlocker.Logistics.Allocation.BI_Extracts.Factories;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Extracts
{
    public class ExpeditePOExtract : BaseExtract, IBIExtract
    {
        readonly ExpeditePOFactory expeditePOFactory;

        public ExpeditePOExtract(LogService log, ApplicationConfig appConfig, IBIExtractDAO biExtractDAO) 
            : base(log, appConfig, biExtractDAO)
        {
            _extractStoredProcedure = "dbo.getExpeditePOsBIExtract";
            expeditePOFactory = new ExpeditePOFactory();
            _factory = (IBIExtractFactory<BILayout>)expeditePOFactory;
        }
    }
}
