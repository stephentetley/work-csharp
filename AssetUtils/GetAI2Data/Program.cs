//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.CommandLine;

using AssetUtils.GetAI2Data.Base;


namespace AssetUtils.GetAI2Data
{

    class Program
    {

        static int Main(string[] args) 
        {
            RootCommand rootCommand = new("GetAI2Data") 
            {
                new Option<string>("--equi_ids_json")
                {
                    Description = "Json file containing equi_ids (ai2_pli_number)",
                    Required = true
                },
                new Option<string>("--mock_db_path")
                {
                    Description = "Path to AI2 mock SQLite db",
                    Required = true
                },
            };
            rootCommand.SetAction(parseResult =>
            {
                if (parseResult.GetValue<string>("--equi_ids_json") is string equiIdsJson
                    && parseResult.GetValue<string>("--mock_db_path") is string path)
                {
                    var equiIds = EquiIds.GetEquiIds(equiIdsJson);
                    // string jsonContent = File.ReadAllText(equiIdsJson);
                    // EquiId[] equiIds = JsonSerializer.Deserialize<EquiId[]>(jsonContent)!;
                    foreach (var item in equiIds)
                    {
                        Console.WriteLine($"{item}");
                    }
                    if (File.Exists(path))
                    {
                        AI2Connect.Connect(path);
                    } else
                    {
                        Console.WriteLine($"Could not connect to `{path}`");
                    }
                    return 0;
                }   
                else
                {
                    return 1;
                }
            });
            ParseResult parseResult = rootCommand.Parse(args);
            return parseResult.Invoke();
        }
    }
}
