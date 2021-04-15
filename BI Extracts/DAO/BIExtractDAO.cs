using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;

namespace Footlocker.Logistics.Allocation.BI_Extracts.DAO
{
    public class BIExtractDAO : IBIExtractDAO
    {
        readonly Database _database;
        readonly string _instanceID;

        public IDataReader GetData(string storedProcedure)
        {
            DbCommand SQLCommand;

            SQLCommand = _database.GetStoredProcCommand(storedProcedure);
            SQLCommand.CommandTimeout = 3600;
            _database.AddInParameter(SQLCommand, "@instanceID", DbType.Int32, Convert.ToInt32(_instanceID));

            IDataReader reader = _database.ExecuteReader(SQLCommand);
            return reader;
        }

        public BIExtractDAO(ApplicationConfig appConfig)
        {
            _database = appConfig.ApplicationDatabase;
            _instanceID = appConfig.InstanceID;
        }
    }
}
