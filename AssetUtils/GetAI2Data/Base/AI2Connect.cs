//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.Data.Odbc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AssetUtils.GetAI2Data.Base 
{

    public class Masterdata
    {
        [JsonPropertyName("pli_number")]
        public required string PLINumber{ get; set; }

        [JsonPropertyName("asset_status")]
        public required string AssetStatus{ get; set; }
        
        [JsonPropertyName("asset_name")]
        public required string AssetName{ get; set; }
        
        [JsonPropertyName("manufacturer")]
        public required string Manufacturer{ get; set; }
        
        [JsonPropertyName("model")]
        public required string Model{ get; set; }
        
        [JsonPropertyName("grid_ref")]
        public required string GridRef{ get; set; }
        
        [JsonPropertyName("installed_from_date")]
        public required DateTime InstalledFromDate{ get; set; }
    }

    public class EquiAttribute
    {
        [JsonPropertyName("pli_number")]
        public required string PLINumber{ get; set; }

        [JsonPropertyName("attribute_name")]
        public required string AttributeName{ get; set; }

        [JsonPropertyName("attribute_value")]
        public required string AttributeValue{ get; set; }
        
        [JsonPropertyName("lookup_code_description")]
        public required string? LookupCodeDescription{ get; set; }
    }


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
            using var cmd = new OdbcCommand("select 'Welcome from SQLite' as ans;", conn);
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

            var paramQuery = "insert into plinums (pli_number) values (?);";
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

        public string GetMasterdata()
        {
            var equipment = new List<Masterdata>();
            var query = """
                select 
                    t1.Reference as pli_number,
                    t4.Description as asset_status,
                    t1.Name as asset_name,
                    t3.Name as manufacturer_name,
                    t2.Name as model_name,
                    t1.LocationReference as grid_ref,
                    t1.InstalledFromDate as installed_from_date
                from plinums t
                join AIAsset t1 on t1.Reference = t.pli_number
                join AIModel t2 on t2.ModelId = t1.ModelID
                join AIManufacturer t3 on t3.ManufacturerId = t2.ManufacturerID
                left join AILookupCode t4 on t4.LookupCodeId = t1.AssetStatusID and t4.LookupTypeId = 156
                and t1.Deleted = 0
                and t2.Deleted = 0
                and t3.Deleted = 0;
                """;

            using (OdbcCommand command = new OdbcCommand(query, conn))
            {
                using (OdbcDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        equipment.Add(new Masterdata {
                            PLINumber = reader.GetString(0),
                            AssetStatus = reader.GetString(1),
                            AssetName = reader.GetString(2),
                            Manufacturer = reader.GetString(3),
                            Model = reader.GetString(4),
                            GridRef = reader.GetString(5),
                            InstalledFromDate = reader.GetDateTime(6)
                        });
                    }
                }
            }
            return JsonSerializer.Serialize(equipment);
        }
        public string GetAttributes()
        {
            var attributes = new List<EquiAttribute>();
            var query = """
                select 
                    t1.Reference as asset_ref,
                    t3.Name as attribute_name,
                    t2.Value as attribute_value,
                    t4.Description as lookup_code_description
                from plinums t
                join AIAsset t1 on t1.Reference = t.pli_number
                join AIAssetAttributeValue t2 on t2.AssetId = t1. AssetID
                join AIAttributeName t3 on t3.AttributeNameID = t2.AttributeNameId
                left join AILookupCode t4 on t4.LookupCodeId = t2.LookupCodeID and t4.LookupTypeId = t3.LookupTypeID and t4.Name = t2.Value 
                and t1.Deleted = 0;
                """;

            using (OdbcCommand command = new OdbcCommand(query, conn))
            {
                using (OdbcDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        attributes.Add(new EquiAttribute {
                            PLINumber = reader.GetString(0),
                            AttributeName = reader.GetString(1),
                            AttributeValue = reader.GetString(2),
                            LookupCodeDescription = reader.IsDBNull(3) ? null : reader.GetString(3)
                        });
                    }
                }
            }
            return JsonSerializer.Serialize(attributes);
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

