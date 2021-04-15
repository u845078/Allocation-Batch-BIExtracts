using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;

using Footlocker.Common.Utilities.File;
using Footlocker.Logistics.Allocation.Models;
using Footlocker.Logistics.Allocation.Services;

namespace Footlocker.Logistics.Allocation.BI_Extracts
{
    public class Loader
    {
        /// <summary>
        /// Gets the working folder.
        /// </summary>
        private static string WorkingFolder
        {
            get { return ConfigurationManager.AppSettings["WorkingFolder"]; }
        }

        /// <summary>
        /// Gets the archive folder.
        /// </summary>
        private static string ArchiveFolder
        {
            get { return ConfigurationManager.AppSettings["ArchiveFolder"]; }
        }

        /// <summary>
        /// Gets the archive period.
        /// </summary>
        private static int ArchivePeriod
        {
            get { return Convert.ToInt32(ConfigurationManager.AppSettings["ArchivePeriod"]); }
        }

        Footlocker.Common.Utilities.LogService _log;

        public Loader(Footlocker.Common.Utilities.LogService log)
        {
            _log = log;
        }

        public void Extract(BiExtractRequest extract, string outputpath, QuantumInstance instance)
        {
            BiExtractDAO.Extract(extract, outputpath, this._log, instance);
        }

        /// <summary>
        /// Get the working path for the extract file.
        /// </summary>
        /// <param name="extractPath">The extract path.</param>
        /// <returns>The working path for the extract path.</returns>
        public string GetWorkingPath(string extractPath)
        {
            string returnValue = String.Empty;
            string fileName = String.Empty;

            this._log.Log(String.Format("Verifying working folder {0}.", WorkingFolder));
            if (Directory.Exists(WorkingFolder))
            {
                this._log.Log("Working folder exists.");
            }
            else
            {
                this._log.Log("Creating working folder.");
                Directory.CreateDirectory(WorkingFolder);
            }
            this._log.Log("Getting working path.");
            fileName = Path.GetFileName(extractPath);
            returnValue = String.Concat(WorkingFolder, fileName);
            this._log.Log(String.Format("Working path: {0}.", returnValue));
            return returnValue;
        }

        /// <summary>
        /// Copy a source file to a target file.
        /// </summary>
        /// <param name="source">The source file.</param>
        /// <param name="target">The target file.</param>
        public void Copy(string source, string target)
        {
            this._log.Log(String.Format("Copying {0} to {1}.", source, target));
            File.Copy(source, target, true);
            this._log.Log("File copied.");
        }

        /// <summary>
        /// Archive the working file.
        /// </summary>
        /// <param name="workingPath">The path to the file to be archived.</param>
        public void Archive(string workingPath)
        {
            this._log.Log(String.Format("Archiving {0} to {1}.", workingPath, ArchiveFolder));
            FileService.ArchiveFile(workingPath, ArchiveFolder, true);
            this._log.Log("Extract archived.");
            this._log.Log(String.Format("Purging archived files over {0} days old.", ArchivePeriod));
            FileService.PurgeFolder(ArchiveFolder, ArchivePeriod);
            this._log.Log("Files purged.");
        }
    }
}
