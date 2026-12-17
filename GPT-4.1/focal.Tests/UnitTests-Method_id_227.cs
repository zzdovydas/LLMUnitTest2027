using Xunit;

namespace focal.Tests
{
    public class Method_id_227Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetExcelConStrWithXlsExtensionReturnsJetOleDbConnectionString() { var filePath = "C:\\test.xls"; var expected = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\test.xls;Extended Properties='Excel 8.0;HDR=Yes;'"; var result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void GetExcelConStrWithXlsxExtensionReturnsAceOleDbConnectionString() { var filePath = "C:\\test.xlsx"; var expected = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\test.xlsx;Extended Properties = 'Excel 12.0 Xml;HDR=YES;'"; var result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void GetExcelConStrWithUnknownExtensionReturnsEmptyString() { var filePath = "C:\\file.csv"; var result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }
[Fact] public void GetExcelConStrWithUpperCaseExtensionReturnsEmptyString() { var filePath = "C:\\file.XLS"; var result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }

    }
}
