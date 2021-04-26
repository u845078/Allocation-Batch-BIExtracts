using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.DAO;
using System.Data;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;
using Footlocker.Logistics.Allocation.BI_Extracts.Factories;

namespace UnitTests
{
    public class FakeHoldDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("ID");
            dt.Columns.Add("bisku");
            dt.Columns.Add("Division");
            dt.Columns.Add("Store");
            dt.Columns.Add("Level");
            dt.Columns.Add("Value");
            dt.Columns.Add("StartDate");
            dt.Columns.Add("EndDate");
            dt.Columns.Add("ReserveInventory");
            dt.Columns.Add("Comments");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreateDTTM");
            dt.Columns.Add("Duration");

            DataRow testRow = dt.NewRow();
            testRow["ID"] = "323175";
            testRow["bisku"] = "03260026800";
            testRow["Division"] = "03";
            testRow["Store"] = "07537";
            testRow["Level"] = "Dept";
            testRow["Value"] = "26";
            testRow["StartDate"] = "2019-08-08 00:00:00.000";
            testRow["EndDate"] = "2199-01-01 00:00:00.000";
            testRow["ReserveInventory"] = "Y";
            testRow["Comments"] = "(Upload) - WOMENS SHOPS";
            testRow["CreatedBy"] = "u078511";
            testRow["CreateDTTM"] = "2019-08-07 15:47:05.840";
            testRow["Duration"] = "Temporary";

            testRow = dt.NewRow();
            testRow["ID"] = "321671";
            testRow["bisku"] = "03421330204";
            testRow["Division"] = "03";
            testRow["Store"] = "07342";
            testRow["Level"] = "VendorDept";
            testRow["Value"] = "31870-42";
            testRow["StartDate"] = "2019-08-01 00:00:00.000";
            testRow["EndDate"] = "2199-01-01 00:00:00.000";
            testRow["ReserveInventory"] = "N";
            testRow["Comments"] = "(Upload) - Non go Forward (ASICS)";
            testRow["CreatedBy"] = "u739623";
            testRow["CreateDTTM"] = "2019-07-31 11:43:15.563";
            testRow["Duration"] = "Temporary";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    [TestClass]
    public class HoldTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            Hold rec = new Hold
            {
                ID = 413143,
                BISKU = "03260026800",
                Division = "03",
                Store = "08081",
                Level = "All",
                Value = "N/A",
                StartDate = Convert.ToDateTime("2020-10-10 00:00:00.000"),
                EndDate = Convert.ToDateTime("2199-01-01 00:00:00.000"),
                ReserveInventory = 'Y',
                Comments = "Cap Project - Feb 2021",
                Duration = "Temporary",
                CreatedBy = "u014304",
                CreateDate = Convert.ToDateTime("2020-10-09 08:02:58.650")
            };

            Assert.AreEqual(413143, rec.ID);
            Assert.AreEqual("03", rec.Division);
            Assert.AreEqual("08081", rec.Store);
            Assert.AreEqual("03260026800", rec.BISKU);
            Assert.AreEqual("All", rec.Level);
            Assert.AreEqual("N/A", rec.Value);
            Assert.AreEqual('Y', rec.ReserveInventory);
            Assert.AreEqual("Cap Project - Feb 2021", rec.Comments);
            Assert.AreEqual("Temporary", rec.Duration);
            Assert.AreEqual("10/10/2020 12:00:00 AM", rec.StartDateString);
            Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
            Assert.AreEqual("u014304", rec.CreatedBy);
            Assert.AreEqual("10/9/2020 8:02:58 AM", rec.CreateDateString);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            Hold rec = new Hold
            {
                ID = 177412,
                BISKU = "03734927000",
                Division = "03",
                Store = "07421",
                Level = "VendorDept",
                Value = "02270-73",
                StartDate = Convert.ToDateTime("2017-08-24 00:00:00.000"),
                EndDate = Convert.ToDateTime("2199-01-01 00:00:00.000"),
                ReserveInventory = 'N',
                Comments = "Puma Wbrook Hold",
                Duration = "Permanent",
                CreatedBy = "u370543",
                CreateDate = Convert.ToDateTime("2017-08-23 08:14:32.650")
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("177412|03|07421|VendorDept|02270-73|8/24/2017 12:00:00 AM|1/1/2199 12:00:00 AM|N|Permanent|Puma Wbrook Hold|u370543|8/23/2017 8:14:32 AM|03734927000|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeHoldDAO testDAO = new FakeHoldDAO();
            IDataReader dr = testDAO.GetData("");
            HoldFactory factory = new HoldFactory();
            Hold rec;
            int recNum = 1;

            while (dr.Read())
            {
                rec = factory.Create(dr);

                if (recNum == 2)
                {
                    Assert.AreEqual(323175, rec.ID);
                    Assert.AreEqual("03", rec.Division);
                    Assert.AreEqual("07537", rec.Store);
                    Assert.AreEqual("03260026800", rec.BISKU);
                    Assert.AreEqual("Dept", rec.Level);
                    Assert.AreEqual("26", rec.Value);
                    Assert.AreEqual('Y', rec.ReserveInventory);
                    Assert.AreEqual("(Upload) - WOMENS SHOPS", rec.Comments);
                    Assert.AreEqual("Temporary", rec.Duration);
                    Assert.AreEqual("8/8/2019 12:00:00 AM", rec.StartDateString);
                    Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
                    Assert.AreEqual("u078511", rec.CreatedBy);
                    Assert.AreEqual("8/7/2019 3:47:05 PM", rec.CreateDateString);
                }
                else if (recNum == 1)
                {
                    Assert.AreEqual(321671, rec.ID);
                    Assert.AreEqual("03", rec.Division);
                    Assert.AreEqual("07342", rec.Store);
                    Assert.AreEqual("03421330204", rec.BISKU);
                    Assert.AreEqual("VendorDept", rec.Level);
                    Assert.AreEqual("31870-42", rec.Value);
                    Assert.AreEqual('N', rec.ReserveInventory);
                    Assert.AreEqual("(Upload) - Non go Forward (ASICS)", rec.Comments);
                    Assert.AreEqual("Temporary", rec.Duration);
                    Assert.AreEqual("8/1/2019 12:00:00 AM", rec.StartDateString);
                    Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
                    Assert.AreEqual("u739623", rec.CreatedBy);
                    Assert.AreEqual("7/31/2019 11:43:15 AM", rec.CreateDateString);
                }

                recNum++;
            }
        }
    }
}
