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
            };
            rootCommand.SetAction(parseResult =>
            {
                if (parseResult.GetValue<string>("--equi_ids_json") is string equiIdsJson)
                {
                    
                    var equiIds = EquiIds.GetEquiIds(equiIdsJson);
                    // string jsonContent = File.ReadAllText(equiIdsJson);
                    // EquiId[] equiIds = JsonSerializer.Deserialize<EquiId[]>(jsonContent)!;
                    foreach (var item in equiIds)
                    {
                        Console.WriteLine($"{item}");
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
