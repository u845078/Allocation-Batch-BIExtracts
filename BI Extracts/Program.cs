using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Footlocker.Logistics.Allocation.Models;

namespace Footlocker.Logistics.BI
{
    class Program
    {
        static int Main(string[] args)
        {
            //args[0] logfile
            //args[1] table to extract
            //args[2] output file
            //args[3] instance

            //System.Threading.Thread.Sleep(10000);

            Footlocker.Common.Utilities.LogService log = new Common.Utilities.LogService(args[0].Replace(".log", DateTime.Now.ToString("-yyyy-MM-dd") + ".log"));
            string workingPath = String.Empty;

            try
            {
                log.Log("************************************************************");
                Loader loader = new Loader(log);
                workingPath = loader.GetWorkingPath(args[2]);
                loader.Extract(new BiExtractRequest(args[1]), workingPath, new QuantumInstance(args[3]));
                loader.Copy(workingPath, args[2]);
                loader.Archive(workingPath);

                return 0;
            }
            catch (Exception ex)
            {
                Exception exp = ex;
                bool processing = true;

                do
                {
                    Console.WriteLine(exp.Message);
                    if ((exp = ex.InnerException) == null)
                    {
                        processing = false;
                    }
                }
                while (processing);
                Console.WriteLine(ex.StackTrace);
                log.Log("Error creating extract", Common.Alert.AlertType.Error);
                log.Log(ex);
                log.Log(ex.StackTrace, Common.Alert.AlertType.Error);
                return 1001;
            }
        }
    }
}
