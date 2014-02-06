using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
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
                        item = new ExpeditePO();
                        item.Division = Convert.ToString(reader["Division"]);
                        item.PO = Convert.ToString(reader["PO"]);
                        item.DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]);
                        item.OverrideDate = Convert.ToDateTime(reader["OverrideDate"]);
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);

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
                        item = new RingFence();
                        item.ID = Convert.ToInt64(reader["ID"]);
                        item.Division = Convert.ToString(reader["Division"]);
                        item.Store = Convert.ToString(reader["Store"]);
                        item.Sku = Convert.ToString(reader["Sku"]);
                        item.Size = Convert.ToString(reader["Size"]);
                        item.Qty = Convert.ToInt32(reader["Qty"]);
                        item.StartDate = Convert.ToDateTime(reader["StartDate"]);
                        if ((reader["EndDate"].ToString() == "{}") || (reader["EndDate"].ToString() == ""))
                        {
                            item.EndDate = null;
                        }
                        else
                        {
                            item.EndDate = Convert.ToDateTime(reader["EndDate"]);
                        }
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        if ((reader["CreateDTTM"].ToString() == "{}") || (reader["CreateDTTM"].ToString() == ""))
                        {
                            item.CreateDate = null;
                        }
                        else
                        {
                            item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);
                        }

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
                        item = new RangePlan();
                        item.Id = Convert.ToInt64(reader["Id"]);
                        item.Description = Convert.ToString(reader["PlanDescription"]);
                        item.PlanType = Convert.ToString(reader["PlanType"]);
                        item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        if (reader["UpdateDTTM"].ToString() == "{}")
                        {
                            item.UpdateDate = Convert.ToDateTime(reader["UpdateDTTM"]);
                        }
                        else
                        {
                            item.UpdateDate = null;
                        }
                        item.UpdatedBy = Convert.ToString(reader["UpdatedBy"]);
                        item.Sku = Convert.ToString(reader["Sku"]);
                        if ((reader["StartDate"].ToString() == "{}") || (reader["StartDate"].ToString() == ""))
                        {
                            item.StartDate = null;
                        }
                        else
                        {
                            item.StartDate = Convert.ToDateTime(reader["StartDate"]);
                        }
                        if ((reader["EndDate"].ToString() == "{}") || (reader["EndDate"].ToString() == ""))
                        {
                            item.EndDate = null;
                        }
                        else
                        {
                            item.EndDate = Convert.ToDateTime(reader["EndDate"]);
                        }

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
                        item = new StoreRange();
                        item.ID = Convert.ToInt64(reader["ID"]);
                        item.Division = Convert.ToString(reader["Division"]);
                        item.Store = Convert.ToString(reader["Store"]);
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);
                        if ((reader["StartDate"].ToString() == "{}") || (reader["StartDate"].ToString() == ""))
                        {
                            item.StartDate = null;
                        }
                        else
                        {
                            item.StartDate = Convert.ToDateTime(reader["StartDate"]);
                        }
                        if ((reader["EndDate"].ToString() == "{}") || (reader["EndDate"].ToString() == ""))
                        {
                            item.EndDate = null;
                        }
                        else
                        {
                            item.EndDate = Convert.ToDateTime(reader["EndDate"]);
                        }
                        item.Size = Convert.ToString(reader["Size"]);
                        item.Min = Convert.ToString(reader["Min"]);
                        item.Max = Convert.ToString(reader["Max"]);
                        item.Days = Convert.ToString(reader["Days"]);
                        item.Range = Convert.ToString(reader["Range"]);
                        item.InitialDemand = Convert.ToString(reader["InitialDemand"]);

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
                        item = new Hold();
                        item.ID = Convert.ToInt64(reader["ID"]);
                        item.Division = Convert.ToString(reader["Division"]);
                        item.Store = Convert.ToString(reader["Store"]);
                        item.Level = Convert.ToString(reader["Level"]);
                        item.Value = Convert.ToString(reader["Value"]);
                        item.StartDate = Convert.ToDateTime(reader["StartDate"]);
                        if ((reader["EndDate"].ToString() == "{}") || (reader["EndDate"].ToString() == ""))
                        {
                            item.EndDate = null;
                        }
                        else
                        {
                            item.EndDate = Convert.ToDateTime(reader["EndDate"]);
                        }
                        item.ReserveInventory = Convert.ToInt16(reader["ReserveInventory"]);
                        item.Comments = Convert.ToString(reader["Comments"]);
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        if ((reader["CreateDTTM"].ToString() == "{}") || (reader["CreateDTTM"].ToString() == ""))
                        {
                            item.CreateDate = null;
                        }
                        else
                        {
                            item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);
                        }
                        item.Duration = Convert.ToString(reader["Duration"]);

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
                        item = new DirectToStoreSkuBIExtract();
                        item.Sku = Convert.ToString(reader["Sku"]);
                        item.Vendor = Convert.ToString(reader["Vendor"]);
                        item.StartDate = Convert.ToDateTime(reader["StartDate"]);
                        if ((reader["EndDate"].ToString() == "{}") || (reader["EndDate"].ToString() == ""))
                        {
                            item.EndDate = null;
                        }
                        else
                        {
                            item.EndDate = Convert.ToDateTime(reader["EndDate"]);
                        }
                        item.VendorPackQty = Convert.ToInt32(reader["VendorPackQty"]);
                        item.OrderSun = Convert.ToString(reader["OrderSun"]);
                        item.OrderMon = Convert.ToString(reader["OrderMon"]);
                        item.OrderTue = Convert.ToString(reader["OrderTue"]);
                        item.OrderWed = Convert.ToString(reader["OrderWed"]);
                        item.OrderThur = Convert.ToString(reader["OrderThur"]);
                        item.OrderFri = Convert.ToString(reader["OrderFri"]);
                        item.OrderSat = Convert.ToString(reader["OrderSat"]);
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        if ((reader["CreateDTTM"].ToString() == "{}") || (reader["CreateDTTM"].ToString() == ""))
                        {
                            item.CreateDate = null;
                        }
                        else
                        {
                            item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);
                        }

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
                        item = new DirectToStoreConstraint();
                        item.Sku = Convert.ToString(reader["Sku"]);
                        item.Size = Convert.ToString(reader["Size"]);
                        item.MaxQty = Convert.ToInt32(reader["MaxQty"]);
                        item.StartDate = Convert.ToDateTime(reader["StartDate"]);
                        if ((reader["EndDate"].ToString() == "{}") || (reader["EndDate"].ToString() == ""))
                        {
                            item.EndDate = null;
                        }
                        else
                        {
                            item.EndDate = Convert.ToDateTime(reader["EndDate"]);
                        }
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);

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
                        item = new StoreSeasonalityGroup();
                        item.ID = Convert.ToInt32(reader["ID"]);
                        item.Division = Convert.ToString(reader["Division"]);
                        item.Name = Convert.ToString(reader["Name"]);
                        item.Store = Convert.ToString(reader["Store"]);
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);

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
                        item = new RDQExtract();
                        item.ID = Convert.ToInt32(reader["ID"]);
                        item.Division = Convert.ToString(reader["Division"]);
                        item.Store = Convert.ToString(reader["ToStore"]);
                        item.DCID = Convert.ToInt32(reader["FromWarehouse"]);
                        item.PO = Convert.ToString(reader["PO"]);
                        item.Sku = Convert.ToString(reader["Sku"]);
                        item.Size = Convert.ToString(reader["Size"]);
                        item.Qty = Convert.ToInt32(reader["Qty"]);
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        if ((reader["CreateDTTM"].ToString() == "{}") || (reader["CreateDTTM"].ToString() == ""))
                        {
                            item.CreateDate = null;
                        }
                        else
                        {
                            item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);
                        }
                        item.Type = Convert.ToString(reader["Type"]);
                        item.DestinationType = Convert.ToString(reader["DestinationType"]);
                        item.Status = Convert.ToString(reader["Status"]);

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
                        item = new StoreBTSExtract();
                        item.ID = Convert.ToInt32(reader["ID"]);
                        item.Division = Convert.ToString(reader["Division"]);
                        item.Store = Convert.ToString(reader["Store"]);
                        item.Name = Convert.ToString(reader["Name"]);
                        item.Count = Convert.ToInt32(reader["Count"]);
                        item.Year = Convert.ToInt32(reader["Year"]);
                        item.TYLY = Convert.ToString(reader["TY/LY"]);
                        item.CreatedBy = Convert.ToString(reader["CreatedBy"]);
                        item.CreateDate = Convert.ToDateTime(reader["CreateDTTM"]);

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

        private bool IsColumnWithValue(IDataReader reader, string columnName)
        {
            return (ColumnExists(reader, columnName)
                && reader[columnName] != System.DBNull.Value
                && reader[columnName] != null);
        }

        private bool ColumnExists(IDataReader reader, string columnName)
        {
            return reader.GetSchemaTable().Rows.OfType<DataRow>().Select(r => r["ColumnName"]).Contains(columnName);
        }
    }
}
