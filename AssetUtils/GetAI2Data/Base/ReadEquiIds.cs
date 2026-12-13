//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AssetUtils.GetAI2Data.Base 
{

    public class EquiId
    {
        [JsonPropertyName("ai2_pli_number")]
        public required string AI2PliNumber{ get; set; }
    }

    public static class EquiIds {

        public static string[] GetEquiIds(string path)
        {
            string jsonContent = File.ReadAllText(path);
            EquiId[] equiIds = JsonSerializer.Deserialize<EquiId[]>(jsonContent)!;
            return equiIds.Select(o => o.AI2PliNumber).ToArray();
        }
    }
                        
                    


}