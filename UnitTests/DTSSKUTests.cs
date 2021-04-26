using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using Footlocker.Logistics.Allocation.BI_Extracts.DAO;
using System.Data;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;
using Footlocker.Logistics.Allocation.BI_Extracts.Factories;
using Footlocker.Logistics.Allocation.BI_Extracts.Extracts;
using Footlocker.Logistics.Allocation.BI_Extracts;
using Footlocker.Common.Utilities;

namespace UnitTests
{
    public class FakeDTSSKUDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("Sku");
            dt.Columns.Add("Vendor");
            dt.Columns.Add("StartDate");
            dt.Columns.Add("EndDate");
            dt.Columns.Add("VendorPackQty");
            dt.Columns.Add("OrderSun");
            dt.Columns.Add("OrderMon");
            dt.Columns.Add("OrderTue");
            dt.Columns.Add("OrderWed");
            dt.Columns.Add("OrderThur");
            dt.Columns.Add("OrderFri");
            dt.Columns.Add("OrderSat");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreateDTTM");

            DataRow testRow = dt.NewRow();
            testRow["Sku"] = "03441605704";
            testRow["Vendor"] = "35990";
            testRow["StartDate"] = "2018-04-01 00:00:00.000";
            testRow["EndDate"] = "2199-01-01 00:00:00.000";
            testRow["VendorPackQty"] = "1";
            testRow["OrderSun"] = "N";
            testRow["OrderMon"] = "N";
            testRow["OrderTue"] = "N";
            testRow["OrderWed"] = "Y";
            testRow["OrderThur"] = "N";
            testRow["OrderFri"] = "N";
            testRow["OrderSat"] = "N";
            testRow["CreatedBy"] = "u488839";
            testRow["CreateDTTM"] = "2020-06-25 09:09:39.330";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    [TestClass]
    public class DTSSKUTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            DTSSKU rec = new DTSSKU
            {
                Sku = "03411010102",
                Vendor = "37570",
                StartDate = Convert.ToDateTime("2014-11-01 00:00:00.000"),
                EndDate = Convert.ToDateTime("2021-01-19 00:00:00.000"),
                VendorPackQty = 1,
                OrderSun = "N",
                OrderMon = "N",
                OrderTue = "N",
                OrderWed = "N",
                OrderThur = "N",
                OrderFri = "N",
                OrderSat = "N",
                CreatedBy = "u488839",
                CreateDate = Convert.ToDateTime("2020-08-04 16:04:51.583")
            };

            Assert.AreEqual("03411010102", rec.Sku);
            Assert.AreEqual("37570", rec.Vendor);
            Assert.AreEqual("11/1/2014 12:00:00 AM", rec.StartDateString);
            Assert.AreEqual("1/19/2021 12:00:00 AM", rec.EndDateString);
            Assert.AreEqual(1, rec.VendorPackQty);
            Assert.AreEqual("N", rec.OrderSun);
            Assert.AreEqual("N", rec.OrderMon);
            Assert.AreEqual("N", rec.OrderTue);
            Assert.AreEqual("N", rec.OrderWed);
            Assert.AreEqual("N", rec.OrderThur);
            Assert.AreEqual("N", rec.OrderFri);
            Assert.AreEqual("N", rec.OrderSat);
            Assert.AreEqual("u488839", rec.CreatedBy);
            Assert.AreEqual("8/4/2020 4:04:51 PM", rec.CreateDateString);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            DTSSKU rec = new DTSSKU
            {
                Sku = "18410335704",
                Vendor = "37310",
                StartDate = Convert.ToDateTime("2021-01-26 00:00:00.000"),
                EndDate = Convert.ToDateTime("2199-01-01 00:00:00.000"),
                VendorPackQty = 1,
                OrderSun = "Y",
                OrderMon = "N",
                OrderTue = "N",
                OrderWed = "N",
                OrderThur = "N",
                OrderFri = "N",
                OrderSat = "N",
                CreatedBy = "u824635",
                CreateDate = Convert.ToDateTime("2021-01-26 14:50:39.583")
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("18410335704|37310|1/26/2021 12:00:00 AM|1/1/2199 12:00:00 AM|1|Y|N|N|N|N|N|N|u824635|1/26/2021 2:50:39 PM|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeDTSSKUDAO testDAO = new FakeDTSSKUDAO();
            IDataReader dr = testDAO.GetData("");
            DTSSKUFactory factory = new DTSSKUFactory();
            DTSSKU rec;

            while (dr.Read())
            {
                rec = factory.Create(dr);
                Assert.AreEqual("03441605704", rec.Sku);
                Assert.AreEqual("35990", rec.Vendor);
                Assert.AreEqual("4/1/2018 12:00:00 AM", rec.StartDateString);
                Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
                Assert.AreEqual(1, rec.VendorPackQty);
                Assert.AreEqual("N", rec.OrderSun);
                Assert.AreEqual("N", rec.OrderMon);
                Assert.AreEqual("N", rec.OrderTue);
                Assert.AreEqual("Y", rec.OrderWed);
                Assert.AreEqual("N", rec.OrderThur);
                Assert.AreEqual("N", rec.OrderFri);
                Assert.AreEqual("N", rec.OrderSat);
                Assert.AreEqual("u488839", rec.CreatedBy);
                Assert.AreEqual("6/25/2020 9:09:39 AM", rec.CreateDateString);
            }
        }
    }
}
