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
    public class FakeDTSConstraintsDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("Sku");
            dt.Columns.Add("Size");
            dt.Columns.Add("MaxQty");
            dt.Columns.Add("StartDate");
            dt.Columns.Add("EndDate");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreateDTTM");
            dt.Columns.Add("VendorPackQty");

            DataRow testRow = dt.NewRow();
            testRow["Sku"] = "18410164904";
            testRow["Size"] = "075";
            testRow["MaxQty"] = "9999";
            testRow["StartDate"] = "2020-07-27 00:00:00.000";
            testRow["EndDate"] = "2199-01-01 00:00:00.000";
            testRow["CreatedBy"] = "u824635";
            testRow["CreateDTTM"] = "2021-01-28 09:01:53.823";
            testRow["VendorPackQty"] = "1";
            
            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }
    [TestClass]
    public class DTSConstraintTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            DTSConstraint rec = new DTSConstraint
            {
                Sku = "18410164904",
                Size = "040",
                MaxQty = 0,
                StartDate = Convert.ToDateTime("2020-07-27 00:00:00.000"),
                EndDate = Convert.ToDateTime("2199-01-01 00:00:00.000"),
                CreatedBy = "u488839",
                CreateDate = Convert.ToDateTime("2020-08-04 16:04:51.583"),
                VendorPackQty = 1
            };

            Assert.AreEqual("18410164904", rec.Sku);
            Assert.AreEqual("040", rec.Size);
            Assert.AreEqual(0, rec.MaxQty);
            Assert.AreEqual("7/27/2020 12:00:00 AM", rec.StartDateString);
            Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
            Assert.AreEqual("u488839", rec.CreatedBy);
            Assert.AreEqual("8/4/2020 4:04:51 PM", rec.CreateDateString);
            Assert.AreEqual(1, rec.VendorPackQty);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            DTSConstraint rec = new DTSConstraint
            {
                Sku = "18410164904",
                Size = "040",
                MaxQty = 0,
                StartDate = Convert.ToDateTime("2020-07-27 00:00:00.000"),
                EndDate = Convert.ToDateTime("2199-01-01 00:00:00.000"),
                CreatedBy = "u815604",
                CreateDate = Convert.ToDateTime("2020-08-04 16:04:51.583"),
                VendorPackQty = 1
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("18410164904|040|0|7/27/2020 12:00:00 AM|1/1/2199 12:00:00 AM|u815604|8/4/2020 4:04:51 PM|1|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeDTSConstraintsDAO testDAO = new FakeDTSConstraintsDAO();
            IDataReader dr = testDAO.GetData("");
            DTSConstraintFactory factory = new DTSConstraintFactory();
            DTSConstraint rec;

            while (dr.Read())
            {
                rec = factory.Create(dr);
                Assert.AreEqual("18410164904", rec.Sku);
                Assert.AreEqual("075", rec.Size);
                Assert.AreEqual(9999, rec.MaxQty);
                Assert.AreEqual("7/27/2020 12:00:00 AM", rec.StartDateString);
                Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
                Assert.AreEqual("u824635", rec.CreatedBy);
                Assert.AreEqual("1/28/2021 9:01:53 AM", rec.CreateDateString);
                Assert.AreEqual(1, rec.VendorPackQty);
            }
        }
    }
}
