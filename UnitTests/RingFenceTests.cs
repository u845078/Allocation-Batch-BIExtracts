using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Footlocker.Logistics.Allocation.BI_Extracts.DAO;
using System.Data;
using Footlocker.Logistics.Allocation.BI_Extracts.Models;
using Footlocker.Logistics.Allocation.BI_Extracts.Factories;

namespace UnitTests
{
    public class FakeRingFenceDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("ID");
            dt.Columns.Add("Division");
            dt.Columns.Add("Store");
            dt.Columns.Add("Sku");
            dt.Columns.Add("Qty");
            dt.Columns.Add("Size");
            dt.Columns.Add("BinQty");
            dt.Columns.Add("CaseQty");
            dt.Columns.Add("PO");
            dt.Columns.Add("MFCode");
            dt.Columns.Add("StartDate");
            dt.Columns.Add("EndDate");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreateDTTM");

            DataRow testRow = dt.NewRow();
            testRow["ID"] = "1004594";
            testRow["Division"] = "16";
            testRow["Store"] = "46815";
            testRow["Sku"] = "16958706100";
            testRow["Qty"] = "5";
            testRow["Size"] = "990";
            testRow["BinQty"] = "0";
            testRow["CaseQty"] = "60";
            testRow["PO"] = "";
            testRow["MFCode"] = "08";
            testRow["StartDate"] = "2018-02-06 00:00:00.000";
            testRow["EndDate"] = "2199-01-01 00:00:00.000";
            testRow["CreatedBy"] = "u706695";
            testRow["CreateDTTM"] = "2020-10-29 18:36:33.233";

            testRow = dt.NewRow();
            testRow["ID"] = "1004674";
            testRow["Division"] = "16";
            testRow["Store"] = DBNull.Value;
            testRow["Sku"] = "16958707600";
            testRow["Qty"] = "5";
            testRow["Size"] = "990";
            testRow["BinQty"] = "0";
            testRow["CaseQty"] = "120";
            testRow["PO"] = "";
            testRow["MFCode"] = "08";
            testRow["StartDate"] = "2018-02-06 00:00:00.000";
            testRow["EndDate"] = "2199-01-01 00:00:00.000";
            testRow["CreatedBy"] = "u403258";
            testRow["CreateDTTM"] = "2018-02-07 14:21:13.177";

            testRow = dt.NewRow();
            testRow["ID"] = "2920876";
            testRow["Division"] = "16";
            testRow["Store"] = "46699";
            testRow["Sku"] = "16640025604";
            testRow["Qty"] = "18";
            testRow["Size"] = "020";
            testRow["BinQty"] = "18";
            testRow["CaseQty"] = "0";
            testRow["PO"] = "7374968";
            testRow["MFCode"] = "08";
            testRow["StartDate"] = "2021-03-15 00:00:00.000";
            testRow["EndDate"] = "2199-01-01 00:00:00.000";
            testRow["CreatedBy"] = "u370543";
            testRow["CreateDTTM"] = "2021-03-16 13:56:19.540";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    [TestClass]
    public class RingFenceTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            RingFence rec = new RingFence
            {
                ID = 2920890,
                Division = "03",
                Store = "08784",
                Sku = "03520018702",
                Size = "085",
                PO = "",
                MFCode = "08",
                Qty = 2,
                BinQty = 0, 
                CaseQty = 4,
                StartDate = Convert.ToDateTime("2021-03-15 00:00:00.000"),
                EndDate = Convert.ToDateTime("2199-01-01 00:00:00.000"),
                CreatedBy = "u742499",
                CreateDate = Convert.ToDateTime("2021-03-16 14:11:45.090")
            };

            Assert.AreEqual(2920890, rec.ID);
            Assert.AreEqual("03", rec.Division);
            Assert.AreEqual("08784", rec.Store);
            Assert.AreEqual("03520018702", rec.Sku);
            Assert.AreEqual("085", rec.Size);
            Assert.AreEqual("", rec.PO);
            Assert.AreEqual("08", rec.MFCode);
            Assert.AreEqual(2, rec.Qty);
            Assert.AreEqual(0, rec.BinQty);
            Assert.AreEqual(4, rec.CaseQty);
            Assert.AreEqual("3/15/2021 12:00:00 AM", rec.StartDateString);
            Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
            Assert.AreEqual("u742499", rec.CreatedBy);
            Assert.AreEqual("3/16/2021 2:11:45 PM", rec.CreateDateString);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            RingFence rec = new RingFence
            {
                ID = 2920890,
                Division = "03",
                Store = "08784",
                Sku = "03520018702",
                Size = "085",
                PO = "",
                MFCode = "08",
                Qty = 2,
                BinQty = 0,
                CaseQty = 4,
                StartDate = Convert.ToDateTime("2021-03-15 00:00:00.000"),
                EndDate = Convert.ToDateTime("2199-01-01 00:00:00.000"),
                CreatedBy = "u742499",
                CreateDate = Convert.ToDateTime("2021-03-16 14:11:45.090")
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("2920890|03|08784|03520018702|085||08|0|4|3/15/2021 12:00:00 AM|1/1/2199 12:00:00 AM|u742499|3/16/2021 2:11:45 PM|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeRingFenceDAO testDAO = new FakeRingFenceDAO();
            IDataReader dr = testDAO.GetData("");
            RingFenceFactory factory = new RingFenceFactory();
            RingFence rec;
            int recNum = 1;

            while (dr.Read())
            {
                rec = factory.Create(dr);

                if (recNum == 3)
                {
                    Assert.AreEqual(1004594, rec.ID);
                    Assert.AreEqual("16", rec.Division);
                    Assert.AreEqual("46815", rec.Store);
                    Assert.AreEqual("16958706100", rec.Sku);
                    Assert.AreEqual("990", rec.Size);
                    Assert.AreEqual("", rec.PO);
                    Assert.AreEqual("08", rec.MFCode);
                    Assert.AreEqual(5, rec.Qty);
                    Assert.AreEqual(0, rec.BinQty);
                    Assert.AreEqual(60, rec.CaseQty);
                    Assert.AreEqual("2/6/2018 12:00:00 AM", rec.StartDateString);
                    Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
                    Assert.AreEqual("u706695", rec.CreatedBy);
                    Assert.AreEqual("10/29/2020 6:36:33 PM", rec.CreateDateString);
                }
                else if (recNum == 2)
                {
                    Assert.AreEqual(1004674, rec.ID);
                    Assert.AreEqual("16", rec.Division);
                    Assert.AreEqual("", rec.Store);
                    Assert.AreEqual("16958707600", rec.Sku);
                    Assert.AreEqual("990", rec.Size);
                    Assert.AreEqual("", rec.PO);
                    Assert.AreEqual("08", rec.MFCode);
                    Assert.AreEqual(5, rec.Qty);
                    Assert.AreEqual(0, rec.BinQty);
                    Assert.AreEqual(120, rec.CaseQty);
                    Assert.AreEqual("2/6/2018 12:00:00 AM", rec.StartDateString);
                    Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
                    Assert.AreEqual("u403258", rec.CreatedBy);
                    Assert.AreEqual("2/7/2018 2:21:13 PM", rec.CreateDateString);
                }
                else if (recNum == 1)
                {
                    Assert.AreEqual(2920876, rec.ID);
                    Assert.AreEqual("16", rec.Division);
                    Assert.AreEqual("46699", rec.Store);
                    Assert.AreEqual("16640025604", rec.Sku);
                    Assert.AreEqual("020", rec.Size);
                    Assert.AreEqual("7374968", rec.PO);
                    Assert.AreEqual("08", rec.MFCode);
                    Assert.AreEqual(18, rec.Qty);
                    Assert.AreEqual(18, rec.BinQty);
                    Assert.AreEqual(0, rec.CaseQty);
                    Assert.AreEqual("3/15/2021 12:00:00 AM", rec.StartDateString);
                    Assert.AreEqual("1/1/2199 12:00:00 AM", rec.EndDateString);
                    Assert.AreEqual("u370543", rec.CreatedBy);
                    Assert.AreEqual("3/16/2021 1:56:19 PM", rec.CreateDateString);
                }

                recNum++;
            }
        }
    }
}
