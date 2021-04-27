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
    public class FakeStoreBTSDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("ID");
            dt.Columns.Add("Division");
            dt.Columns.Add("Store");
            dt.Columns.Add("Name");
            dt.Columns.Add("Year");
            dt.Columns.Add("TY/LY");
            dt.Columns.Add("Count");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreateDTTM");
            dt.Columns.Add("TY");

            DataRow testRow = dt.NewRow();
            testRow["ID"] = "168";
            testRow["Division"] = "03";
            testRow["Store"] = "06001";
            testRow["Name"] = "Group 5";
            testRow["Year"] = "2011";
            testRow["TY/LY"] = "N/A";
            testRow["Count"] = "321";
            testRow["CreatedBy"] = "cbryant";
            testRow["CreateDTTM"] = "2014-09-11 11:04:40.787";
            testRow["TY"] = "2019";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    [TestClass]
    public class StoreBTSTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            StoreBTS rec = new StoreBTS
            {
                ID = 622,
                Division = "03",
                Store = "06001",
                Name = "Group 5",
                Year = 2018,
                TYLY = "LY",
                Count = 218,
                CreatedBy = "amorris2",
                CreateDate = Convert.ToDateTime("2018-05-29 15:23:51.733"),
                TY = 2019
            };

            Assert.AreEqual(622, rec.ID);
            Assert.AreEqual("03", rec.Division);
            Assert.AreEqual("Group 5", rec.Name);
            Assert.AreEqual("06001", rec.Store);
            Assert.AreEqual(2018, rec.Year);
            Assert.AreEqual("LY", rec.TYLY);
            Assert.AreEqual(218, rec.Count);
            Assert.AreEqual("amorris2", rec.CreatedBy);
            Assert.AreEqual("5/29/2018 3:23:51 PM", rec.CreateDateString);
            Assert.AreEqual(2019, rec.TY);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            StoreBTS rec = new StoreBTS
            {
                ID = 374,
                Division = "18",
                Store = "13950",
                Name = "July W4",
                Year = 2014,
                TYLY = "N/A",
                Count = 129,
                CreatedBy = "jlipker",
                CreateDate = Convert.ToDateTime("2014-09-15 09:55:40.733"),
                TY = 2020
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("374|18|13950|July W4|2014|N/A|129|jlipker|9/15/2014 9:55:40 AM|2020|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeStoreBTSDAO testDAO = new FakeStoreBTSDAO();
            IDataReader dr = testDAO.GetData("");
            StoreBTSFactory factory = new StoreBTSFactory();
            StoreBTS rec;

            while (dr.Read())
            {
                rec = factory.Create(dr);
                Assert.AreEqual(168, rec.ID);
                Assert.AreEqual("03", rec.Division);
                Assert.AreEqual("Group 5", rec.Name);
                Assert.AreEqual("06001", rec.Store);
                Assert.AreEqual(2011, rec.Year);
                Assert.AreEqual("N/A", rec.TYLY);
                Assert.AreEqual(321, rec.Count);
                Assert.AreEqual("cbryant", rec.CreatedBy);
                Assert.AreEqual("9/11/2014 11:04:40 AM", rec.CreateDateString);
                Assert.AreEqual(2019, rec.TY);
            }
        }
    }
}
