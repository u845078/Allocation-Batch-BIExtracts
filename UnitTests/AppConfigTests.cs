using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Footlocker.Logistics.Allocation.BI_Extracts;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace UnitTests
{
    [TestClass]
    public class AppConfigTests
    {
        [TestMethod]
        public void NotEnoughParms()
        {
            string[] parms = new string[0];
            ApplicationConfig appConfig;

            Assert.ThrowsException<ArgumentException>(() => appConfig = new ApplicationConfig(parms, null));
        }

        [TestMethod]
        public void TestTextParms()
        {
            string[] parms = new string[4] { "logfile.txt", "OverridePOs", "c:\\outbound\\allocation\\US\\Lockers\\na.lockers.OverridePOs.txt", "1" };

            try
            {
                ApplicationConfig appConfig = new ApplicationConfig(parms, null);

                Assert.AreEqual("logfile.txt", appConfig.LogFileName);
                Assert.AreEqual("OverridePOs", appConfig.BIExtractType);
                Assert.AreEqual("1", appConfig.InstanceID);
                Assert.IsNull(appConfig.ApplicationDatabase);
                Assert.AreEqual("c:\\outbound\\allocation\\US\\Lockers\\na.lockers.OverridePOs.txt", appConfig.OutputFile);
                Assert.AreEqual("C:\\ConsoleApps\\Logistics\\BIExtracts\\Working\\", appConfig.WorkingFolder);
                Assert.AreEqual("na.lockers.OverridePOs.txt", appConfig.ExtractFileName);
                Assert.AreEqual("C:\\ConsoleApps\\Logistics\\BIExtracts\\Working\\na.lockers.OverridePOs.txt", appConfig.WorkingFileName);
                Assert.AreEqual(100000, appConfig.LogCount);
                Assert.AreEqual("C:\\ConsoleApps\\Archive\\Logistics\\BIExtracts\\", appConfig.ArchiveFolder);
                Assert.AreEqual(60, appConfig.ArchivePeriod);
            }
            catch
            {
                Assert.Fail();
            }
        }

        [TestMethod]
        public void TestDB()
        {
            string[] parms = new string[4] { "logfile.txt", "OverridePOs", "c:\\outbound\\allocation\\US\\Lockers\\na.lockers.OverridePOs.txt", "1" };
            try
            {
                DatabaseProviderFactory dbFactory = new DatabaseProviderFactory();
                ApplicationConfig appConfig = new ApplicationConfig(parms, dbFactory.Create("AllocationContext"));

                Assert.AreEqual("logfile.txt", appConfig.LogFileName);
                Assert.AreEqual("OverridePOs", appConfig.BIExtractType);
                Assert.AreEqual("1", appConfig.InstanceID);
                Assert.AreEqual("c:\\outbound\\allocation\\US\\Lockers\\na.lockers.OverridePOs.txt", appConfig.OutputFile);
                Assert.IsNotNull(appConfig.ApplicationDatabase);
                Assert.IsInstanceOfType(appConfig.ApplicationDatabase, typeof(Database));
                Assert.AreEqual("na.lockers.OverridePOs.txt", appConfig.ExtractFileName);
                Assert.AreEqual("C:\\ConsoleApps\\Logistics\\BIExtracts\\Working\\na.lockers.OverridePOs.txt", appConfig.WorkingFileName);
                Assert.AreEqual(100000, appConfig.LogCount);
                Assert.AreEqual("C:\\ConsoleApps\\Archive\\Logistics\\BIExtracts\\", appConfig.ArchiveFolder);
                Assert.AreEqual(60, appConfig.ArchivePeriod);
            }
            catch 
            {
                Assert.Fail();
            }
        }
    }
}
