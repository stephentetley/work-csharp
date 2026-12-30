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
    
    public class FlocCreateMasterdata
    {
        [JsonPropertyName("functional_location")]
        public required string FunctionalLocation { get; set; }
    
        [JsonPropertyName("description")]
        public required string? Description { get; set; }
        
        [JsonPropertyName("funct_loc_cat")]
        public required string? FunctLocCat { get; set; }
        
        [JsonPropertyName("str_indicator")]
        public required string? StrIndicator { get; set; }
        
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
        
        [JsonPropertyName("acquisition_value")]
        public required decimal? AcquisitionValue { get; set; }
        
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
        
        [JsonPropertyName("location")]
        public required string? Location { get; set; }
        
        [JsonPropertyName("room")]
        public required string? Room { get; set; }
        
        [JsonPropertyName("plant_section")]
        public required string? PlantSection { get; set; }
        
        [JsonPropertyName("work_center")]
        public required string? WorkCenter { get; set; }
        
        [JsonPropertyName("abc_indic")]
        public required string? AbcIndic { get; set; }
        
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
        
        [JsonPropertyName("sup_funct_loc")]
        public required string? SupFunctLoc { get; set; }
        
        [JsonPropertyName("position")]
        public required int? Position { get; set; }
        
        [JsonPropertyName("ref_location")]
        public required string? RefLocation { get; set; }
        
        [JsonPropertyName("installation_allowed")]
        public required bool? InstallationAllowed { get; set; }
        
        [JsonPropertyName("single_inst")]
        public required bool? SingleInst { get; set; }
        
        [JsonPropertyName("construction_type")]
        public required string? ConstructionType { get; set; }
        
        [JsonPropertyName("status_profile")]
        public required string? StatusProfile { get; set; }
        
        [JsonPropertyName("user_status")]
        public required string? UserStatus { get; set; }
        
        [JsonPropertyName("status_of_an_object")]
        public required string? StatusOfAnObject { get; set; }
        
        [JsonPropertyName("status_without_stsno")]
        public required string? StatusWithoutStsno { get; set; }
        
        [JsonPropertyName("begin_guarantee_c")]
        public required DateTime? BeginGuaranteeC { get; set; }
        
        [JsonPropertyName("warranty_end_c")]
        public required DateTime? WarrantyEndC { get; set; }
        
        [JsonPropertyName("master_warranty_c")]
        public required string? MasterWarrantyC { get; set; }
        
        [JsonPropertyName("inherit_warranty_c")]
        public required bool? InheritWarrantyC { get; set; }
        
        [JsonPropertyName("pass_on_warranty_c")]
        public required bool? PassOnWarrantyC { get; set; }
        
        [JsonPropertyName("begin_guarantee_v")]
        public required DateTime? BeginGuaranteeV { get; set; }
        
        [JsonPropertyName("warranty_end_v")]
        public required DateTime? WarrantyEndV { get; set; } 
        
        [JsonPropertyName("master_warranty_v")]
        public required string? MasterWarrantyV { get; set; }
        
        [JsonPropertyName("inherit_warranty_v")]
        public required bool? InheritWarrantyV { get; set; }
        
        [JsonPropertyName("pass_on_warranty_v")]
        public required bool? PassOnWarrantyV { get; set; }
        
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
    }

    public class FlocCreateAddress
    {
        [JsonPropertyName("functional_location")]
        public required string FunctionalLocation { get; set; }
    
        [JsonPropertyName("title")]
        public required string? Title { get; set; }
        
        [JsonPropertyName("name1")]
        public required string? Name1 { get; set; }
        
        [JsonPropertyName("name2")]
        public required string? Name2 { get; set; }
        
        [JsonPropertyName("name3")]
        public required string? Name3 { get; set; }
        
        [JsonPropertyName("name4")]
        public required string? Name4 { get; set; }
        
        [JsonPropertyName("search_term1")]
        public required string? SearchTerm1 { get; set; }
        
        [JsonPropertyName("search_term2")]
        public required string? SearchTerm2 { get; set; }
        
        [JsonPropertyName("co_name")]
        public required string? CoName { get; set; }
        
        [JsonPropertyName("building")]
        public required string? Building { get; set; }

        [JsonPropertyName("floor")]
        public required string? Floor { get; set; }
        
        [JsonPropertyName("room")]
        public required string? Room { get; set; }
        
        [JsonPropertyName("house_no")]
        public required string? HouseNo { get; set; }
        
        [JsonPropertyName("street")]
        public required string? Street { get; set; }
        
        [JsonPropertyName("supplement")]
        public required string? Supplement { get; set; }
        
        [JsonPropertyName("street2")]
        public required string? Street2 { get; set; }
        
        [JsonPropertyName("street3")]
        public required string? Street3 { get; set; }
        
        [JsonPropertyName("street4")]
        public required string? Street4 { get; set; }
        
        [JsonPropertyName("street5")]
        public required string? Street5 { get; set; }
        
        [JsonPropertyName("district")]
        public required string? District { get; set; }
        
        [JsonPropertyName("postal_code")]
        public required string? PostalCode { get; set; }
        
        [JsonPropertyName("city")]
        public required string? City { get; set; }
        
        [JsonPropertyName("other_city")]
        public required string? OtherCity { get; set; }
        
        [JsonPropertyName("country")]
        public required string? Country { get; set; }
        
        [JsonPropertyName("region")]
        public required string? Region { get; set; }
        
        [JsonPropertyName("time_zone")]
        public required string? TimeZone { get; set; }
        
        [JsonPropertyName("tax_jurisdiction")]
        public required string? TaxJurisdiction { get; set; }
        
        [JsonPropertyName("transportation_zone")]
        public required string? TransportationZone { get; set; }
        
        [JsonPropertyName("str_adr_undeliverable")]
        public required string? StrAdrUndeliverable { get; set; }
        
        [JsonPropertyName("structure_group")]
        public required string? StructureGroup { get; set; }
        
        [JsonPropertyName("po_box")]
        public required string? PoBox { get; set; }
        
        [JsonPropertyName("po_box_wo_no")]
        public required bool? PoBoxWoNo { get; set; }
        
        [JsonPropertyName("dlvry_serv_dlvry_no")]
        public required string? DlvryServDlvryNo { get; set; }
        
        [JsonPropertyName("number_of_delivery_service")]
        public required string? NumberOfDeliveryService { get; set; }
        
        [JsonPropertyName("pb_box_postal_code")]
        public required string? PbBoxPostalCode { get; set; }
        
        [JsonPropertyName("po_box_other_city")]
        public required string? PoBoxOtherCity { get; set; }
        
        [JsonPropertyName("po_box_lobby")]
        public required string? PoBoxLobby { get; set; }
        
        [JsonPropertyName("po_box_other_country")]
        public required string? PoBoxOtherCountry { get; set; }
        
        [JsonPropertyName("po_box_undeliverable")]
        public required string? PoBoxUndeliverable { get; set; }
        
        [JsonPropertyName("po_box_other_region")]
        public required string? PoBoxOtherRegion { get; set; }
        
        [JsonPropertyName("company_postal_code")]
        public required string? CompanyPostalCode { get; set; }
        
        [JsonPropertyName("comments")]
        public required string? Comments { get; set; }
    }


    public class FlocCreateAttribute
    {
        [JsonPropertyName("functional_location")]
        public required string FunctionalLocation { get; set; }
        
        [JsonPropertyName("class")]
        public required string Class { get; set; }
        
        [JsonPropertyName("characteristics")]
        public required string Characteristics { get; set; }
        
        [JsonPropertyName("char_value")]
        public required string? CharValue { get; set; }
    }


    public class FlocCreateWriter : IDisposable
    {

        private readonly XLWorkbook workbook;
        private bool disposed;


        public FlocCreateWriter(AppSettings appSettings, string destPath)
        {

            var uploadTemplatePath = appSettings.FlocCreateTemplatePath;
            File.Copy(uploadTemplatePath, destPath, true);
            
            workbook = new XLWorkbook(destPath);
            disposed = false;
        }

        public void TellFlocCreateMasterdata(string jsonPath)
        {
            if (!disposed)
            {
                var sheet = workbook.Worksheets.Worksheet("FLOC-Functional Location");
                sheet.Unprotect();
                var rowIx = 6;

                string jsonContent = File.ReadAllText(jsonPath);
                FlocCreateMasterdata[] masterdata = JsonSerializer.Deserialize<FlocCreateMasterdata[]>(jsonContent)!;
                foreach(var item in masterdata)
                {
                    if (!string.IsNullOrEmpty(item.FunctionalLocation)) sheet.Cell(rowIx, "A").Value = item.FunctionalLocation;
                    if (!string.IsNullOrEmpty(item.Description))        sheet.Cell(rowIx, "B").Value = item.Description;
                    if (!string.IsNullOrEmpty(item.FunctLocCat))        sheet.Cell(rowIx, "C").Value = item.FunctLocCat;
                    if (!string.IsNullOrEmpty(item.StrIndicator))       sheet.Cell(rowIx, "D").Value = item.StrIndicator;
                    if (item.Inactive is true)                          sheet.Cell(rowIx, "E").Value = "X";
                    if (!string.IsNullOrEmpty(item.ObjectType))         sheet.Cell(rowIx, "F").Value = item.ObjectType;
                    if (!string.IsNullOrEmpty(item.AuthorizGroup))      sheet.Cell(rowIx, "G").Value = item.AuthorizGroup;
                    if (item.GrossWeight is not null)                   sheet.Cell(rowIx, "H").Value = item.GrossWeight;
                    if (!string.IsNullOrEmpty(item.UnitOfWeight))       sheet.Cell(rowIx, "I").Value = item.UnitOfWeight;
                    if (!string.IsNullOrEmpty(item.InventoryNo))        sheet.Cell(rowIx, "J").Value = item.InventoryNo;
                    if (!string.IsNullOrEmpty(item.SizeDimens))         sheet.Cell(rowIx, "K").Value = item.SizeDimens;
                    if (item.StartUpDate.HasValue)                      sheet.Cell(rowIx, "L").Value = GenUploadUtils.FormatDate(item.StartUpDate.Value);
                    if (item.AcquisitionValue is not null)              sheet.Cell(rowIx, "M").Value = item.AcquisitionValue;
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
                    if (!string.IsNullOrEmpty(item.Location))           sheet.Cell(rowIx, "X").Value = item.Location;
                    if (!string.IsNullOrEmpty(item.Room))               sheet.Cell(rowIx, "Y").Value = item.Room;
                    if (!string.IsNullOrEmpty(item.PlantSection))       sheet.Cell(rowIx, "Z").Value = item.PlantSection;
                    if (!string.IsNullOrEmpty(item.WorkCenter))         sheet.Cell(rowIx, "AA").Value = item.WorkCenter;
                    if (!string.IsNullOrEmpty(item.AbcIndic))           sheet.Cell(rowIx, "AB").Value = item.AbcIndic;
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
                    if (!string.IsNullOrEmpty(item.SupFunctLoc))        sheet.Cell(rowIx, "AP").Value = item.SupFunctLoc;
                    if (item.Position is not null)                      sheet.Cell(rowIx, "AQ").Value = GenUploadUtils.ZeroPad4(item.Position.Value);
                    if (!string.IsNullOrEmpty(item.RefLocation))        sheet.Cell(rowIx, "AR").Value = item.RefLocation;
                    if (item.AcquisitionValue is not null)              sheet.Cell(rowIx, "AS").Value = item.AcquisitionValue;
                    if (item.SingleInst is true)                        sheet.Cell(rowIx, "AT").Value = "X";
                    if (!string.IsNullOrEmpty(item.ConstructionType))   sheet.Cell(rowIx, "AU").Value = item.ConstructionType;
                    if (!string.IsNullOrEmpty(item.StatusProfile))      sheet.Cell(rowIx, "AV").Value = item.StatusProfile;
                    if (!string.IsNullOrEmpty(item.UserStatus))         sheet.Cell(rowIx, "AW").Value = item.UserStatus;
                    if (!string.IsNullOrEmpty(item.StatusOfAnObject))   sheet.Cell(rowIx, "AX").Value = item.StatusOfAnObject;
                    if (!string.IsNullOrEmpty(item.StatusWithoutStsno)) sheet.Cell(rowIx, "AY").Value = item.StatusWithoutStsno;
                    if (item.BeginGuaranteeC.HasValue)                  sheet.Cell(rowIx, "AZ").Value = GenUploadUtils.FormatDate(item.BeginGuaranteeC.Value);
                    if (item.WarrantyEndC.HasValue)                     sheet.Cell(rowIx, "BA").Value = GenUploadUtils.FormatDate(item.WarrantyEndC.Value);
                    if (!string.IsNullOrEmpty(item.MasterWarrantyC))    sheet.Cell(rowIx, "BB").Value = item.MasterWarrantyC;
                    if (item.InheritWarrantyC is true)                  sheet.Cell(rowIx, "BC").Value = "X";
                    if (item.PassOnWarrantyC is true)                   sheet.Cell(rowIx, "BD").Value = "X";
                    if (item.BeginGuaranteeV.HasValue)                  sheet.Cell(rowIx, "BE").Value = GenUploadUtils.FormatDate(item.BeginGuaranteeV.Value);
                    if (item.WarrantyEndV.HasValue)                     sheet.Cell(rowIx, "BF").Value = GenUploadUtils.FormatDate(item.WarrantyEndV.Value);
                    if (!string.IsNullOrEmpty(item.MasterWarrantyV))    sheet.Cell(rowIx, "BG").Value = item.MasterWarrantyV;
                    if (item.InheritWarrantyV is true)                  sheet.Cell(rowIx, "BH").Value = "X";
                    if (item.PassOnWarrantyV is true)                   sheet.Cell(rowIx, "BI").Value = "X";
                    if (!string.IsNullOrEmpty(item.SalesOrg))           sheet.Cell(rowIx, "BJ").Value = item.SalesOrg;
                    if (!string.IsNullOrEmpty(item.DistrChannel))       sheet.Cell(rowIx, "BK").Value = item.DistrChannel;
                    if (!string.IsNullOrEmpty(item.Division))           sheet.Cell(rowIx, "BL").Value = item.Division;
                    if (!string.IsNullOrEmpty(item.SalesOffice))        sheet.Cell(rowIx, "BM").Value = item.SalesOffice;
                    if (!string.IsNullOrEmpty(item.SalesGroup))         sheet.Cell(rowIx, "BN").Value = item.SalesGroup;
                    rowIx++;
                }
            }
        }

        public void TellFlocCreateAddresses(string jsonPath)
        {
            if (!disposed)
            {
                var sheet = workbook.Worksheets.Worksheet("FLOC - Address Maintenance");
                sheet.Unprotect();
                var rowIx = 6;

                string jsonContent = File.ReadAllText(jsonPath);
                FlocCreateAddress[] addresses = JsonSerializer.Deserialize<FlocCreateAddress[]>(jsonContent)!;
                foreach(var item in addresses)
                {
                    if (!string.IsNullOrEmpty(item.FunctionalLocation)) sheet.Cell(rowIx, "A").Value = item.FunctionalLocation;
                    if (!string.IsNullOrEmpty(item.Title))              sheet.Cell(rowIx, "B").Value = item.Title;
                    if (!string.IsNullOrEmpty(item.Name1))              sheet.Cell(rowIx, "C").Value = item.Name1;
                    if (!string.IsNullOrEmpty(item.Name2))              sheet.Cell(rowIx, "D").Value = item.Name2;
                    if (!string.IsNullOrEmpty(item.Name3))              sheet.Cell(rowIx, "E").Value = item.Name3;
                    if (!string.IsNullOrEmpty(item.Name4))              sheet.Cell(rowIx, "F").Value = item.Name4;
                    if (!string.IsNullOrEmpty(item.SearchTerm1))        sheet.Cell(rowIx, "G").Value = item.SearchTerm1;
                    if (!string.IsNullOrEmpty(item.SearchTerm2))        sheet.Cell(rowIx, "H").Value = item.SearchTerm2;
                    if (!string.IsNullOrEmpty(item.CoName))             sheet.Cell(rowIx, "I").Value = item.CoName;
                    if (!string.IsNullOrEmpty(item.Building))           sheet.Cell(rowIx, "J").Value = item.Building;
                    if (!string.IsNullOrEmpty(item.Floor))              sheet.Cell(rowIx, "K").Value = item.Floor;
                    if (!string.IsNullOrEmpty(item.Room))               sheet.Cell(rowIx, "L").Value = item.Room;
                    if (!string.IsNullOrEmpty(item.HouseNo))            sheet.Cell(rowIx, "M").Value = item.HouseNo;
                    if (!string.IsNullOrEmpty(item.Street))             sheet.Cell(rowIx, "N").Value = item.Street;
                    if (!string.IsNullOrEmpty(item.Supplement))         sheet.Cell(rowIx, "O").Value = item.Supplement;
                    if (!string.IsNullOrEmpty(item.Street2))            sheet.Cell(rowIx, "P").Value = item.Street2;
                    if (!string.IsNullOrEmpty(item.Street3))            sheet.Cell(rowIx, "Q").Value = item.Street3;
                    if (!string.IsNullOrEmpty(item.Street4))            sheet.Cell(rowIx, "R").Value = item.Street4;
                    if (!string.IsNullOrEmpty(item.Street5))            sheet.Cell(rowIx, "S").Value = item.Street5;
                    if (!string.IsNullOrEmpty(item.District))           sheet.Cell(rowIx, "T").Value = item.District;
                    if (!string.IsNullOrEmpty(item.PostalCode))         sheet.Cell(rowIx, "U").Value = item.PostalCode;
                    if (!string.IsNullOrEmpty(item.City))               sheet.Cell(rowIx, "V").Value = item.City;
                    if (!string.IsNullOrEmpty(item.OtherCity))          sheet.Cell(rowIx, "W").Value = item.OtherCity;
                    if (!string.IsNullOrEmpty(item.Country))            sheet.Cell(rowIx, "X").Value = item.Country;
                    if (!string.IsNullOrEmpty(item.Region))             sheet.Cell(rowIx, "Y").Value = item.Region;
                    if (!string.IsNullOrEmpty(item.TimeZone))           sheet.Cell(rowIx, "Z").Value = item.TimeZone;
                    if (!string.IsNullOrEmpty(item.TaxJurisdiction))    sheet.Cell(rowIx, "AA").Value = item.TaxJurisdiction;
                    if (!string.IsNullOrEmpty(item.TransportationZone)) sheet.Cell(rowIx, "AB").Value = item.TransportationZone;
                    if (!string.IsNullOrEmpty(item.StrAdrUndeliverable))        sheet.Cell(rowIx, "AC").Value = item.StrAdrUndeliverable;
                    if (!string.IsNullOrEmpty(item.StructureGroup))     sheet.Cell(rowIx, "AD").Value = item.StructureGroup;
                    if (!string.IsNullOrEmpty(item.PoBox))              sheet.Cell(rowIx, "AE").Value = item.PoBox;
                    if (item.PoBoxWoNo is true)                         sheet.Cell(rowIx, "AF").Value = "X";
                    if (!string.IsNullOrEmpty(item.DlvryServDlvryNo))   sheet.Cell(rowIx, "AG").Value = item.DlvryServDlvryNo;
                    if (!string.IsNullOrEmpty(item.NumberOfDeliveryService))       sheet.Cell(rowIx, "AH").Value = item.NumberOfDeliveryService;
                    if (!string.IsNullOrEmpty(item.PbBoxPostalCode))    sheet.Cell(rowIx, "AI").Value = item.PbBoxPostalCode;
                    if (!string.IsNullOrEmpty(item.PoBoxOtherCity))     sheet.Cell(rowIx, "AJ").Value = item.PoBoxOtherCity;
                    if (!string.IsNullOrEmpty(item.PoBoxLobby))         sheet.Cell(rowIx, "AK").Value = item.PoBoxLobby;
                    if (!string.IsNullOrEmpty(item.PoBoxOtherCountry))  sheet.Cell(rowIx, "AL").Value = item.PoBoxOtherCity;
                    if (!string.IsNullOrEmpty(item.PoBoxUndeliverable)) sheet.Cell(rowIx, "AM").Value = item.PoBoxUndeliverable;
                    if (!string.IsNullOrEmpty(item.PoBoxOtherRegion))   sheet.Cell(rowIx, "AN").Value = item.PoBoxOtherRegion;
                    if (!string.IsNullOrEmpty(item.CompanyPostalCode))  sheet.Cell(rowIx, "AO").Value = item.CompanyPostalCode;
                    if (!string.IsNullOrEmpty(item.Comments))           sheet.Cell(rowIx, "AP").Value = item.Comments;
                    rowIx++;
                }
            }
        }

        public void TellFlocCreateAttributes(string jsonPath)
        {
            if (!disposed)
            {
                var sheet = workbook.Worksheets.Worksheet("FLOC-Classification");
                sheet.Unprotect();
                var rowIx = 6;

                string jsonContent = File.ReadAllText(jsonPath);
                FlocCreateAttribute[] attributes = JsonSerializer.Deserialize<FlocCreateAttribute[]>(jsonContent)!;
                foreach(var item in attributes)
                {
                    if (!string.IsNullOrEmpty(item.FunctionalLocation)) sheet.Cell(rowIx, "A").Value = item.FunctionalLocation;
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


    public static class FlocCreate
    {
        public static void WriteFlocCreateUpload(SqliteConnection conn, AppSettings appSettings, string outputFolder, string? nameRoot)
        {
            string MakeOutputName(){
                if (nameRoot is string root)
                {
                    var name1 = $"{root}_FLOC_CREATE.xlsx";
                    return Path.Combine(outputFolder, name1);
                }
                else
                {
                    var name1 =  $"FLOC_CREATE.xlsx";
                    return Path.Combine(outputFolder, name1);
                }
            };
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT max(functional_location) FROM floc_create_functional_location;";
            if (cmd.ExecuteScalar() is string maxFloc)
            {
                var uploadTemplatePath = appSettings.FlocCreateTemplatePath;

                var dest = MakeOutputName();
                GenExcelUpload1(conn, uploadTemplatePath, dest);
            }
            else
            {
                Console.WriteLine($"FlocCreate - empty");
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
                FROM floc_create_change_request_header t;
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
                FROM floc_create_change_request_notes t;
                """;
            ws = wb.Worksheets.Worksheet("Change Request Header");
            ws.Unprotect();
            using var cmd2 = new SqliteCommand(query, conn);
            var reader2 = cmd2.ExecuteReader();
            row = 5;
            while (reader2.Read())
            {
                if (!reader2.IsDBNull(0)) ws.Cell(row, "A").Value = reader2.GetString(0);   // usmd_note
                row++;
            };

            // "FLOC-Functional Location" tab
            query = $"""
                SELECT 
                    t.functional_location,
                    t.floc_description,
                    t.category,
                    t.str_indicator,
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
                    t.manuf_serial_no,
                    t.manuf_country,
                    t.construct_year,
                    t.construct_mth,
                    t.maint_plant,
                    t.location, 
                    t.room,
                    t.plant_section,
                    t.work_center,
                    t.abc_indic,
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
                    t.sup_funct_loc,
                    t.position,
                    t.ref_location,
                    t.installation_allowed,
                    t.single_inst,
                    t.construction_type,
                    t.status_profile,
                    t.user_status,
                    t.status_of_an_object,
                    t.status_without_stsno,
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
                    t.sales_org,
                    t.distr_channel,
                    t.division,
                    t.sales_office,
                    t.sales_group
                FROM floc_create_functional_location t
                ORDER BY t.functional_location;
                """;
            ws = wb.Worksheets.Worksheet("FLOC-Functional Location");
            ws.Unprotect();
            using var cmd3 = new SqliteCommand(query, conn);
            var reader3 = cmd3.ExecuteReader();
            row = 6;
            while (reader3.Read())
            {
                if (!reader3.IsDBNull(0)) ws.Cell(row, "A").Value = reader3.GetString(0);   // Functional Location
                if (!reader3.IsDBNull(1)) ws.Cell(row, "B").Value = reader3.GetString(1);   // Description
                if (!reader3.IsDBNull(2)) ws.Cell(row, "C").Value = reader3.GetString(2);   // FunctLocCat
                if (!reader3.IsDBNull(3)) ws.Cell(row, "D").Value = reader3.GetString(3);   // StrIndicator
                if (!reader3.IsDBNull(4)) ws.Cell(row, "E").Value = reader3.GetString(4);   // Inactive
                if (!reader3.IsDBNull(5)) ws.Cell(row, "F").Value = reader3.GetString(5);   // Object type
                if (!reader3.IsDBNull(6)) ws.Cell(row, "G").Value = reader3.GetString(6);   // AuthorizGroup
                if (!reader3.IsDBNull(7)) ws.Cell(row, "H").Value = reader3.GetDecimal(7);   // Gross Weight
                if (!reader3.IsDBNull(8)) ws.Cell(row, "I").Value = reader3.GetString(8);   // Unit of weight
                if (!reader3.IsDBNull(9)) ws.Cell(row, "J").Value = reader3.GetString(9);   // Inventory no
                if (!reader3.IsDBNull(10)) ws.Cell(row, "K").Value = reader3.GetString(10);   // Size/dimens
                if (!reader3.IsDBNull(11)) ws.Cell(row, "L").Value = reader3.GetString(11);   // Start-up date
                if (!reader3.IsDBNull(12)) ws.Cell(row, "M").Value = reader3.GetDecimal(12);   // AcquisitionValue
                if (!reader3.IsDBNull(13)) ws.Cell(row, "N").Value = reader3.GetString(13);   // Currency
                if (!reader3.IsDBNull(14)) ws.Cell(row, "O").Value = reader3.GetString(14);   // Acquistion date
                if (!reader3.IsDBNull(15)) ws.Cell(row, "P").Value = reader3.GetString(15);   // Manufacturer
                if (!reader3.IsDBNull(16)) ws.Cell(row, "Q").Value = reader3.GetString(16);   // Model number
                if (!reader3.IsDBNull(17)) ws.Cell(row, "R").Value = reader3.GetString(17);   // ManufPartNo
                if (!reader3.IsDBNull(18)) ws.Cell(row, "S").Value = reader3.GetString(18);   // ManufSerialNo
                if (!reader3.IsDBNull(19)) ws.Cell(row, "T").Value = reader3.GetString(19);   // ManufCountry
                if (!reader3.IsDBNull(20)) ws.Cell(row, "U").Value = reader3.GetString(20);   // ConstructYear
                if (!reader3.IsDBNull(21)) ws.Cell(row, "V").Value = reader3.GetString(21);   // ConstructMth
                if (!reader3.IsDBNull(22)) ws.Cell(row, "W").Value = reader3.GetString(22);   // MaintPlant
                if (!reader3.IsDBNull(23)) ws.Cell(row, "X").Value = reader3.GetString(26);   // Location
                if (!reader3.IsDBNull(24)) ws.Cell(row, "Y").Value = reader3.GetString(24);   // Room
                if (!reader3.IsDBNull(25)) ws.Cell(row, "Z").Value = reader3.GetString(25);   // Plant section
                if (!reader3.IsDBNull(26)) ws.Cell(row, "AA").Value = reader3.GetString(26);   // Work center
                if (!reader3.IsDBNull(27)) ws.Cell(row, "AB").Value = reader3.GetString(27);   // ABC indic
                if (!reader3.IsDBNull(28)) ws.Cell(row, "AC").Value = reader3.GetString(28);   // Sort field
                if (!reader3.IsDBNull(29)) ws.Cell(row, "AD").Value = reader3.GetString(29);   // Business Area
                if (!reader3.IsDBNull(30)) ws.Cell(row, "AE").Value = reader3.GetString(30);   // Asset
                if (!reader3.IsDBNull(31)) ws.Cell(row, "AF").Value = reader3.GetString(31);   // Sub-number
                if (!reader3.IsDBNull(32)) ws.Cell(row, "AG").Value = reader3.GetString(32);   // Cost Center
                if (!reader3.IsDBNull(33)) ws.Cell(row, "AH").Value = reader3.GetString(33);   // WBS Element
                if (!reader3.IsDBNull(34)) ws.Cell(row, "AI").Value = reader3.GetString(34);   // StandgOrder
                if (!reader3.IsDBNull(35)) ws.Cell(row, "AJ").Value = reader3.GetString(35);   // SettlementOrder
                if (!reader3.IsDBNull(36)) ws.Cell(row, "AK").Value = reader3.GetString(36);   // Planning plant
                if (!reader3.IsDBNull(37)) ws.Cell(row, "AL").Value = reader3.GetString(37);   // Planner group
                if (!reader3.IsDBNull(38)) ws.Cell(row, "AM").Value = reader3.GetString(38);   // Main WorkCtr
                if (!reader3.IsDBNull(39)) ws.Cell(row, "AN").Value = reader3.GetString(39);   // Plnt WorkCenter
                if (!reader3.IsDBNull(40)) ws.Cell(row, "AO").Value = reader3.GetString(40);   // Catalog profile
                if (!reader3.IsDBNull(41)) ws.Cell(row, "AP").Value = reader3.GetString(41);   // SupFunctLoc
                if (!reader3.IsDBNull(42)) ws.Cell(row, "AQ").Value = reader3.GetString(42);   // Position
                if (!reader3.IsDBNull(43)) ws.Cell(row, "AR").Value = reader3.GetString(43);   // Ref. Location
                if (!reader3.IsDBNull(44)) ws.Cell(row, "AS").Value = reader3.GetString(44);   // Installation Allowed
                if (!reader3.IsDBNull(45)) ws.Cell(row, "AT").Value = reader3.GetString(45);   // Single Inst.
                if (!reader3.IsDBNull(46)) ws.Cell(row, "AU").Value = reader3.GetString(46);   // Construction type
                if (!reader3.IsDBNull(47)) ws.Cell(row, "AV").Value = reader3.GetString(47);   // Status Profile
                if (!reader3.IsDBNull(48)) ws.Cell(row, "AW").Value = reader3.GetString(48);   // User Status
                if (!reader3.IsDBNull(49)) ws.Cell(row, "AX").Value = reader3.GetString(49);   // Status of an object
                if (!reader3.IsDBNull(50)) ws.Cell(row, "AY").Value = reader3.GetString(50);   // Status without stsno
                if (!reader3.IsDBNull(51)) ws.Cell(row, "AZ").Value = reader3.GetString(51);   // Begin guarantee(C)
                if (!reader3.IsDBNull(52)) ws.Cell(row, "BA").Value = reader3.GetString(52);   // Warranty end(C)
                if (!reader3.IsDBNull(53)) ws.Cell(row, "BB").Value = reader3.GetString(53);   // Master Warranty(C)
                if (!reader3.IsDBNull(54)) ws.Cell(row, "BC").Value = reader3.GetString(54);   // InheritWarranty(C)
                if (!reader3.IsDBNull(55)) ws.Cell(row, "BD").Value = reader3.GetString(55);   // Pass on warranty(C)
                if (!reader3.IsDBNull(56)) ws.Cell(row, "BE").Value = reader3.GetString(56);   // Begin guarantee(V)
                if (!reader3.IsDBNull(57)) ws.Cell(row, "BF").Value = reader3.GetString(57);   // Warranty end(V)
                if (!reader3.IsDBNull(58)) ws.Cell(row, "BG").Value = reader3.GetString(58);   // Master Warranty(V)
                if (!reader3.IsDBNull(59)) ws.Cell(row, "BH").Value = reader3.GetString(59);   // InheritWarranty(V)
                if (!reader3.IsDBNull(60)) ws.Cell(row, "BI").Value = reader3.GetString(60);   // Pass on warranty(V)
                if (!reader3.IsDBNull(61)) ws.Cell(row, "BJ").Value = reader3.GetString(61);   // Sales Org
                if (!reader3.IsDBNull(62)) ws.Cell(row, "BK").Value = reader3.GetString(62);   // Distr. Channel
                if (!reader3.IsDBNull(63)) ws.Cell(row, "BL").Value = reader3.GetString(63);   // Division
                if (!reader3.IsDBNull(64)) ws.Cell(row, "BM").Value = reader3.GetString(64);   // Sales Office
                if (!reader3.IsDBNull(65)) ws.Cell(row, "BN").Value = reader3.GetString(65);   // Sales Group
                row++;
            };
            
            // 'FLOC - Address Maintenance' tab
            query = 
                $"""
                SELECT 
                    t.functional_location,
                    t.title,
                    t.name1,
                    t.name2,
                    t.name3,
                    t.name4,
                    t.search_term1,
                    t.search_term2,
                    t.c_o_name,
                    t.building,
                    t.floor,
                    t.room,
                    t.house_no,
                    t.street,
                    t.supplement,
                    t.street2,
                    t.street3,
                    t.street4,
                    t.street5,
                    t.district,
                    t.postal_code,
                    t.city,
                    t.other_city,
                    t.country,
                    t.region,
                    t.time_zone,
                    t.tax_jurisdiction,
                    t.transportation_zone,
                    t.stradr_undeliverable,
                    t.structure_group,
                    t.po_box,
                    t.po_box_w_o_no,
                    t.dlvry_serv_dlvry_no,
                    t.number_of_delivery_service,
                    t.pb_box_postal_code,
                    t.po_box_other_city,
                    t.po_box_lobby,
                    t.po_box_other_country,
                    t.po_box_undeliverable,
                    t.po_box_other_region,
                    t.company_postal_code,
                    t.comments
                FROM floc_create_address_maintenance t
                """;
            ws = wb.Worksheets.Worksheet("FLOC - Address Maintenance");
            ws.Unprotect();
            using var cmd4 = new SqliteCommand(query, conn);
            var reader4 = cmd4.ExecuteReader();
            row = 6;
            while (reader4.Read())
            {
                if (!reader4.IsDBNull(0)) ws.Cell(row, "A").Value = reader4.GetString(0);   // Functional Location
                if (!reader4.IsDBNull(1)) ws.Cell(row, "B").Value = reader4.GetString(1);   // Title
                if (!reader4.IsDBNull(2)) ws.Cell(row, "C").Value = reader4.GetString(2);   // Name1
                if (!reader4.IsDBNull(3)) ws.Cell(row, "D").Value = reader4.GetString(3);   // Name2
                if (!reader4.IsDBNull(4)) ws.Cell(row, "E").Value = reader4.GetString(4);   // Name3
                if (!reader4.IsDBNull(5)) ws.Cell(row, "F").Value = reader4.GetString(5);   // Name4
                if (!reader4.IsDBNull(6)) ws.Cell(row, "G").Value = reader4.GetString(6);   // Search Term1
                if (!reader4.IsDBNull(7)) ws.Cell(row, "H").Value = reader4.GetString(7);   // Search Term 2
                if (!reader4.IsDBNull(8)) ws.Cell(row, "I").Value = reader4.GetString(8);   // C/O Name
                if (!reader4.IsDBNull(9)) ws.Cell(row, "J").Value = reader4.GetString(9);   // Building
                if (!reader4.IsDBNull(10)) ws.Cell(row, "K").Value = reader4.GetString(10);   // Floor
                if (!reader4.IsDBNull(11)) ws.Cell(row, "L").Value = reader4.GetString(11);   // Room
                if (!reader4.IsDBNull(12)) ws.Cell(row, "M").Value = reader4.GetString(12);   // House No.
                if (!reader4.IsDBNull(13)) ws.Cell(row, "N").Value = reader4.GetString(13);   // Street
                if (!reader4.IsDBNull(14)) ws.Cell(row, "O").Value = reader4.GetString(14);   // Supplement
                if (!reader4.IsDBNull(15)) ws.Cell(row, "P").Value = reader4.GetString(15);   // Street2
                if (!reader4.IsDBNull(16)) ws.Cell(row, "Q").Value = reader4.GetString(16);   // Street3
                if (!reader4.IsDBNull(17)) ws.Cell(row, "R").Value = reader4.GetString(17);   // Street4
                if (!reader4.IsDBNull(18)) ws.Cell(row, "S").Value = reader4.GetString(18);   // Street5
                if (!reader4.IsDBNull(19)) ws.Cell(row, "T").Value = reader4.GetString(19);   // District
                if (!reader4.IsDBNull(20)) ws.Cell(row, "U").Value = reader4.GetString(20);   // Postal Code
                if (!reader4.IsDBNull(21)) ws.Cell(row, "V").Value = reader4.GetString(21);   // City
                if (!reader4.IsDBNull(22)) ws.Cell(row, "W").Value = reader4.GetString(22);   // Other City
                if (!reader4.IsDBNull(23)) ws.Cell(row, "X").Value = reader4.GetString(23);   // Country
                if (!reader4.IsDBNull(24)) ws.Cell(row, "Y").Value = reader4.GetString(24);   // Region
                if (!reader4.IsDBNull(25)) ws.Cell(row, "Z").Value = reader4.GetString(25);   // Time Zone
                if (!reader4.IsDBNull(26)) ws.Cell(row, "AA").Value = reader4.GetString(26);   // Tax Jurisdiction
                if (!reader4.IsDBNull(27)) ws.Cell(row, "AB").Value = reader4.GetString(27);   // Transportation Zone
                if (!reader4.IsDBNull(28)) ws.Cell(row, "AC").Value = reader4.GetString(28);   // StrAdr Undeliverable
                if (!reader4.IsDBNull(29)) ws.Cell(row, "AD").Value = reader4.GetString(29);   // Structure Group
                if (!reader4.IsDBNull(30)) ws.Cell(row, "AE").Value = reader4.GetString(30);   // PO Box
                if (!reader4.IsDBNull(31)) ws.Cell(row, "AF").Value = reader4.GetString(31);   // PO Box w/o No.
                if (!reader4.IsDBNull(32)) ws.Cell(row, "AG").Value = reader4.GetString(32);   // Dlvry Serv/Dlvry No
                if (!reader4.IsDBNull(33)) ws.Cell(row, "AH").Value = reader4.GetString(33);   // Number of Delivery Service
                if (!reader4.IsDBNull(34)) ws.Cell(row, "AI").Value = reader4.GetString(34);   // PB Box Postal Code
                if (!reader4.IsDBNull(35)) ws.Cell(row, "AJ").Value = reader4.GetString(35);   // PO Box Other City
                if (!reader4.IsDBNull(36)) ws.Cell(row, "AK").Value = reader4.GetString(36);   // PO Box Lobby
                if (!reader4.IsDBNull(37)) ws.Cell(row, "AL").Value = reader4.GetString(37);   // PO Box Other Country
                if (!reader4.IsDBNull(38)) ws.Cell(row, "AM").Value = reader4.GetString(38);   // PO Box Undeleverable
                if (!reader4.IsDBNull(39)) ws.Cell(row, "AN").Value = reader4.GetString(39);   // PO Box Other Region
                if (!reader4.IsDBNull(40)) ws.Cell(row, "AO").Value = reader4.GetString(40);   // Company Postal Code
                if (!reader4.IsDBNull(41)) ws.Cell(row, "AP").Value = reader4.GetString(41);   // Comments
                row++;
            };

            // 'FLOC-Classification' tab
            query = 
                $"""
                SELECT 
                    t.functional_location,
                    t.class,
                    t.characteristics,
                    t.char_value
                FROM floc_create_classification t
                """;
            ws = wb.Worksheets.Worksheet("FLOC-Classification");
            ws.Unprotect();
            using var cmd5 = new SqliteCommand(query, conn);
            var reader5 = cmd5.ExecuteReader();
            row = 6;
            while (reader5.Read())
            {
                if (!reader5.IsDBNull(0)) ws.Cell(row, "A").Value = reader5.GetString(0);   // Functional Location
                if (!reader5.IsDBNull(1)) ws.Cell(row, "B").Value = reader5.GetString(1);   // Class
                if (!reader5.IsDBNull(2)) ws.Cell(row, "C").Value = reader5.GetString(2);   // Characteristics
                if (!reader5.IsDBNull(3)) ws.Cell(row, "D").Value = reader5.GetString(3);   // Char Value
                row++;
            };
            wb.Save();
        }

    }
}
