using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Footlocker.Common.Utilities;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Footlocker.Logistics.Allocation.BI_Extracts.DAO;
using Footlocker.Logistics.Allocation.BI_Extracts.Factories;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;
using Footlocker.Common.Utilities.File;
using System.Data;

namespace Footlocker.Logistics.Allocation.BI_Extracts.Extracts
{
    public abstract class BaseExtract
    {
        protected readonly LogService _log;
        protected readonly ApplicationConfig _appConfig;
        protected string _extractStoredProcedure;
        protected readonly IBIExtractDAO _extractDAO;
        protected IBIExtractFactory<BILayout> _factory;
        private IDataReader _extractData;
        int _extractCount;


        /// <summary>
        /// Verifies the working folder exists, if not, it will create it
        /// </summary>
        private void CheckWorkingPath()
        {
            _log.Log(string.Format("Verifying working folder {0}.", _appConfig.WorkingFolder));
            if (Directory.Exists(_appConfig.WorkingFolder))
            {
                _log.Log("Working folder exists.");
            }
            else
            {
                _log.Log("Creating working folder.");
                Directory.CreateDirectory(_appConfig.WorkingFolder);
            }
            
            _log.Log(string.Format("Working path: {0}.", _appConfig.WorkingFileName));
        }

        public void Extract()
        {
            CheckWorkingPath();
            _log.Log(string.Format("Processing {0}. Quantum Instance is {1}", _appConfig.BIExtractType, _appConfig.InstanceID));
            _extractData = _extractDAO.GetData(_extractStoredProcedure);

            using (StreamWriter writer = new StreamWriter(_appConfig.WorkingFileName))
            {
                while (_extractData.Read())
                {
                    BILayout item = _factory.Create(_extractData);
                    writer.WriteLine(item.GetRecordAsString());
                    
                    _extractCount++;
                    if ((_extractCount % _appConfig.LogCount) == 0)
                    {
                        _log.Log(string.Format("Processed {0} items.", _extractCount));
                        writer.Flush();
                    }
                }
                writer.Flush();
                writer.Close();
                _log.Log(string.Format("Processed {0} items for {1}.", _extractCount, _appConfig.BIExtractType));
            }
        }

        public void Archive(string workingPath)
        {
            _log.Log(string.Format("Archiving {0} to {1}.", workingPath, _appConfig.ArchiveFolder));
            FileService.ArchiveFile(workingPath, _appConfig.ArchiveFolder, true);

            _log.Log("Extract archived.");
            _log.Log(String.Format("Purging archived files over {0} days old.", _appConfig.ArchivePeriod));
            FileService.PurgeFolder(_appConfig.ArchiveFolder, _appConfig.ArchivePeriod);
            _log.Log("Files purged.");
        }

        public void Copy(string source, string target)
        {
            _log.Log(string.Format("Copying {0} to {1}.", source, target));
            File.Copy(source, target, true);
            _log.Log("File copied.");
        }

        protected BaseExtract(LogService log, ApplicationConfig appConfig, IBIExtractDAO bIExtractDAO)
        {
            _log = log;
            _appConfig = appConfig;
            _extractDAO = bIExtractDAO;
        }
    }
}
