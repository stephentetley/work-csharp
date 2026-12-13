// Copyright 2026 Stephen Tetley

// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at

// http://www.apache.org/licenses/LICENSE-2.0

// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.


using System.CommandLine;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.Sqlite;

using SptUtils.GenExcelUpload.Base; 

namespace SptUtils.GenExcelUpload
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
                    Required = true
                },
                new Option<string>("--upload_type")
                {
                    Description = "The upload type to be created (FlocCreate|FlocChange|EquiCreate|EquiChange)",
                    Required = true
                },                
                new Option<string>("--output_folder")
                {
                    Description = "Output foldere for *.xlsx files",
                    Required = true
                },
                new Option<string>("--output_basename")
                {
                    Description = "Base file name for output - the name will be suffixed with the upload format",
                    Required = false
                },
            };
            rootCommand.SetAction(parseResult =>
            {

                if (appSettings != null 
                        && parseResult.GetValue<string>("--database_file") is string databaseFile
                        && parseResult.GetValue<string>("--upload_type") is string uploadType 
                        && parseResult.GetValue<string>("--output_folder") is string outputFolder)
                {
                    Console.WriteLine($"GenExcelUpload:");
                    Console.WriteLine($"{databaseFile}");
                    Console.WriteLine($"{outputFolder}");
                    
                    using var connection = new SqliteConnection($"Data Source={databaseFile}");
                    connection.Open();

                    string? nameRoot = parseResult.GetValue<string>("--output_basename");
                    
                    switch (uploadType)
                    {
                        case "FlocCreate":
                            FlocCreate.WriteFlocCreateUpload(connection, appSettings, outputFolder, nameRoot);
                            break;
                        case "FlocChange":
                            FlocChange.WriteFlocChangeUpload(connection, appSettings, outputFolder, nameRoot);
                            break;
                        case "EquiCreate":
                            EquiCreate.WriteEquiCreateUpload(connection, appSettings, outputFolder, nameRoot);
                            break;
                        case "EquiChange":
                            EquiChange.WriteEquiChangeUpload(connection, appSettings, outputFolder, nameRoot);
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
    }
}

