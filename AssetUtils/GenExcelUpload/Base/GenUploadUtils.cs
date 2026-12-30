//
// Copyright 2026 Stephen Tetley
// 
// Use of this source code is governed by the Apache 2.0 license
// that can be found in the LICENSE file.
//



using System.Net.NetworkInformation;

namespace AssetUtils.GenExcelUpload.Base 
{

    public static class GenUploadUtils
    {
        public static string FormatBool(bool b)
        {
            return (b) ? "X" : "";
        }

        public static string FormatDate(DateTime dt)
        {
            return dt.ToString("dd.MM.yyyy");
        }

        public static string ZeroPad2(int i)
        {
            return i.ToString("D2");
        }

        public static string ZeroPad4(int i)
        {
            return i.ToString("D4");
        }

    }

}
