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
    public class FakeStoreSeasonalityDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("ID");
            dt.Columns.Add("Division");
            dt.Columns.Add("Name");
            dt.Columns.Add("Store");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreateDTTM");

            DataRow testRow = dt.NewRow();
            testRow["ID"] = "25";
            testRow["Division"] = "18";
            testRow["Name"] = "18:1";
            testRow["Store"] = "13950";
            testRow["CreatedBy"] = "Batch";
            testRow["CreateDTTM"] = "2013-11-07 10:26:24.237";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    [TestClass]
    public class StoreSeasonalityTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            StoreSeasonalty rec = new StoreSeasonalty
            {
                ID = 27,
                Division = "18",
                Name = "18:2",
                Store = "13962",
                CreatedBy = "Batch",
                CreateDate = Convert.ToDateTime("2013-11-07 10:26:26.343")
            };

            Assert.AreEqual(27, rec.ID);
            Assert.AreEqual("18", rec.Division);
            Assert.AreEqual("18:2", rec.Name);
            Assert.AreEqual("13962", rec.Store);
            Assert.AreEqual("Batch", rec.CreatedBy);
            Assert.AreEqual("11/7/2013 10:26:26 AM", rec.CreateDateString);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            StoreSeasonalty rec = new StoreSeasonalty
            {
                ID = 31,
                Division = "18",
                Name = "18:7",
                Store = "14038",
                CreatedBy = "Batch",
                CreateDate = Convert.ToDateTime("2013-11-07 10:26:31.343")
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("31|18|14038|18:7|Batch|11/7/2013 10:26:31 AM|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeStoreSeasonalityDAO testDAO = new FakeStoreSeasonalityDAO();
            IDataReader dr = testDAO.GetData("");
            StoreSeasonalityFactory factory = new StoreSeasonalityFactory();
            StoreSeasonalty rec;

            while (dr.Read())
            {
                rec = factory.Create(dr);
                Assert.AreEqual(25, rec.ID);
                Assert.AreEqual("18", rec.Division);
                Assert.AreEqual("18:1", rec.Name);
                Assert.AreEqual("13950", rec.Store);
                Assert.AreEqual("Batch", rec.CreatedBy);
                Assert.AreEqual("11/7/2013 10:26:24 AM", rec.CreateDateString);
            }
        }
    }
}
