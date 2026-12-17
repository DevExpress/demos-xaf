using System.Data.Common;
using System.Text;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.EFCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace OutlookInspiredDemo.Module.DatabaseUpdate {
    class SqlExecutor : IDisposable {
        readonly SqlConnection[] connectionPool;
        readonly Dictionary<string, int> tableFillOrder = new Dictionary<string, int>();
        readonly Dictionary<string, string> insertQueries = new Dictionary<string, string>();
        readonly Dictionary<string, List<object[]>> insertData = new Dictionary<string, List<object[]>>();
        readonly List<Tuple<string, object[]>> customSql = new List<Tuple<string, object[]>>();

        public SqlExecutor(IObjectSpace objectSpace) {
            int maxThreads = 8;
            connectionPool = new SqlConnection[maxThreads];
            DbConnection baseConnection = ((EFCoreObjectSpace)objectSpace).DbContext.Database.GetDbConnection();
            for(int i = 0; i < maxThreads; i++) {
                var connection = new SqlConnection(baseConnection.ConnectionString);
                connectionPool[i] = connection;
                connection.Open();
            }
        }

        public void AddInsert(string tableName, params (string column, object value)[] data) {
            object[] values = data.Select(t => t.value).ToArray();
            List<object[]> rowsData;
            if(!insertData.TryGetValue(tableName, out rowsData)) {
                rowsData = new List<object[]>();
                insertData[tableName] = rowsData;
                tableFillOrder[tableName] = tableFillOrder.Count;
                string[] columns = data.Select(t => t.column).ToArray();
                insertQueries[tableName] = GenerateInsertSql(tableName, columns);
            }
            rowsData.Add(values);
        }

        public void AddCustomSql(string sql, params object[] parameters) {
            customSql.Add(new Tuple<string, object[]>(sql, parameters));
        }

        public void CommitChanges() {
            int maxThreads = connectionPool.Length;
            string[] tables = tableFillOrder.OrderBy(t => t.Value).Select(t => t.Key).ToArray();
            foreach(string tableName in tables) {
                string insertSql = insertQueries[tableName];
                List<object[]> rowsData = insertData[tableName];
                DoInsert(insertSql, rowsData, maxThreads);
            }
            DoCustomSql(customSql);
            insertQueries.Clear();
            tableFillOrder.Clear();
            insertData.Clear();
            customSql.Clear();
        }
#pragma warning disable DX0024
        void DoInsert(string insertSql, List<object[]> tableData, int maxThreads) {
            int columnsCount = tableData[0].Length;
            int threadsCount = Math.Min(tableData.Count, maxThreads);
            int batchSize = (int)Math.Ceiling(tableData.Count / (decimal)threadsCount);
            var tasks = new Task[threadsCount];
            for(int t = 0; t < threadsCount; t++) {
                tasks[t] = Task.Factory.StartNew((t) => {
                    int threadNumber = (int)t;
                    SqlConnection conn = connectionPool[threadNumber];
                    SqlTransaction transaction = conn.BeginTransaction();
                    try {
                        using(SqlCommand cmd = conn.CreateCommand()) {
#pragma warning disable CA2100 // SQL built by the demo data generator; values are passed as parameters
                            cmd.CommandText = insertSql;
#pragma warning restore CA2100
                            cmd.Transaction = transaction;
                            SqlParameter[] parameters = new SqlParameter[columnsCount];
                            for(int c = 0; c < columnsCount; c++) {
                                parameters[c] = new SqlParameter($"p{c}", EnsureDbNull(tableData[0][c]));
                                cmd.Parameters.Add(parameters[c]);
                            }
                            for(int i = 0; i < batchSize; i++) {
                                int index = threadNumber * batchSize + i;
                                if(index >= tableData.Count)
                                    break;
                                for(int c = 0; c < columnsCount; c++) {
                                    parameters[c].Value = EnsureDbNull(tableData[index][c]);
                                }
                                cmd.ExecuteNonQuery();
                                if(i % 1000 == 999) {
                                    transaction.Commit();
                                    transaction.Dispose();
                                    transaction = conn.BeginTransaction();
                                    cmd.Transaction = transaction;
                                }
                            }
                            transaction.Commit();
                        }
                    }
                    catch {
                        transaction.Rollback();
                        throw;
                    }
                    finally {
                        transaction.Dispose();
                    }
                }, t);
            }
            Task.WaitAll(tasks);
        }

        void DoCustomSql(List<Tuple<string, object[]>> queries) {
            if(queries.Count == 0)
                return;
            SqlConnection conn = connectionPool[0];
            SqlTransaction transaction = conn.BeginTransaction();
            try {
                using(SqlCommand cmd = conn.CreateCommand()) {
                    cmd.Transaction = transaction;
                    for(int i = 0; i < queries.Count; i++) {
#pragma warning disable CA2100 // SQL built by the demo data generator; values are passed as parameters
                        cmd.CommandText = queries[i].Item1;
#pragma warning restore CA2100
                        cmd.Parameters.Clear();
                        object[] parameters = queries[i].Item2;
                        if(parameters != null) {
                            for(int p = 0; p < parameters.Length; p++) {
                                cmd.Parameters.AddWithValue($"p{p}", parameters[p]);
                            }
                        }
                        cmd.ExecuteNonQuery();
                        if(i % 1000 == 999) {
                            transaction.Commit();
                            transaction.Dispose();
                            transaction = conn.BeginTransaction();
                            cmd.Transaction = transaction;
                        }
                    }
                    transaction.Commit();
                }
            }
            catch {
                transaction.Rollback();
                throw;
            }
            finally {
                transaction.Dispose();
            }
        }
#pragma warning restore DX0024
        static object EnsureDbNull(object obj) {
            return obj != null ? obj : DBNull.Value;
        }

        string GenerateInsertSql(string tableName, string[] columns) {
            var paramsSql = new StringBuilder();
            var columnsSql = new StringBuilder();
            for(int i = 0; i < columns.Length; i++) {
                if(i > 0) {
                    paramsSql.Append(", ");
                    columnsSql.Append(", ");
                }
                paramsSql.Append($"@p{i}");
                columnsSql.Append($"[{columns[i]}]");
            }
            return $"INSERT INTO [{tableName}] ({columnsSql}) VALUES ({paramsSql})";
        }

        public void Dispose() {
            for(int i = 0; i < connectionPool.Length; i++) {
                connectionPool[i].Dispose();
            }
        }
    }
}
