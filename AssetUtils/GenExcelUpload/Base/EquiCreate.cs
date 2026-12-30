//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.Text.Json;
using System.Text.Json.Serialization;
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;

namespace AssetUtils.GenExcelUpload.Base 
{

    public class EquiCreateMasterdata
    {
        [JsonPropertyName("equipment")]
        public required string Equipment { get; set; }
        
        [JsonPropertyName("equip_category")]
        public required string? EquipCategory { get; set; }
        
        [JsonPropertyName("description")]
        public required string? Description { get; set; }
        
        [JsonPropertyName("valid_from")]
        public required DateTime? ValidFrom { get; set; }
        
        [JsonPropertyName("inactive")]
        public required bool? Inactive { get; set; }
        
        [JsonPropertyName("object_type")]
        public required string? ObjectType { get; set; }
        
        [JsonPropertyName("authoriz_group")]
        public required string? AuthorizGroup { get; set; }
        
        [JsonPropertyName("gross_weight")]
        public required decimal? GrossWeight { get; set; }
        
        [JsonPropertyName("unit_of_weight")]
        public required string? UnitOfWeight { get; set; }
        
        [JsonPropertyName("inventory_no")]
        public required string? InventoryNo { get; set; }
        
        [JsonPropertyName("size_dimens")]
        public required string? SizeDimens { get; set; }
        
        [JsonPropertyName("start_up_date")]
        public required DateTime? StartUpDate { get; set; }

        [JsonPropertyName("acquistn_value")]
        public required decimal? AcquistnValue { get; set; }
        
        [JsonPropertyName("currency")]
        public required string? Currency { get; set; }

        [JsonPropertyName("acquistion_date")]
        public required DateTime? AcquistionDate { get; set; }
        
        [JsonPropertyName("manufacturer")]
        public required string? Manufacturer { get; set; }
        
        [JsonPropertyName("model_number")]
        public required string? ModelNumber { get; set; }
        
        [JsonPropertyName("manuf_part_no")]
        public required string? ManufPartNo { get; set; }
        
        [JsonPropertyName("manuf_serial_no")]
        public required string? ManufSerialNo { get; set; }
        
        [JsonPropertyName("manuf_country")]
        public required string? ManufCountry { get; set; }
        
        [JsonPropertyName("construct_year")]
        public required int? ConstructYear { get; set; }
        
        [JsonPropertyName("construct_mth")]
        public required int? ConstructMth { get; set; }
        
        [JsonPropertyName("maint_plant")]
        public required string? MaintPlant { get; set; }
        
        [JsonPropertyName("plant_section")]
        public required string? PlantSection { get; set; }
        
        [JsonPropertyName("location")]
        public required string? Location { get; set; }
        
        [JsonPropertyName("room")]
        public required string? Room { get; set; }
        
        [JsonPropertyName("abc_indic")]
        public required string? ABCIndic { get; set; }
        
        [JsonPropertyName("work_center")]
        public required string? WorkCenter { get; set; }
        
        [JsonPropertyName("sort_field")]
        public required string? SortField { get; set; }
        
        [JsonPropertyName("business_area")]
        public required string? BusinessArea { get; set; }
        
        [JsonPropertyName("asset")]
        public required string? Asset { get; set; }
        
        [JsonPropertyName("sub_number")]
        public required string? SubNumber { get; set; }
        
        [JsonPropertyName("cost_center")]
        public required string? CostCenter { get; set; }
        
        [JsonPropertyName("wbs_element")]
        public required string? WBSElement { get; set; }
        
        [JsonPropertyName("standg_order")]
        public required string? StandgOrder { get; set; }
        
        [JsonPropertyName("settlement_order")]
        public required string? SettlementOrder { get; set; }
        
        [JsonPropertyName("planning_plant")]
        public required string? PlanningPlant { get; set; }
        
        [JsonPropertyName("planner_group")]
        public required string? PlannerGroup { get; set; }
        
        [JsonPropertyName("main_work_ctr")]
        public required string? MainWorkCtr { get; set; }
        
        [JsonPropertyName("plnt_work_center")]
        public required string? PlntWorkCenter { get; set; }
        
        [JsonPropertyName("catalog_profile")]
        public required string? CatalogProfile { get; set; }

        [JsonPropertyName("functional_loc")]
        public required string? FunctionalLoc { get; set; }
        
        [JsonPropertyName("superord_equip")]
        public required string? SuperordEquip { get; set; }
        
        [JsonPropertyName("position")]
        public required string? Position { get; set; }
        
        [JsonPropertyName("tech_ident_no")]
        public required string? TechIdentNo { get; set; }
        
        [JsonPropertyName("construction_type_ma")]
        public required string? ConstructionTypeMa { get; set; }
        
        [JsonPropertyName("material")]
        public required string? Material { get; set; }
        
        [JsonPropertyName("material_serial_numb")]
        public required string? MaterialSerialNumb { get; set; }
        
        [JsonPropertyName("config_material")]
        public required string? ConfigMaterial { get; set; }
        
        [JsonPropertyName("status_profile")]
        public required string? StatusProfile { get; set; }
        
        [JsonPropertyName("status_of_an_object")]
        public required string? StatusOfAnObject { get; set; }
        
        [JsonPropertyName("status_without_stsno")]
        public required string? StatusWithoutStsno { get; set; }

        [JsonPropertyName("sales_org")]
        public required string? SalesOrg { get; set; }
        
        [JsonPropertyName("distr_channel")]
        public required string? DistrChannel { get; set; }
        
        [JsonPropertyName("division")]
        public required string? Division { get; set; }
        
        [JsonPropertyName("sales_office")]
        public required string? SalesOffice { get; set; }
        
        [JsonPropertyName("sales_group")]
        public required string? SalesGroup { get; set; }
        
        [JsonPropertyName("license_no")]
        public required string? LicenseNo { get; set; }
        
        [JsonPropertyName("begin_guarantee_c")]
        public required DateTime? BeginGuaranteeC { get; set; }
        
        [JsonPropertyName("warranty_end_c")]
        public required DateTime? WarrantyEndC { get; set; }
        
        [JsonPropertyName("master_warranty_c")]
        public required string? MasterWarrantyC { get; set; }
        
        [JsonPropertyName("inherit_warranty_c")]
        public required bool? InheritWarrantyC { get; set; }
        
        [JsonPropertyName("pass_on_warrnty_c")]
        public required bool? PassOnWarrntyC { get; set; }
        
        [JsonPropertyName("begin_guarantee_v")]
        public required DateTime? BeginGuaranteeV { get; set; }
        
        [JsonPropertyName("warranty_end_v")]
        public required DateTime? WarrantyEndV { get; set; }
        
        [JsonPropertyName("master_warranty_v")]
        public required string? MasterWarrantyV { get; set; }
        
        [JsonPropertyName("inherit_warranty_v")]
        public required bool? InheritWarrantyV { get; set; }
        
        [JsonPropertyName("pass_on_warr_v")]
        public required bool? PassOnWarrV { get; set; }
        
        [JsonPropertyName("vendor")]
        public required string? Vendor { get; set; }
        
        [JsonPropertyName("customer")]
        public required string? Customer { get; set; }
        
        [JsonPropertyName("end_customer")]
        public required string? EndCustomer { get; set; }
        
        [JsonPropertyName("cur_customer")]
        public required string? CurCustomer { get; set; }
        
        [JsonPropertyName("operator")]
        public required string? Operator { get; set; }
        
        [JsonPropertyName("delivery_date")]
        public required string? DeliveryDate { get; set; }
    }    
    

    public class EquiCreateAttributes
    {
        [JsonPropertyName("equipment")]
        public required string Equipment { get; set; }
        
        [JsonPropertyName("class")]
        public required string Class { get; set; }
        
        [JsonPropertyName("characteristics")]
        public required string Characteristics { get; set; }
        
        [JsonPropertyName("char_value")]
        public required string? CharValue { get; set; }
    }


    public static class EquiCreate
    {

        public static void WriteEquiCreateUpload(SqliteConnection conn, AppSettings appSettings, string outputFolder, string? nameRoot)
        {
            string MakeOutputName(){
                if (nameRoot is string root)
                {
                    var name1 = $"{root}_EQUI_CREATE.xlsx";
                    return Path.Combine(outputFolder, name1);
                }
                else
                {
                    var name1 =  $"EQUI_CREATE.xlsx";
                    return Path.Combine(outputFolder, name1);
                }
            };
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT max(equipment) FROM equi_create_equipment_data;";
            if (cmd.ExecuteScalar() is string maxEqui)
            {
                var uploadTemplatePath = appSettings.EquiCreateTemplatePath;
                var dest = MakeOutputName();
                GenExcelUpload1(conn, uploadTemplatePath, dest);
            } 
            else
            {
                Console.WriteLine($"EquiCreate - empty");
            }

        }

        private static void GenExcelUpload1(SqliteConnection conn, string uploadTemplatePath, string dest)
        {
            File.Copy(uploadTemplatePath, dest, true);
            
            using var wb = new XLWorkbook(dest);
            
            
            // "Change Request Header" tab
            string query = 
                $"""
                SELECT 
                    t.change_request,
                    t.change_request_description,
                    t.priority,
                    t.due_date
                FROM equi_create_change_request_header t;
                """;
            var ws = wb.Worksheets.Worksheet("Change Request Header");
            ws.Unprotect();
            
            using var cmd1 = new SqliteCommand(query, conn);
            using var reader1 = cmd1.ExecuteReader();
            var row = 6;
            while (reader1.Read())
            {
                if (!reader1.IsDBNull(0)) ws.Cell(row, "A").Value = reader1.GetString(0);   // Change Request
                if (!reader1.IsDBNull(1)) ws.Cell(row, "B").Value = reader1.GetString(1);   // Change Request Description
                if (!reader1.IsDBNull(2)) ws.Cell(row, "C").Value = reader1.GetString(2);   // Priority
                if (!reader1.IsDBNull(3)) ws.Cell(row, "D").Value = reader1.GetString(3);   // Due Date
                row++;
            };

            // "Change Request Notes" tab
            query = 
                $"""
                SELECT 
                    t.notes
                FROM equi_create_change_request_notes t;
                """;
            ws = wb.Worksheets.Worksheet("Change Request Header");
            ws.Unprotect();
            using var cmd2 = new SqliteCommand(query, conn);
            using var reader2 = cmd2.ExecuteReader();
            row = 5;
            while (reader2.Read())
            {
                if (!reader2.IsDBNull(0)) ws.Cell(row, "A").Value = reader2.GetString(0);   // usmd_note
                row++;
            };

            // "EQ-Equipment Data" tab
            query = $"""
                SELECT 
                    t.equipment varchar,
                    t.equip_category,
                    t.description_medium,
                    t.valid_from,
                    t.inactive,
                    t.object_type,
                    t.authoriz_group,
                    t.gross_weight,
                    t.unit_of_weight,
                    t.inventory_no,
                    t.size_dimens,
                    t.start_up_date,
                    t.acquisition_value,
                    t.currency,
                    t.acquistion_date,
                    t.manufacturer,
                    t.model_number,
                    t.manuf_part_no,
                    t.manuf_serial_number,
                    t.manuf_country,
                    t.construct_year,
                    t.construct_mth,
                    t.maint_plant,
                    t.plant_section,
                    t.location,
                    t.room,
                    t.abc_indi,
                    t.work_center,
                    t.sort_field,
                    t.business_area,
                    t.asset,
                    t.sub_number,
                    t.cost_center,
                    t.wbs_element,
                    t.standg_order,
                    t.settlement_order,
                    t.planning_plant,
                    t.planner_group,
                    t.main_work_ctr,
                    t.plnt_work_center,
                    t.catalog_profile,
                    t.functional_loc,
                    t.superord_equip,
                    t.position,
                    t.tech_ident_no,
                    t.construction_type_ma,
                    t.material,
                    t.material_serial_numb,
                    t.config_material,
                    t.status_profile,
                    t.status_of_an_object,
                    t.status_without_stsno,
                    t.sales_org,
                    t.distr_channel,
                    t.division,
                    t.sales_office,
                    t.sales_group,
                    t.license_no,
                    t.begin_guarantee_c,
                    t.warranty_end_c,
                    t.master_warranty_c,
                    t.inherit_warranty_c,
                    t.pass_on_warranty_c,
                    t.begin_guarantee_v,
                    t.warranty_end_v,
                    t.master_warranty_v,
                    t.inherit_warranty_v,
                    t.pass_on_warranty_v,
                    t.vendor,
                    t.customer,
                    t.end_customer,
                    t.cur_customer,
                    t.operator,
                    t.delivery_date
                FROM equi_create_equipment_data t
                ORDER BY t.functional_loc;
                """;
            ws = wb.Worksheets.Worksheet("EQ-Equipment Data");
            ws.Unprotect();
            using var cmd3 = new SqliteCommand(query, conn);
            using var reader3 = cmd3.ExecuteReader();
            row = 6;
            while (reader3.Read())
            {
                if (!reader3.IsDBNull(0)) ws.Cell(row, "A").Value = reader3.GetString(0);   // Equipment
                if (!reader3.IsDBNull(1)) ws.Cell(row, "B").Value = reader3.GetString(1);   // EquipCategory
                if (!reader3.IsDBNull(2)) ws.Cell(row, "C").Value = reader3.GetString(2);   // Description (medium)
                if (!reader3.IsDBNull(3)) ws.Cell(row, "D").Value = reader3.GetString(3);   // Valid From
                if (!reader3.IsDBNull(4)) ws.Cell(row, "E").Value = reader3.GetString(4);   // Inactive
                if (!reader3.IsDBNull(5)) ws.Cell(row, "F").Value = reader3.GetString(5);   // Object type
                if (!reader3.IsDBNull(6)) ws.Cell(row, "G").Value = reader3.GetString(6);   // AuthorizGroup
                if (!reader3.IsDBNull(7)) ws.Cell(row, "H").Value = reader3.GetDecimal(7);  // Gross Weight
                if (!reader3.IsDBNull(8)) ws.Cell(row, "I").Value = reader3.GetString(8);   // Unit of weight
                if (!reader3.IsDBNull(9)) ws.Cell(row, "J").Value = reader3.GetString(9);   // Inventory no
                if (!reader3.IsDBNull(10)) ws.Cell(row, "K").Value = reader3.GetString(10);     // Size/dimens
                if (!reader3.IsDBNull(11)) ws.Cell(row, "L").Value = reader3.GetString(11);     // Start-up date
                if (!reader3.IsDBNull(12)) ws.Cell(row, "M").Value = reader3.GetDecimal(12);    // AcquisitionValue
                if (!reader3.IsDBNull(13)) ws.Cell(row, "N").Value = reader3.GetString(13);     // Currency
                if (!reader3.IsDBNull(14)) ws.Cell(row, "O").Value = reader3.GetString(14);     // Acquistion date
                if (!reader3.IsDBNull(15)) ws.Cell(row, "P").Value = reader3.GetString(15);     // Manufacturer
                if (!reader3.IsDBNull(16)) ws.Cell(row, "Q").Value = reader3.GetString(16);     // Model number
                if (!reader3.IsDBNull(17)) ws.Cell(row, "R").Value = reader3.GetString(17);     // ManufPartNo
                if (!reader3.IsDBNull(18)) ws.Cell(row, "S").Value = reader3.GetString(18);     // ManufSerialNo
                if (!reader3.IsDBNull(19)) ws.Cell(row, "T").Value = reader3.GetString(19);     // ManufCountry
                if (!reader3.IsDBNull(20)) ws.Cell(row, "U").Value = reader3.GetString(20);     // ConstructYear
                if (!reader3.IsDBNull(21)) ws.Cell(row, "V").Value = reader3.GetString(21);     // ConstructMth
                if (!reader3.IsDBNull(22)) ws.Cell(row, "W").Value = reader3.GetString(22);     // MaintPlant
                if (!reader3.IsDBNull(23)) ws.Cell(row, "X").Value = reader3.GetString(26);     // Plant section
                if (!reader3.IsDBNull(24)) ws.Cell(row, "Y").Value = reader3.GetString(24);     // Location
                if (!reader3.IsDBNull(25)) ws.Cell(row, "Z").Value = reader3.GetString(25);     // Room
                if (!reader3.IsDBNull(26)) ws.Cell(row, "AA").Value = reader3.GetString(26);    // ABC indic
                if (!reader3.IsDBNull(27)) ws.Cell(row, "AB").Value = reader3.GetString(27);    // Work center
                if (!reader3.IsDBNull(28)) ws.Cell(row, "AC").Value = reader3.GetString(28);    // Sort field
                if (!reader3.IsDBNull(29)) ws.Cell(row, "AD").Value = reader3.GetString(29);    // Business Area
                if (!reader3.IsDBNull(30)) ws.Cell(row, "AE").Value = reader3.GetString(30);    // Asset
                if (!reader3.IsDBNull(31)) ws.Cell(row, "AF").Value = reader3.GetString(31);    // Sub-number
                if (!reader3.IsDBNull(32)) ws.Cell(row, "AG").Value = reader3.GetString(32);    // Cost Center
                if (!reader3.IsDBNull(33)) ws.Cell(row, "AH").Value = reader3.GetString(33);    // WBS Element
                if (!reader3.IsDBNull(34)) ws.Cell(row, "AI").Value = reader3.GetString(34);    // StandgOrder
                if (!reader3.IsDBNull(35)) ws.Cell(row, "AJ").Value = reader3.GetString(35);    // SettlementOrder
                if (!reader3.IsDBNull(36)) ws.Cell(row, "AK").Value = reader3.GetString(36);    // Planning plant
                if (!reader3.IsDBNull(37)) ws.Cell(row, "AL").Value = reader3.GetString(37);    // Planner group
                if (!reader3.IsDBNull(38)) ws.Cell(row, "AM").Value = reader3.GetString(38);    // Main WorkCtr
                if (!reader3.IsDBNull(39)) ws.Cell(row, "AN").Value = reader3.GetString(39);    // Plnt WorkCenter
                if (!reader3.IsDBNull(40)) ws.Cell(row, "AO").Value = reader3.GetString(40);    // Catalog profile
                if (!reader3.IsDBNull(41)) ws.Cell(row, "AP").Value = reader3.GetString(41);    // Functional loc.
                if (!reader3.IsDBNull(42)) ws.Cell(row, "AQ").Value = reader3.GetString(42);    // Superord.Equip.
                if (!reader3.IsDBNull(43)) ws.Cell(row, "AR").Value = reader3.GetString(43);    // Position
                if (!reader3.IsDBNull(44)) ws.Cell(row, "AS").Value = reader3.GetString(44);    // TechIdentNo.
                if (!reader3.IsDBNull(45)) ws.Cell(row, "AT").Value = reader3.GetString(45);    // Construction type Ma
                if (!reader3.IsDBNull(46)) ws.Cell(row, "AU").Value = reader3.GetString(46);    // Material
                if (!reader3.IsDBNull(47)) ws.Cell(row, "AV").Value = reader3.GetString(47);    // Material Serial Numb
                if (!reader3.IsDBNull(48)) ws.Cell(row, "AW").Value = reader3.GetString(48);    // Config.material
                if (!reader3.IsDBNull(49)) ws.Cell(row, "AX").Value = reader3.GetString(49);    // Status Profile
                if (!reader3.IsDBNull(50)) ws.Cell(row, "AY").Value = reader3.GetString(50);    // Status of an object
                if (!reader3.IsDBNull(51)) ws.Cell(row, "AZ").Value = reader3.GetString(51);    // Status without stsno
                if (!reader3.IsDBNull(52)) ws.Cell(row, "BA").Value = reader3.GetString(52);    // Sales Org
                if (!reader3.IsDBNull(53)) ws.Cell(row, "BB").Value = reader3.GetString(53);    // Distr. Channel
                if (!reader3.IsDBNull(54)) ws.Cell(row, "BC").Value = reader3.GetString(54);    // Division
                if (!reader3.IsDBNull(55)) ws.Cell(row, "BD").Value = reader3.GetString(55);    // Sales Office
                if (!reader3.IsDBNull(56)) ws.Cell(row, "BE").Value = reader3.GetString(56);    // Sales Group
                if (!reader3.IsDBNull(57)) ws.Cell(row, "BF").Value = reader3.GetString(57);    // License no.
                if (!reader3.IsDBNull(58)) ws.Cell(row, "BG").Value = reader3.GetString(58);    // Begin guarantee(C)
                if (!reader3.IsDBNull(59)) ws.Cell(row, "BH").Value = reader3.GetString(59);    // Warranty end(C)
                if (!reader3.IsDBNull(60)) ws.Cell(row, "BI").Value = reader3.GetString(60);    // Master Warranty(C)
                if (!reader3.IsDBNull(61)) ws.Cell(row, "BJ").Value = reader3.GetString(61);    // InheritWarranty(C)
                if (!reader3.IsDBNull(62)) ws.Cell(row, "BK").Value = reader3.GetString(62);    // Pass on warranty(C)
                if (!reader3.IsDBNull(63)) ws.Cell(row, "BL").Value = reader3.GetString(63);    // Begin guarantee(V)
                if (!reader3.IsDBNull(64)) ws.Cell(row, "BM").Value = reader3.GetString(64);    // Warranty end(V)
                if (!reader3.IsDBNull(65)) ws.Cell(row, "BN").Value = reader3.GetString(65);    // Master Warranty(V)
                if (!reader3.IsDBNull(66)) ws.Cell(row, "BO").Value = reader3.GetString(66);    // InheritWarranty(V)
                if (!reader3.IsDBNull(67)) ws.Cell(row, "BP").Value = reader3.GetString(67);    // Pass on warranty(V)
                if (!reader3.IsDBNull(68)) ws.Cell(row, "BQ").Value = reader3.GetString(68);    // Vendor
                if (!reader3.IsDBNull(69)) ws.Cell(row, "BR").Value = reader3.GetString(69);    // Customer
                if (!reader3.IsDBNull(70)) ws.Cell(row, "BS").Value = reader3.GetString(70);    // End customer
                if (!reader3.IsDBNull(71)) ws.Cell(row, "BT").Value = reader3.GetString(71);    // CurCustomer
                if (!reader3.IsDBNull(72)) ws.Cell(row, "BU").Value = reader3.GetString(72);    // Operator
                if (!reader3.IsDBNull(73)) ws.Cell(row, "BV").Value = reader3.GetString(73);    // Delivery date
                row++;
            };

            // 'EQ-Classification' tab
            query = 
                $"""
                SELECT 
                    t.equipment,
                    t.class,
                    t.characteristics,
                    t.char_value
                FROM equi_create_classification t
                """;
            ws = wb.Worksheets.Worksheet("EQ-Classification");
            ws.Unprotect();
            using var cmd4 = new SqliteCommand(query, conn);
            using var reader4 = cmd4.ExecuteReader();
            row = 6;
            while (reader4.Read())
            {
                if (!reader4.IsDBNull(0)) ws.Cell(row, "A").Value = reader4.GetString(0);   // Equipment
                if (!reader4.IsDBNull(1)) ws.Cell(row, "B").Value = reader4.GetString(1);   // Class
                if (!reader4.IsDBNull(2)) ws.Cell(row, "C").Value = reader4.GetString(2);   // Characteristics
                if (!reader4.IsDBNull(3)) ws.Cell(row, "D").Value = reader4.GetString(3);   // Char Value
                row++;
            };
            wb.Save();
        }
    }
}
