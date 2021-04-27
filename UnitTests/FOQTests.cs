using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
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
    public class FakeFOQDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("pullid");
            dt.Columns.Add("SessionDate");
            dt.Columns.Add("RangeSessionId");
            dt.Columns.Add("RawQty");
            dt.Columns.Add("DCQty");
            dt.Columns.Add("Ratio");
            dt.Columns.Add("QtyAdjustment");
            dt.Columns.Add("FinalQty");
            dt.Columns.Add("WeekStartDate");
            dt.Columns.Add("ItemID");
            dt.Columns.Add("MerchantSku");
            dt.Columns.Add("Size");
            dt.Columns.Add("StoreDivision");
            dt.Columns.Add("Store");

            DataRow testRow = dt.NewRow();
            testRow["pullid"] = "7974";
            testRow["SessionDate"] = "2021-04-26 00:00:00.000";
            testRow["RangeSessionId"] = "476248";
            testRow["RawQty"] = "1";
            testRow["DCQty"] = "5";
            testRow["Ratio"] = "0.00";
            testRow["QtyAdjustment"] = "0";
            testRow["FinalQty"] = "0";
            testRow["WeekStartDate"] = "2021-05-09";
            testRow["ItemID"] = "5681413";
            testRow["MerchantSku"] = "03-53-00774-02";
            testRow["Size"] = "050";
            testRow["StoreDivision"] = "03";
            testRow["Store"] = "06611";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    [TestClass]
    public class FOQTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            FOQ rec = new FOQ
            {
                PullId = 7974,
                SessionDate = Convert.ToDateTime("2021-04-26 00:00:00.000"),
                RangeSessionId = 476254,
                RawQty = 1,
                DCQty = 79,
                Ratio = 0.01M,
                QtyAdjustment = 0,
                FinalQty = 1, 
                WeekStartDate = Convert.ToDateTime("2021-11-14"),
                ItemId = 5576958,
                MerchantSku = "03-53-00019-02",
                Size = "120",
                Division = "03",
                Store = "08807"
            };

            Assert.AreEqual(7974, rec.PullId);
            Assert.AreEqual("4/26/2021 12:00:00 AM", rec.SessionDateString);
            Assert.AreEqual(476254, rec.RangeSessionId);
            Assert.AreEqual(1, rec.RawQty);
            Assert.AreEqual(79, rec.DCQty);
            Assert.AreEqual("0.01", rec.RatioString);
            Assert.AreEqual(0, rec.QtyAdjustment);
            Assert.AreEqual(1, rec.FinalQty);
            Assert.AreEqual("11/14/2021 12:00:00 AM", rec.WeekStartDateString);
            Assert.AreEqual(5576958, rec.ItemId);
            Assert.AreEqual("03-53-00019-02", rec.MerchantSku);
            Assert.AreEqual("120", rec.Size);
            Assert.AreEqual("03", rec.Division);
            Assert.AreEqual("08807", rec.Store);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            FOQ rec = new FOQ
            {
                PullId = 7972,
                SessionDate = Convert.ToDateTime("2021-04-26 00:00:00.000"),
                RangeSessionId = 476254,
                RawQty = 0,
                DCQty = 24,
                Ratio = 0.04M,
                QtyAdjustment = 1,
                FinalQty = 1,
                WeekStartDate = Convert.ToDateTime("2021-05-30"),
                ItemId = 5376364,
                MerchantSku = "24-41-02082-04",
                Size = "115",
                Division = "24",
                Store = "94849"
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("7972|4/26/2021 12:00:00 AM|476254|0|24|0.04|1|1|5/30/2021 12:00:00 AM|5376364|24-41-02082-04|115|24|94849|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeFOQDAO testDAO = new FakeFOQDAO();
            IDataReader dr = testDAO.GetData("");
            FOQFactory factory = new FOQFactory();
            FOQ rec;

            while (dr.Read())
            {
                rec = factory.Create(dr);
                Assert.AreEqual(7974, rec.PullId);
                Assert.AreEqual("4/26/2021 12:00:00 AM", rec.SessionDateString);
                Assert.AreEqual(476248, rec.RangeSessionId);
                Assert.AreEqual(1, rec.RawQty);
                Assert.AreEqual(5, rec.DCQty);
                Assert.AreEqual("0.00", rec.RatioString);
                Assert.AreEqual(0, rec.QtyAdjustment);
                Assert.AreEqual(0, rec.FinalQty);
                Assert.AreEqual("5/9/2021 12:00:00 AM", rec.WeekStartDateString);
                Assert.AreEqual(5681413, rec.ItemId);
                Assert.AreEqual("03-53-00774-02", rec.MerchantSku);
                Assert.AreEqual("050", rec.Size);
                Assert.AreEqual("03", rec.Division);
                Assert.AreEqual("06611", rec.Store);
            }
        }
    }
}
