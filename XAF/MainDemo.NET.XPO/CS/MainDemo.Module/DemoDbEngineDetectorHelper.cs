using System;
using Microsoft.Data.SqlClient;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Xpo.DB;

namespace Demos.Data {
    public static class DemoDbEngineDetectorHelper {
        public static string DBServerIsNotAccessibleMessage = "This XAF Demo application failed to access your SQL database server.";
        public static string AlternativeName = "XPO InMemoryDataStore";
        public static string InMemoryDatabaseUsageMessage = "This may cause performance issues. All data modifications will be lost when you close the application.";
        private static bool? isSqlAccessible;
        private const string testConnectionString = "Integrated Security=SSPI;Data Source=(localdb)\\mssqllocaldb;";
        public static bool IsSqlServerAccessible() {
            if(CheckIsSqlServerAccessible()) {
                return true;
            }
            else {
                FillUseSQLAlternativeInfo(DemoDbEngineDetectorHelper.DBServerIsNotAccessibleMessage);
                return false;
            }
        }
        private static bool CheckIsSqlServerAccessible() {
            if(isSqlAccessible.HasValue) {
                return isSqlAccessible.Value;
            }
            bool result = true;
            try {
                using(SqlConnection sqlConnection1 = new SqlConnection(testConnectionString))
                using(SqlConnection sqlConnection2 = new SqlConnection(testConnectionString)) { // check single connection limit
                    sqlConnection1.Open();
                    sqlConnection2.Open();
                }
            }
            catch {
                result = false;
            }
            isSqlAccessible = result;
            return result;
        }
        private static void FillUseSQLAlternativeInfo(string sqlIssue) {
            UseSQLAlternativeInfoSingleton.Instance.FillFields(sqlIssue, AlternativeName, InMemoryDatabaseUsageMessage);
        }
    }

    public class XpoInMemoryDataStoreProvider : IXpoDataStoreProvider {
        public string ConnectionString => "XpoProvider=InMemoryDataStore";
        static readonly IDataStore dataStore = new InMemoryDataStore(AutoCreateOption.DatabaseAndSchema);
        public IDataStore CreateSchemaCheckingStore(out IDisposable[] disposableObjects) {
            disposableObjects = new IDisposable[0];
            return dataStore;
        }
        public IDataStore CreateUpdatingStore(bool allowUpdateSchema, out IDisposable[] disposableObjects) {
            disposableObjects = new IDisposable[0];
            return dataStore;
        }
        public IDataStore CreateWorkingStore(out IDisposable[] disposableObjects) {
            disposableObjects = new IDisposable[0];
            return dataStore;
        }
    }
}
