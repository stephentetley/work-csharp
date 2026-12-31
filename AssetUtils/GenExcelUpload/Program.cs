//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.CommandLine;
using Microsoft.Extensions.Configuration;

using AssetUtils.GenExcelUpload.Base; 

namespace AssetUtils.GenExcelUpload
{

    class Program
    {

        static int Main(string[] args) 
        {

            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
            
            var appSettings = builder.GetSection("AppSettings").Get<AppSettings>();

            RootCommand rootCommand = new("GenFileUpload") 
            {
                new Option<string>("--database_file")
                {
                    Description = "The SQLite database file",
                    Required = false
                },
                new Option<string>("--upload_type")
                {
                    Description = "The upload type to be created (FlocCreate|FlocChange|EquiCreate|EquiChange)",
                    Required = true
                },                
                new Option<string>("--output_file")
                {
                    Description = "Output file name - should have *.xlsx extension",
                    Required = true
                },
                new Option<string>("--masterdata_json")
                {
                    Description = "Json masterdata file",
                    Required = false
                },
                new Option<string>("--addresses_json")
                {
                    Description = "Json addresses file",
                    Required = false
                },
                
                new Option<string>("--classifications_json")
                {
                    Description = "Json classfications (attributes) file",
                    Required = false
                },
            };
            rootCommand.SetAction(parseResult =>
            {

                if (appSettings != null 
                        && parseResult.GetValue<string>("--upload_type") is string uploadType 
                        && parseResult.GetValue<string>("--output_file") is string outputFile)
                {
                    Console.WriteLine($"GenExcelUpload:");
                    Console.WriteLine($"Output file: {outputFile}");
                    
                    var masterdataJson = parseResult.GetValue<string?>("--masterdata_json");
                    var attributesJson = parseResult.GetValue<string?>("--classifications_json");

                    
                    switch (uploadType)
                    {
                        case "FlocCreate":
                            var addressesJson = parseResult.GetValue<string?>("--addresses_json");
                            RunFlocCreate(appSettings, outputFile, masterdataJson, addressesJson, attributesJson);
                            break;
                        case "EquiCreate":
                            RunEquiCreate(appSettings, outputFile, masterdataJson, attributesJson);
                            break;
                        case "FlocChange":
                            RunFlocChange(appSettings, outputFile, masterdataJson, attributesJson);
                            break;
                        case "EquiChange":
                            RunEquiChange(appSettings, outputFile, masterdataJson, attributesJson);
                            break;
                        default:
                            Console.WriteLine($"Unrecognized upload-type option: {uploadType}");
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

        static void RunFlocCreate(AppSettings appSettings, string destPath, string? masterdataJson, string? addressesJson, string? attributesJson)
        {
            var cw = new FlocCreateWriter(appSettings, destPath);
            
            if(!string.IsNullOrEmpty(masterdataJson) && File.Exists(masterdataJson)) {
                cw.TellFlocCreateMasterdata(masterdataJson);
            };
            if(!string.IsNullOrEmpty(addressesJson) && File.Exists(addressesJson)) {
                cw.TellFlocCreateAddresses(addressesJson);
            };
            if(!string.IsNullOrEmpty(attributesJson) && File.Exists(attributesJson)) {
                cw.TellFlocCreateAttributes(attributesJson);
            };
            cw.Save();
        }

        static void RunEquiCreate(AppSettings appSettings, string destPath, string? masterdataJson, string? attributesJson)
        {
            var cw = new EquiCreateWriter(appSettings, destPath);
            
            if(!string.IsNullOrEmpty(masterdataJson) && File.Exists(masterdataJson)) {
                cw.TellEquiCreateMasterdata(masterdataJson);
            };
            if(!string.IsNullOrEmpty(attributesJson) && File.Exists(attributesJson)) {
                cw.TellEquiCreateAttributes(attributesJson);
            };
            cw.Save();
        }
        
        static void RunFlocChange(AppSettings appSettings, string destPath, string? masterdataJson, string? attributesJson)
        {
            var cw = new FlocChangeWriter(appSettings, destPath);
            
            if(!string.IsNullOrEmpty(masterdataJson) && File.Exists(masterdataJson)) {
                cw.TellFlocChangeMasterdata(masterdataJson);
            };
            if(!string.IsNullOrEmpty(attributesJson) && File.Exists(attributesJson)) {
                cw.TellFlocChangeAttributes(attributesJson);
            };
            cw.Save();
        }
        static void RunEquiChange(AppSettings appSettings, string destPath, string? masterdataJson, string? attributesJson)
        {
            var cw = new EquiChangeWriter(appSettings, destPath);
            
            if(!string.IsNullOrEmpty(masterdataJson) && File.Exists(masterdataJson)) {
                cw.TellEquiChangeMasterdata(masterdataJson);
            };
            if(!string.IsNullOrEmpty(attributesJson) && File.Exists(attributesJson)) {
                cw.TellEquiChangeAttributes(attributesJson);
            };
            cw.Save();
        }
    }
}

