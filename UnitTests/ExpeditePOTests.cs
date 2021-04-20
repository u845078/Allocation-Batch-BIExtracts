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
    public class FakeExpeditePODAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("Division");
            dt.Columns.Add("PO");
            dt.Columns.Add("DeliveryDate");
            dt.Columns.Add("OverrideDate");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreateDTTM");

            DataRow testRow = dt.NewRow();
            testRow["Division"] = "03";
            testRow["PO"] = "7161137";
            testRow["DeliveryDate"] = "2021-01-18 00:00:00.000";
            testRow["OverrideDate"] = "2021-01-19 00:00:00.000";
            testRow["CreatedBy"] = "u488839 - system";
            testRow["CreateDTTM"] = "2019-05-02 17:21:52.077";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    /// <summary>
    /// Summary description for ExpeditePOTests
    /// </summary>
    [TestClass]
    public class ExpeditePOTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            ExpeditePO rec = new ExpeditePO
            {
                Division = "03",
                PO = "7161137",
                DeliveryDate = Convert.ToDateTime("2021-04-14 00:00:00.000"),
                OverrideDate = Convert.ToDateTime("2021-01-19 00:00:00.000"),
                CreatedBy = "u488839 - system",
                CreateDate = Convert.ToDateTime("2019-05-02 17:21:52.077")
            };

            Assert.AreEqual("03", rec.Division);
            Assert.AreEqual("7161137", rec.PO);
            Assert.AreEqual("4/14/2021 12:00:00 AM", rec.DeliveryDateString);
            Assert.AreEqual("1/19/2021 12:00:00 AM", rec.OverrideDateString);
            Assert.AreEqual("u488839 - system", rec.CreatedBy);
            Assert.AreEqual("5/2/2019 5:21:52 PM", rec.CreateDateString);

            rec.CreateDate = Convert.ToDateTime("2019-05-02 00:21:52.077");
            Assert.AreEqual("5/2/2019 12:21:52 AM", rec.CreateDateString);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            ExpeditePO rec = new ExpeditePO
            {
                Division = "03",
                PO = "7161137",
                DeliveryDate = Convert.ToDateTime("2021-04-14 00:00:00.000"),
                OverrideDate = Convert.ToDateTime("2021-01-19 00:00:00.000"),
                CreatedBy = "u488839 - system",
                CreateDate = Convert.ToDateTime("2019-05-02 17:21:52.077")
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("03|7161137|1/19/2021 12:00:00 AM|u488839 - system|5/2/2019 5:21:52 PM|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeExpeditePODAO testDAO = new FakeExpeditePODAO();
            IDataReader dr = testDAO.GetData("");
            ExpeditePOFactory factory = new ExpeditePOFactory();
            ExpeditePO rec;

            while (dr.Read())
            {
                rec = factory.Create(dr);
                Assert.AreEqual("03", rec.Division);
                Assert.AreEqual("7161137", rec.PO);
                Assert.AreEqual("1/18/2021 12:00:00 AM", rec.DeliveryDateString);
                Assert.AreEqual("1/19/2021 12:00:00 AM", rec.OverrideDateString);
                Assert.AreEqual("u488839 - system", rec.CreatedBy);
                Assert.AreEqual("5/2/2019 5:21:52 PM", rec.CreateDateString);
            }
        }

        // This was here to make sure the extract would work
        //[TestMethod]
        //public void ExtractTest()
        //{
        //    string[] parms = new string[4] { "logfile.txt", "ExpeditePos", "c:\\outbound\\allocation\\US\\Lockers\\na.lockers.OverridePOs.txt", "1" };

        //    ApplicationConfig appConfig = new ApplicationConfig(parms, null);
        //    FakeBIExtractDAO testDAO = new FakeBIExtractDAO();

        //    LogService log = new LogService(appConfig.LogFileName);

        //    ExpeditePOExtract extract = new ExpeditePOExtract(log, appConfig, testDAO);
        //    extract.Extract();
        //}
    }
}
