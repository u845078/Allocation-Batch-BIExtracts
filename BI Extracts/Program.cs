using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Footlocker.Logistics.Allocation.Models;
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

            //string workingPath;

            try
            {
                log.Log("************************************************************");
                //Loader loader = new Loader(log);
                //workingPath = loader.GetWorkingPath(configSettings.OutputFile);
                biExtract = serviceLocator.Locate<IBIExtract>(configSettings.BIExtractType);

                biExtract.Extract();
                biExtract.Copy(configSettings.WorkingFileName, configSettings.ExtractFileName);
                biExtract.Archive(configSettings.WorkingFileName);

                //loader.Extract(new BiExtractRequest(configSettings.BIExtractType), workingPath, new QuantumInstance(configSettings.InstanceID));
                //loader.Copy(workingPath, configSettings.OutputFile);
                //loader.Archive(workingPath);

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
