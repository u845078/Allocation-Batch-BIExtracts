using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Footlocker.Common.Utilities;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Footlocker.Logistics.Allocation.BI_Extracts.DAO;
using Footlocker.Logistics.Allocation.BI_Extracts.Extracts;

namespace Footlocker.Logistics.Allocation.BI_Extracts
{
    public class Program
    {
        //args[0] logfile
        //args[1] BI Extract
        //args[2] output file
        //args[3] instance
        static int Main(string[] args)
        {
            DatabaseProviderFactory dbFactory = new DatabaseProviderFactory();
            ApplicationConfig configSettings = new ApplicationConfig(args, dbFactory.Create("AllocationContext"));
            IBIExtract biExtract;

            LogService log = new LogService(configSettings.LogFileName.Replace(".log", DateTime.Now.ToString("-yyyy-MM-dd") + ".log"));
            ServiceLocator serviceLocator = new ServiceLocator();

            BIExtractDAO biExtractDAO = new BIExtractDAO(configSettings);

            serviceLocator.Register("ExpeditePos", new ExpeditePOExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("RingFences", new RingFenceExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("StoreRanges", new StoreRangeExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("Holds", new HoldExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("DirectToStoreSkus", new DirectToStoreSKUExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("DirectToStoreConstraints", new DirectToStoreConstraintExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("StoreSeasonality", new StoreSeasonalityExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("Rdqs", new RDQExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("StoreBts", new StoreBTSExtract(log, configSettings, biExtractDAO));
            serviceLocator.Register("Foqs", new FOQExtract(log, configSettings, biExtractDAO));

            try
            {
                log.Log("************************************************************");

                biExtract = serviceLocator.Locate<IBIExtract>(configSettings.BIExtractType);

                biExtract.Extract();
                biExtract.Copy(configSettings.WorkingFileName, configSettings.OutputFile);
                biExtract.Archive(configSettings.WorkingFileName);

                return 0;
            }
            catch (Exception ex)
            {
                log.Log("Error creating extract", Common.Alert.AlertType.Error);
                log.Log(ex);
                log.Log(ex.StackTrace, Common.Alert.AlertType.Error);
                return 1001;
            }
        }
    }
}
