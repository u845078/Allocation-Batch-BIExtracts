using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Configuration;
using System.IO;

namespace Footlocker.Logistics.Allocation.BI_Extracts
{
    public class ApplicationConfig
    {
        /// <summary>
        /// This is the file to log all output messages
        /// </summary>
        readonly public string LogFileName;

        /// <summary>
        /// This is the kind of BI extract that we're trying to perform. It drives the logic.
        /// </summary>
        readonly public string BIExtractType;

        /// <summary>
        /// This is the full output file and path to extract
        /// </summary>
        readonly public string OutputFile;

        /// <summary>
        /// The Instance ID that we should be logging the extract as
        /// </summary>
        readonly public string InstanceID;

        /// <summary>
        /// This is the database you will use for most usual functions
        /// </summary>
        readonly public Database ApplicationDatabase;

        /// <summary>
        /// The folder the extracts go to
        /// </summary>
        readonly public string WorkingFolder;

        /// <summary>
        /// The filename of the file being extracted
        /// </summary>
        readonly public string ExtractFileName;

        /// <summary>
        /// The file that will actually get written to
        /// </summary>
        readonly public string WorkingFileName;

        /// <summary>
        /// Interval between extract records for which to log
        /// </summary>
        readonly public int LogCount;

        /// <summary>
        /// Folder to put archives of extracts
        /// </summary>
        readonly public string ArchiveFolder;

        /// <summary>
        /// Number of files/days to keep
        /// </summary>
        readonly public int ArchivePeriod;

        public ApplicationConfig(string[] programParameters, Database appDatabase)
        {
            if (programParameters.Count() < 1)
                throw new ArgumentException("programParameters", "There needs to be at least four parameters for this program.");

            LogFileName = programParameters[0];
            BIExtractType = programParameters[1];
            OutputFile = programParameters[2];
            InstanceID = programParameters[3];

            ApplicationDatabase = appDatabase;
            ExtractFileName = Path.GetFileName(OutputFile);

            WorkingFolder = ConfigurationManager.AppSettings["WorkingFolder"].ToString();
            WorkingFileName = string.Concat(WorkingFolder, ExtractFileName);

            LogCount = Convert.ToInt32(ConfigurationManager.AppSettings["logcount"]);
            ArchiveFolder = ConfigurationManager.AppSettings["ArchiveFolder"].ToString();
            ArchivePeriod = Convert.ToInt32(ConfigurationManager.AppSettings["ArchivePeriod"]);
        }
    }
}
