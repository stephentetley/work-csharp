//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//



namespace AssetUtils.GenExcelUpload.Base 
{

    public class AppSettings
    {
        public required string TemplateFolder { get; set; }
        public required string FlocCreateTemplate { get; set; }
        public required string FlocChangeTemplate { get; set; }
        public required string EquiCreateTemplate { get; set; }
        public required string EquiChangeTemplate { get; set; }

        public string FlocCreateTemplatePath => Path.Combine(TemplateFolder, FlocCreateTemplate);
        public string FlocChangeTemplatePath => Path.Combine(TemplateFolder, FlocChangeTemplate);
        public string EquiCreateTemplatePath => Path.Combine(TemplateFolder, EquiCreateTemplate);
        public string EquiChangeTemplatePath => Path.Combine(TemplateFolder, EquiChangeTemplate);
    }

}
