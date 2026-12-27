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

