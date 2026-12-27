//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.Data.Odbc;


namespace AssetUtils.GetAI2Data.Base 
{
    public class AI2Connect : IDisposable
    {

        private readonly OdbcConnection conn;
        private bool disposed;

        public AI2Connect(string path)
        {
            string connstr = $"Driver={{SQLite3}};Database={path};";
            conn = new OdbcConnection(connstr);
            disposed = false;
            conn.Open();

        }

        public void Welcome()
        {
            using var cmd = new OdbcCommand("select message from ai2_welcome;", conn);
            var message = cmd.ExecuteScalar();
            Console.WriteLine($"Resp.: {message}");
        }

        public void SetupPLINums(string[] plinums)
        {
            var tableDDL = "create temp table plinums (pli_number text);";
            using (OdbcCommand tableCmd = new OdbcCommand(tableDDL, conn))
            {
                tableCmd.ExecuteNonQuery();
            }

            var paramQuery = "insert into plinums (pli_number) values (?)";
            using (OdbcTransaction transaction = conn.BeginTransaction())
            using (OdbcCommand paramCmd = new OdbcCommand(paramQuery, conn, transaction))
            {
                try
                {
                    var pliParam = paramCmd.Parameters.Add("@pli_number", OdbcType.VarChar, 20);
                    paramCmd.Prepare();

                    foreach (var item in plinums)
                    {
                        pliParam.Value = (object)item ?? DBNull.Value;
                        paramCmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void GetPLIs()
        {
            var query = "select pli_number from plinums";
            using (OdbcCommand command = new OdbcCommand(query, conn))
            {
                using (OdbcDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Access columns by index (faster) or by column name
                        var pli = reader.GetString(0);
                        Console.WriteLine($"PLI: {pli}");
                    }
                }
            }
        }        



        public void Dispose()
        {
            if (!disposed)
            {
                conn?.Dispose();
                disposed = true;
            }
        }
    }
}

