using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Footlocker.Logistics.BI
{
    class Program
    {
        static int Main(string[] args)
        {
            //args[0] logfile
            //args[1] table to extract
            //args[2] output file

            //System.Threading.Thread.Sleep(10000);

            Footlocker.Common.Utilities.LogService log = new Common.Utilities.LogService(args[0].Replace(".log", DateTime.Now.ToString("-yyyy-MM-dd") + ".log"));

            try
            {
                Loader loader = new Loader(log);
                loader.Extract(args[1], args[2]);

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
