//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.Data.Odbc;


namespace AssetUtils.GetAI2Data.Base 
{
    public static class AI2Connect 
    {

        public static void Connect(string path)
        {
            // ../../data/ai2_mock_db.sqlite3;
            string connstr = $"Driver={{SQLite3}};Database={path};";
            using OdbcConnection conn = new OdbcConnection(connstr);

            conn.Open();
            using var cmd = new OdbcCommand("select message from ai2_welcome;", conn);
            var message = cmd.ExecuteScalar();
            Console.WriteLine($"Resp.: {message}");
        }
    }
}

