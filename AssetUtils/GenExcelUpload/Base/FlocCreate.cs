//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//

using System.Text.Json;
using System.Text.Json.Serialization;
using ClosedXML.Excel;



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

}

