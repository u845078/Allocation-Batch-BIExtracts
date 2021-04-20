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
    public class FakeStoreRangeDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("ID");
            dt.Columns.Add("Division");
            dt.Columns.Add("Store");
            dt.Columns.Add("Sku");
            dt.Columns.Add("CreateDTTM");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("StartDate");
            dt.Columns.Add("EndDate");
            dt.Columns.Add("Size");
            dt.Columns.Add("Min");
            dt.Columns.Add("Max");
            dt.Columns.Add("Days");
            dt.Columns.Add("Range");
            dt.Columns.Add("initialDemand");
            dt.Columns.Add("FirstReceiptDate");
            dt.Columns.Add("DeliveryGroupName");
            dt.Columns.Add("Launch");
            dt.Columns.Add("LaunchDate");
            dt.Columns.Add("PlanDescription");
            dt.Columns.Add("PlanType");
            dt.Columns.Add("DeliveryGroupStartDate");
            dt.Columns.Add("DeliveryGroupEndDate");
            dt.Columns.Add("RangePlanStoreCount");
            dt.Columns.Add("DeliveryGroupStoreCount");

            DataRow testRow = dt.NewRow();
            testRow["ID"] = "441852";
            testRow["Division"] = "24";
            testRow["Store"] = "94749";
            testRow["Sku"] = "24648550804";
            testRow["CreateDTTM"] = "2020-10-28 19:39:46.743";
            testRow["CreatedBy"] = "group add (p)";
            testRow["StartDate"] = "2020-10-21 00:00:00.000";
            testRow["EndDate"] = "2021-01-19 00:00:00.000";
            testRow["Size"] = "020";
            testRow["Min"] = "2";
            testRow["Max"] = DBNull.Value;
            testRow["Days"] = "0";
            testRow["Range"] = "Y";
            testRow["initialDemand"] = DBNull.Value;
            testRow["FirstReceiptDate"] = "2020-10-10 00:00:00.000";
            testRow["DeliveryGroupName"] = "Delivery Group 1";
            testRow["Launch"] = "0";
            testRow["LaunchDate"] = DBNull.Value;
            testRow["PlanDescription"] = "'+AD HCOURT PS WHT/BLK-GOLD";
            testRow["PlanType"] = "ALR";
            testRow["DeliveryGroupStartDate"] = "2020-10-19 00:00:00.000";
            testRow["DeliveryGroupEndDate"] = "2021-01-17 00:00:00.000";
            testRow["RangePlanStoreCount"] = "80";
            testRow["DeliveryGroupStoreCount"] = "80";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    [TestClass]
    public class StoreRangeTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            StoreRange rec = new StoreRange
            {
                ID = 469802,
                Division = "24",
                Store = "84805",
                Sku = "24935743000",
                CreatedBy = "group add (p)",
                CreateDate = Convert.ToDateTime("2021-04-18 23:57:06.393"),
                StartDate = Convert.ToDateTime("2021-05-08 00:00:00.000"),
                EndDate = Convert.ToDateTime("2021-08-06 00:00:00.000"),
                Size = "990",
                Min = DBNull.Value.ToString(),
                Max = DBNull.Value.ToString(),
                Days = "0",
                Range = "Y",
                InitialDemand = DBNull.Value.ToString(),
                FirstReceiptDate = new DateTime?(Convert.ToDateTime("2021-04-24 00:00:00.000")),
                DeliveryGroupName = "Delivery Group 1",
                Launch = false,
                LaunchDate = new DateTime?(),
                StoreCount = 36,
                DeliveryGroupStoreCount = 35,
                Description = DBNull.Value.ToString(),
                PlanType = "ALR",
                DeliveryGroupStartDate = new DateTime?(Convert.ToDateTime("2021-05-03 00:00:00.000")),
                DeliveryGroupEndDate = new DateTime?(Convert.ToDateTime("2021-08-01 00:00:00.000"))
            };

            Assert.AreEqual(469802, rec.ID);
            Assert.AreEqual("24", rec.Division);
            Assert.AreEqual("84805", rec.Store);
            Assert.AreEqual("24935743000", rec.Sku);
            Assert.AreEqual("group add (p)", rec.CreatedBy);
            Assert.AreEqual("4/18/2021 11:57:06 PM", rec.CreateDateString);
            Assert.AreEqual("5/8/2021 12:00:00 AM", rec.StartDateString);
            Assert.AreEqual("8/6/2021 12:00:00 AM", rec.EndDateString);
            Assert.AreEqual("990", rec.Size);
            Assert.AreEqual("", rec.Min);
            Assert.AreEqual("", rec.Max);
            Assert.AreEqual("0", rec.Days);
            Assert.AreEqual("Y", rec.Range);
            Assert.AreEqual("", rec.InitialDemand);
            Assert.AreEqual("4/24/2021 12:00:00 AM", rec.FirstReceiptDateString);
            Assert.AreEqual("Delivery Group 1", rec.DeliveryGroupName);
            Assert.AreEqual(false, rec.Launch);
            Assert.AreEqual("", rec.LaunchDateString);
            Assert.AreEqual(36, rec.StoreCount);
            Assert.AreEqual(35, rec.DeliveryGroupStoreCount);
            Assert.AreEqual("", rec.Description);
            Assert.AreEqual("ALR", rec.PlanType);
            Assert.AreEqual("5/3/2021 12:00:00 AM", rec.DeliveryGroupStartDateString);
            Assert.AreEqual("8/1/2021 12:00:00 AM", rec.DeliveryGroupEndDateString);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            StoreRange rec = new StoreRange
            {
                ID = 282333,
                Division = "28",
                Store = "94407",
                Sku = "28925002500",
                Size = "990",
                Min = "24",
                Max = DBNull.Value.ToString(),
                Days = "0",
                InitialDemand = DBNull.Value.ToString(),
                Range = "Y",
                StartDate = Convert.ToDateTime("2018-04-15 00:00:00.000"),
                EndDate = Convert.ToDateTime("2022-01-02 00:00:00.000"),
                CreatedBy = "allocprodbatch",
                CreateDate = Convert.ToDateTime("2018-04-16 10:22:53.393"),
                FirstReceiptDate = new DateTime?(Convert.ToDateTime("2018-04-05 00:00:00.000")),
                DeliveryGroupName = "B&M",
                Launch = false,
                LaunchDate = new DateTime?(),
                Description = "$FL 3PK F'LET 7-11 BLK",
                PlanType = "Both",
                DeliveryGroupStartDate = new DateTime?(Convert.ToDateTime("2018-04-14 00:00:00.000")),
                DeliveryGroupEndDate = new DateTime?(Convert.ToDateTime("2022-01-01 00:00:00.000")),
                StoreCount = 12,
                DeliveryGroupStoreCount = 12
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("282333|28|94407|28925002500|990|24||0||Y|4/15/2018 12:00:00 AM|1/2/2022 12:00:00 AM|allocprodbatch|4/16/2018 10:22:53 AM|4/5/2018 12:00:00 AM|B&M|False||$FL 3PK F'LET 7-11 BLK|Both|4/14/2018 12:00:00 AM|1/1/2022 12:00:00 AM|12|12|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeStoreRangeDAO testDAO = new FakeStoreRangeDAO();
            IDataReader dr = testDAO.GetData("");
            StoreRangeFactory factory = new StoreRangeFactory();
            StoreRange rec;

            while (dr.Read())
            {
                rec = factory.Create(dr);

                Assert.AreEqual(441852, rec.ID);
                Assert.AreEqual("24", rec.Division);
                Assert.AreEqual("94749", rec.Store);
                Assert.AreEqual("24648550804", rec.Sku);
                Assert.AreEqual("group add (p)", rec.CreatedBy);
                Assert.AreEqual("10/28/2020 7:39:46 PM", rec.CreateDateString);
                Assert.AreEqual("10/21/2020 12:00:00 AM", rec.StartDateString);
                Assert.AreEqual("1/19/2021 12:00:00 AM", rec.EndDateString);
                Assert.AreEqual("020", rec.Size);
                Assert.AreEqual("2", rec.Min);
                Assert.AreEqual("", rec.Max);
                Assert.AreEqual("0", rec.Days);
                Assert.AreEqual("Y", rec.Range);
                Assert.AreEqual("", rec.InitialDemand);
                Assert.AreEqual("10/10/2020 12:00:00 AM", rec.FirstReceiptDateString);
                Assert.AreEqual("Delivery Group 1", rec.DeliveryGroupName);
                Assert.AreEqual(false, rec.Launch);
                Assert.AreEqual("", rec.LaunchDateString);
                Assert.AreEqual(80, rec.StoreCount);
                Assert.AreEqual(80, rec.DeliveryGroupStoreCount);
                Assert.AreEqual("'+AD HCOURT PS WHT/BLK-GOLD", rec.Description);
                Assert.AreEqual("ALR", rec.PlanType);
                Assert.AreEqual("10/19/2020 12:00:00 AM", rec.DeliveryGroupStartDateString);
                Assert.AreEqual("1/17/2021 12:00:00 AM", rec.DeliveryGroupEndDateString);
            }
        }
    }
}
