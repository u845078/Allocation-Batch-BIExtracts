using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

using Microsoft.Practices.EnterpriseLibrary.Data;

using Footlocker.Logistics.Allocation.Factories;
using Footlocker.Logistics.Allocation.Models;

namespace Footlocker.Logistics.BI
{
    public class Loader
    {
        Footlocker.Common.Utilities.LogService _log;

        public Loader(Footlocker.Common.Utilities.LogService log)
        {
            _log = log;
        }

        public void Extract(string extract, string outputpath)
        {
            _log.Log("Processing " + extract + ".");
            int count = 0;
            DbCommand SQLCommand = null;
            IDataReader reader = null;
            Database _database = Footlocker.Common.DatabaseService.GetSqlDatabase("AllocationContext");
            SQLCommand = _database.GetStoredProcCommand("dbo.get" + extract + "BIExtract");
            reader = _database.ExecuteReader(SQLCommand);

            if (extract == "ExpeditePOs")
            {
                ExpeditePO item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = ExpeditePOFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }

                    }
                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "RingFences")
            {
                RingFence item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = RingFenceFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }
                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "RangePlans")
            {
                RangePlan item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = RangePlanFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }

                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "StoreRanges")
            {
                StoreRange item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = StoreRangeFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }

                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "Holds")
            {
                Hold item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = HoldFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }
                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "DirectToStoreSkus")
            {
                DirectToStoreSkuBIExtract item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = DirectToStoreSkuBIExtractFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }
                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "DirectToStoreConstraints")
            {
                DirectToStoreConstraint item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = DirectToStoreConstraintFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }
                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "StoreSeasonality")
            {
                StoreSeasonalityGroup item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = StoreSeasonalityGroupFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }
                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "RDQs")
            {
                RDQExtract item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = RDQExtractFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }
                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }

            if (extract == "StoreBTS")
            {
                StoreBTSExtract item = null;

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputpath))
                {
                    while (reader.Read())
                    {
                        item = StoreBTSExtractFactory.Create(reader);

                        writer.WriteLine(item.ToString('|'));
                        count++;
                        if ((count % Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["logcount"])) == 0)
                        {
                            _log.Log("Processed " + count + " items.");
                            writer.Flush();
                        }
                    }
                    writer.Flush();
                    writer.Close();

                    _log.Log("Finished Processing " + count + " items for " + extract + ".");
                }
            }
        }
    }
}
