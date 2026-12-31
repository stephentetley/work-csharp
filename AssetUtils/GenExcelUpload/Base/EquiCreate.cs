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
        public required string? AbcIndic { get; set; }
        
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
        public required string? WbsElement { get; set; }
        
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
        public required int? Position { get; set; }
        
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
        public required DateTime? DeliveryDate { get; set; }
    }    
    

    public class EquiCreateAttribute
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

    public class EquiCreateWriter : IDisposable
    {

        private readonly XLWorkbook workbook;
        private bool disposed;


        public EquiCreateWriter(AppSettings appSettings, string destPath)
        {

            var uploadTemplatePath = appSettings.EquiCreateTemplatePath;
            File.Copy(uploadTemplatePath, destPath, true);
            
            workbook = new XLWorkbook(destPath);
            disposed = false;
        }

        public void TellEquiCreateMasterdata(string jsonPath)
        {
            if (!disposed)
            {
                var sheet = workbook.Worksheets.Worksheet("EQ-Equipment Data");
                sheet.Unprotect();
                var rowIx = 6;

                string jsonContent = File.ReadAllText(jsonPath);
                EquiCreateMasterdata[] masterdata = JsonSerializer.Deserialize<EquiCreateMasterdata[]>(jsonContent)!;
                foreach(var item in masterdata)
                {
                    if (!string.IsNullOrEmpty(item.Equipment))          sheet.Cell(rowIx, "A").Value = item.Equipment;
                    if (!string.IsNullOrEmpty(item.EquipCategory))      sheet.Cell(rowIx, "B").Value = item.EquipCategory;
                    if (!string.IsNullOrEmpty(item.Description))        sheet.Cell(rowIx, "C").Value = item.Description;
                    if (item.ValidFrom.HasValue)                        sheet.Cell(rowIx, "D").Value = GenUploadUtils.FormatDate(item.ValidFrom.Value);
                    if (item.Inactive is true)                          sheet.Cell(rowIx, "E").Value = "X";
                    if (!string.IsNullOrEmpty(item.ObjectType))         sheet.Cell(rowIx, "F").Value = item.ObjectType;
                    if (!string.IsNullOrEmpty(item.AuthorizGroup))      sheet.Cell(rowIx, "G").Value = item.AuthorizGroup;
                    if (item.GrossWeight is not null)                   sheet.Cell(rowIx, "H").Value = item.GrossWeight;
                    if (!string.IsNullOrEmpty(item.UnitOfWeight))       sheet.Cell(rowIx, "I").Value = item.UnitOfWeight;
                    if (!string.IsNullOrEmpty(item.InventoryNo))        sheet.Cell(rowIx, "J").Value = item.InventoryNo;
                    if (!string.IsNullOrEmpty(item.SizeDimens))         sheet.Cell(rowIx, "K").Value = item.SizeDimens;
                    if (item.StartUpDate.HasValue)                      sheet.Cell(rowIx, "L").Value = GenUploadUtils.FormatDate(item.StartUpDate.Value);
                    if (item.AcquistnValue is not null)                 sheet.Cell(rowIx, "M").Value = item.AcquistnValue;
                    if (!string.IsNullOrEmpty(item.Currency))           sheet.Cell(rowIx, "N").Value = item.Currency;
                    if (item.AcquistionDate.HasValue)                   sheet.Cell(rowIx, "O").Value = GenUploadUtils.FormatDate(item.AcquistionDate.Value);
                    if (!string.IsNullOrEmpty(item.Manufacturer))       sheet.Cell(rowIx, "P").Value = item.Manufacturer;
                    if (!string.IsNullOrEmpty(item.ModelNumber))        sheet.Cell(rowIx, "Q").Value = item.ModelNumber;
                    if (!string.IsNullOrEmpty(item.ManufPartNo))        sheet.Cell(rowIx, "R").Value = item.ManufPartNo;
                    if (!string.IsNullOrEmpty(item.ManufSerialNo))      sheet.Cell(rowIx, "S").Value = item.ManufSerialNo;
                    if (!string.IsNullOrEmpty(item.ManufCountry))       sheet.Cell(rowIx, "T").Value = item.ManufCountry;
                    if (item.ConstructYear is not null)                 sheet.Cell(rowIx, "U").Value = item.ConstructYear.Value;
                    if (item.ConstructMth is not null)                  sheet.Cell(rowIx, "V").Value = GenUploadUtils.ZeroPad2(item.ConstructMth.Value);
                    if (!string.IsNullOrEmpty(item.MaintPlant))         sheet.Cell(rowIx, "W").Value = item.MaintPlant;
                    if (!string.IsNullOrEmpty(item.PlantSection))       sheet.Cell(rowIx, "X").Value = item.PlantSection;
                    if (!string.IsNullOrEmpty(item.Location))           sheet.Cell(rowIx, "Y").Value = item.Location;
                    if (!string.IsNullOrEmpty(item.Room))               sheet.Cell(rowIx, "Z").Value = item.Room;
                    if (!string.IsNullOrEmpty(item.AbcIndic))           sheet.Cell(rowIx, "AA").Value = item.AbcIndic;
                    if (!string.IsNullOrEmpty(item.WorkCenter))         sheet.Cell(rowIx, "AB").Value = item.WorkCenter;
                    if (!string.IsNullOrEmpty(item.SortField))          sheet.Cell(rowIx, "AC").Value = item.SortField;
                    if (!string.IsNullOrEmpty(item.BusinessArea))       sheet.Cell(rowIx, "AD").Value = item.BusinessArea;
                    if (!string.IsNullOrEmpty(item.Asset))              sheet.Cell(rowIx, "AE").Value = item.Asset;
                    if (!string.IsNullOrEmpty(item.SubNumber))          sheet.Cell(rowIx, "AF").Value = item.SubNumber;
                    if (!string.IsNullOrEmpty(item.CostCenter))         sheet.Cell(rowIx, "AG").Value = item.CostCenter;
                    if (!string.IsNullOrEmpty(item.WbsElement))         sheet.Cell(rowIx, "AH").Value = item.WbsElement;
                    if (!string.IsNullOrEmpty(item.StandgOrder))        sheet.Cell(rowIx, "AI").Value = item.StandgOrder;
                    if (!string.IsNullOrEmpty(item.SettlementOrder))    sheet.Cell(rowIx, "AJ").Value = item.SettlementOrder;
                    if (!string.IsNullOrEmpty(item.PlanningPlant))      sheet.Cell(rowIx, "AK").Value = item.PlanningPlant;
                    if (!string.IsNullOrEmpty(item.PlannerGroup))       sheet.Cell(rowIx, "AL").Value = item.PlannerGroup;
                    if (!string.IsNullOrEmpty(item.MainWorkCtr))        sheet.Cell(rowIx, "AM").Value = item.MainWorkCtr;
                    if (!string.IsNullOrEmpty(item.PlntWorkCenter))     sheet.Cell(rowIx, "AN").Value = item.PlntWorkCenter;
                    if (!string.IsNullOrEmpty(item.CatalogProfile))     sheet.Cell(rowIx, "AO").Value = item.CatalogProfile;
                    if (!string.IsNullOrEmpty(item.FunctionalLoc))      sheet.Cell(rowIx, "AP").Value = item.FunctionalLoc;
                    if (!string.IsNullOrEmpty(item.SuperordEquip))      sheet.Cell(rowIx, "AQ").Value = item.SuperordEquip;
                    if (item.Position is not null)                      sheet.Cell(rowIx, "AR").Value = GenUploadUtils.ZeroPad4(item.Position.Value);
                    if (!string.IsNullOrEmpty(item.TechIdentNo))        sheet.Cell(rowIx, "AS").Value = item.TechIdentNo;
                    if (!string.IsNullOrEmpty(item.ConstructionTypeMa)) sheet.Cell(rowIx, "AT").Value = item.ConstructionTypeMa;
                    if (!string.IsNullOrEmpty(item.Material))           sheet.Cell(rowIx, "AU").Value = item.Material;
                    if (!string.IsNullOrEmpty(item.MaterialSerialNumb)) sheet.Cell(rowIx, "AV").Value = item.MaterialSerialNumb;
                    if (!string.IsNullOrEmpty(item.ConfigMaterial))     sheet.Cell(rowIx, "AW").Value = item.ConfigMaterial;
                    if (!string.IsNullOrEmpty(item.StatusProfile))      sheet.Cell(rowIx, "AX").Value = item.StatusProfile;
                    if (!string.IsNullOrEmpty(item.StatusOfAnObject))   sheet.Cell(rowIx, "AY").Value = item.StatusOfAnObject;
                    if (!string.IsNullOrEmpty(item.StatusWithoutStsno)) sheet.Cell(rowIx, "AZ").Value = item.StatusWithoutStsno;
                    if (!string.IsNullOrEmpty(item.SalesOrg))           sheet.Cell(rowIx, "BA").Value = item.SalesOrg;
                    if (!string.IsNullOrEmpty(item.DistrChannel))       sheet.Cell(rowIx, "BB").Value = item.DistrChannel;
                    if (!string.IsNullOrEmpty(item.Division))           sheet.Cell(rowIx, "BC").Value = item.Division;
                    if (!string.IsNullOrEmpty(item.SalesOffice))        sheet.Cell(rowIx, "BD").Value = item.SalesOffice;
                    if (!string.IsNullOrEmpty(item.SalesGroup))         sheet.Cell(rowIx, "BE").Value = item.SalesGroup;
                    if (!string.IsNullOrEmpty(item.LicenseNo))          sheet.Cell(rowIx, "BF").Value = item.LicenseNo;
                    if (item.BeginGuaranteeC.HasValue)                  sheet.Cell(rowIx, "BG").Value = GenUploadUtils.FormatDate(item.BeginGuaranteeC.Value);
                    if (item.WarrantyEndC.HasValue)                     sheet.Cell(rowIx, "BH").Value = GenUploadUtils.FormatDate(item.WarrantyEndC.Value);
                    if (!string.IsNullOrEmpty(item.MasterWarrantyC))    sheet.Cell(rowIx, "BI").Value = item.MasterWarrantyC;
                    if (item.InheritWarrantyC is true)                  sheet.Cell(rowIx, "BJ").Value = "X";
                    if (item.PassOnWarrntyC is true)                    sheet.Cell(rowIx, "BK").Value = "X";
                    if (item.BeginGuaranteeV.HasValue)                  sheet.Cell(rowIx, "BL").Value = GenUploadUtils.FormatDate(item.BeginGuaranteeV.Value);
                    if (item.WarrantyEndV.HasValue)                     sheet.Cell(rowIx, "BM").Value = GenUploadUtils.FormatDate(item.WarrantyEndV.Value);
                    if (!string.IsNullOrEmpty(item.MasterWarrantyV))    sheet.Cell(rowIx, "BN").Value = item.MasterWarrantyV;
                    if (item.InheritWarrantyV is true)                  sheet.Cell(rowIx, "BO").Value = "X";
                    if (item.PassOnWarrV is true)                       sheet.Cell(rowIx, "BP").Value = "X";
                    if (!string.IsNullOrEmpty(item.Vendor))             sheet.Cell(rowIx, "BQ").Value = item.Vendor;
                    if (!string.IsNullOrEmpty(item.Customer))           sheet.Cell(rowIx, "BR").Value = item.Customer;
                    if (!string.IsNullOrEmpty(item.EndCustomer))        sheet.Cell(rowIx, "BS").Value = item.EndCustomer;
                    if (!string.IsNullOrEmpty(item.CurCustomer))        sheet.Cell(rowIx, "BT").Value = item.CurCustomer;
                    if (!string.IsNullOrEmpty(item.Operator))           sheet.Cell(rowIx, "BU").Value = item.Operator;
                    if (item.DeliveryDate.HasValue)                     sheet.Cell(rowIx, "BV").Value = GenUploadUtils.FormatDate(item.DeliveryDate.Value);
                    rowIx++;
                }
            }
        }


        public void TellEquiCreateAttributes(string jsonPath)
        {
            if (!disposed)
            {
                var sheet = workbook.Worksheets.Worksheet("EQ-Classification");
                sheet.Unprotect();
                var rowIx = 6;

                string jsonContent = File.ReadAllText(jsonPath);
                EquiCreateAttribute[] attributes = JsonSerializer.Deserialize<EquiCreateAttribute[]>(jsonContent)!;
                foreach(var item in attributes)
                {
                    if (!string.IsNullOrEmpty(item.Equipment))          sheet.Cell(rowIx, "A").Value = item.Equipment;
                    if (!string.IsNullOrEmpty(item.Class))              sheet.Cell(rowIx, "B").Value = item.Class;
                    if (!string.IsNullOrEmpty(item.Characteristics))    sheet.Cell(rowIx, "C").Value = item.Characteristics;
                    if (!string.IsNullOrEmpty(item.CharValue))          sheet.Cell(rowIx, "D").Value = item.CharValue;
                    rowIx++;
                }
            }
        }

        public void Save()
        {
            if (!disposed)
            {
                workbook.Save();
            }
        }

        public void Dispose()
        {
            if (!disposed)
            {
                workbook.Dispose();
                disposed = true;
            }
            
        }
    }

}
