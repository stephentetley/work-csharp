//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.CommandLine;
using System.Data.Common;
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
                new Option<string>("--output_folder")
                {
                    Description = "Folder to write Json output to",
                    Required = true
                },
            };
            rootCommand.SetAction(static parseResult =>
            {
                if (parseResult.GetValue<string>("--equi_ids_json") is string equiIdsJson
                    && parseResult.GetValue<string>("--mock_db_path") is string dbPath
                    && parseResult.GetValue<string>("--output_folder") is string outputFolder)
                {
                    var equiIds = ReadEquiIds.GetEquiIds(equiIdsJson);
                    if (File.Exists(dbPath))
                    {
                        if (Directory.Exists(outputFolder))
                        {
                            using var db = new AI2Connect(dbPath);
                            db.CreatePLINumsTempTable(equiIds);
                            // masterdata
                            string equiMasterdataPath = Path.Combine(outputFolder, "ai2_equi_masterdata.json");
                            string jsonEquiMasterdata = db.GetMasterdata();
                            File.WriteAllText(equiMasterdataPath, jsonEquiMasterdata);
                            // attributes
                            string equiAttributesPath = Path.Combine(outputFolder, "ai2_equi_attributes.json");
                            var jsonEquiAttributes = db.GetAttributes();
                            File.WriteAllText(equiAttributesPath, jsonEquiAttributes);
                        }
                        else
                        {
                            Console.WriteLine($"Output folder`{outputFolder}` does not exist");
                            return 1;
                        }
                    } 
                    else
                    {
                        Console.WriteLine($"Could not connect to `{dbPath}`");
                        return 1;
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
