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
    public class FakeRDQDAO : IBIExtractDAO
    {
        public IDataReader GetData(string storedProcedure)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("ID");
            dt.Columns.Add("Division");
            dt.Columns.Add("ToStore");
            dt.Columns.Add("FromWarehouse");
            dt.Columns.Add("PO");
            dt.Columns.Add("Sku");
            dt.Columns.Add("Size");
            dt.Columns.Add("Qty");
            dt.Columns.Add("BinQty");
            dt.Columns.Add("CaseQty");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreateDTTM");
            dt.Columns.Add("Type");
            dt.Columns.Add("DestinationType");
            dt.Columns.Add("Status");
            dt.Columns.Add("ActiveInd");
            dt.Columns.Add("ExpectedShipDate");
            dt.Columns.Add("ExpectedReceiptDate");
            dt.Columns.Add("NeedQty");
            dt.Columns.Add("TargetQty");
            dt.Columns.Add("ForecastQty");
            dt.Columns.Add("OptimalQty");
            dt.Columns.Add("UserRequestedQty");
            dt.Columns.Add("RequestedQty");

            DataRow testRow = dt.NewRow();
            testRow["ID"] = "2695605676040";
            testRow["Division"] = "76";
            testRow["ToStore"] = "99012";
            testRow["FromWarehouse"] = "25";
            testRow["PO"] = "7415993";
            testRow["Sku"] = "76637015404";
            testRow["Size"] = "040";
            testRow["Qty"] = "1";
            testRow["BinQty"] = "0";
            testRow["CaseQty"] = "1";
            testRow["CreatedBy"] = "batch";
            testRow["CreateDTTM"] = "2021-04-25 00:00:00.000";
            testRow["Type"] = "Q";
            testRow["DestinationType"] = "CROSSDOCK";
            testRow["Status"] = "HOLD-DB";
            testRow["ActiveInd"] = "Y";
            testRow["ExpectedShipDate"] = "2021-04-16 00:00:00.000";
            testRow["ExpectedReceiptDate"] = "2021-04-17 00:00:00.000";
            testRow["NeedQty"] = "0";
            testRow["TargetQty"] = "0";
            testRow["ForecastQty"] = "0";
            testRow["OptimalQty"] = "0";
            testRow["UserRequestedQty"] = "0";
            testRow["RequestedQty"] = "0";

            dt.Rows.Add(testRow);
            return dt.CreateDataReader();
        }
    }

    [TestClass]
    public class RDQTests
    {
        [TestMethod]
        public void RecordLayoutTest()
        {
            RDQ rec = new RDQ
            {
                ID = 2695465237040,
                Division = "76",
                Store = "99012",
                DCID = "25",
                PO = "",
                Sku = "76637017704",
                Size = "040",
                Qty = 1,
                BinQty = 0,
                CaseQty = 1,
                CreatedBy = "batch",
                CreateDate = Convert.ToDateTime("2021-04-25 00:00:00.000"),
                Type = "Q",
                DestinationType = "WAREHOUSE",
                Status = "HOLD-DB",
                ActiveInd = "Y",
                ExpectedShipDate = Convert.ToDateTime("2021-04-16 00:00:00.000"),
                ExpectedReceiptDate = Convert.ToDateTime("2021-04-17 00:00:00.000"),
                NeedQty = 0,
                TargetQty = 0,
                ForecastQty = 0,
                OptimalQty = "0",
                UserRequestedQty = "0",
                RequestedQty = "0"
            };

            Assert.AreEqual(2695465237040, rec.ID);
            Assert.AreEqual("76", rec.Division);
            Assert.AreEqual("25", rec.DCID);
            Assert.AreEqual("99012", rec.Store);
            Assert.AreEqual("", rec.PO);
            Assert.AreEqual("76637017704", rec.Sku);
            Assert.AreEqual("040", rec.Size);
            Assert.AreEqual(1, rec.Qty);
            Assert.AreEqual(0, rec.BinQty);
            Assert.AreEqual(1, rec.CaseQty);
            Assert.AreEqual("batch", rec.CreatedBy);
            Assert.AreEqual("4/25/2021 12:00:00 AM", rec.CreateDateString);
            Assert.AreEqual("Q", rec.Type);
            Assert.AreEqual("WAREHOUSE", rec.DestinationType);
            Assert.AreEqual("HOLD-DB", rec.Status);
            Assert.AreEqual("Y", rec.ActiveInd);
            Assert.AreEqual("4/16/2021 12:00:00 AM", rec.ExpectedShipDateString);
            Assert.AreEqual("4/17/2021 12:00:00 AM", rec.ExpectedReceiptDateString);
            Assert.AreEqual(0, rec.NeedQty);
            Assert.AreEqual(0, rec.TargetQty);
            Assert.AreEqual(0, rec.ForecastQty);
            Assert.AreEqual("0", rec.OptimalQty);
            Assert.AreEqual("0", rec.UserRequestedQty);
            Assert.AreEqual("0", rec.RequestedQty);
        }

        [TestMethod]
        public void RecordStringTest()
        {
            RDQ rec = new RDQ
            {
                ID = 2722748867960,
                Division = "24",
                Store = "94728",
                DCID = "02",
                PO = "7365353",
                Sku = "24745061500",
                Size = "960",
                Qty = 1,
                BinQty = 1,
                CaseQty = 0,
                CreatedBy = "batch",
                CreateDate = Convert.ToDateTime("2021-04-26 00:00:00.000"),
                Type = "Q",
                DestinationType = "WAREHOUSE",
                Status = "OK",
                ActiveInd = "Y",
                ExpectedShipDate = null,
                ExpectedReceiptDate = null,
                NeedQty = 0,
                TargetQty = 0,
                ForecastQty = 0,
                OptimalQty = "0",
                UserRequestedQty = "0",
                RequestedQty = "0"
            };

            string recString = rec.GetRecordAsString();

            Assert.AreEqual("2722748867960|24|94728|24745061500|960|1|0|02|7365353|Q|WAREHOUSE|OK|batch|4/26/2021 12:00:00 AM|Y|||0|0|0|0|0|0|", recString);
        }

        [TestMethod]
        public void FactoryTest()
        {
            FakeRDQDAO testDAO = new FakeRDQDAO();
            IDataReader dr = testDAO.GetData("");
            RDQFactory factory = new RDQFactory();
            RDQ rec;

            while (dr.Read())
            {
                rec = factory.Create(dr);
                Assert.AreEqual(2695605676040, rec.ID);
                Assert.AreEqual("76", rec.Division);
                Assert.AreEqual("25", rec.DCID);
                Assert.AreEqual("99012", rec.Store);
                Assert.AreEqual("7415993", rec.PO);
                Assert.AreEqual("76637015404", rec.Sku);
                Assert.AreEqual("040", rec.Size);
                Assert.AreEqual(1, rec.Qty);
                Assert.AreEqual(0, rec.BinQty);
                Assert.AreEqual(1, rec.CaseQty);
                Assert.AreEqual("batch", rec.CreatedBy);
                Assert.AreEqual("4/25/2021 12:00:00 AM", rec.CreateDateString);
                Assert.AreEqual("Q", rec.Type);
                Assert.AreEqual("CROSSDOCK", rec.DestinationType);
                Assert.AreEqual("HOLD-DB", rec.Status);
                Assert.AreEqual("Y", rec.ActiveInd);
                Assert.AreEqual("4/16/2021 12:00:00 AM", rec.ExpectedShipDateString);
                Assert.AreEqual("4/17/2021 12:00:00 AM", rec.ExpectedReceiptDateString);
                Assert.AreEqual(0, rec.NeedQty);
                Assert.AreEqual(0, rec.TargetQty);
                Assert.AreEqual(0, rec.ForecastQty);
                Assert.AreEqual("0", rec.OptimalQty);
                Assert.AreEqual("0", rec.UserRequestedQty);
                Assert.AreEqual("0", rec.RequestedQty);
            }
        }
    }
}
