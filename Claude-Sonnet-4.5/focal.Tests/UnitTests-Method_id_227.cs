using Xunit;

namespace focal.Tests
{
    public class Method_id_227Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestXlsExtensionReturnsJetProvider() { string filePath = "test.xls"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=test.xls;Extended Properties='Excel 8.0;HDR=Yes;'", result); }
[Fact] public void TestXlsxExtensionReturnsAceProvider() { string filePath = "test.xlsx"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=test.xlsx;Extended Properties = 'Excel 12.0 Xml;HDR=YES;'", result); }
[Fact] public void TestOtherExtensionReturnsEmptyString() { string filePath = "test.txt"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }
[Fact] public void TestNoExtensionReturnsEmptyString() { string filePath = "testfile"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }
[Fact] public void TestXlsUppercaseExtensionReturnsEmptyString() { string filePath = "test.XLS"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }
[Fact] public void TestXlsxUppercaseExtensionReturnsEmptyString() { string filePath = "test.XLSX"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }
[Fact] public void TestFilePathWithDirectoryAndXlsExtension() { string filePath = "C:\\folder\\test.xls"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\folder\\test.xls;Extended Properties='Excel 8.0;HDR=Yes;'", result); }
[Fact] public void TestFilePathWithDirectoryAndXlsxExtension() { string filePath = "C:\\folder\\test.xlsx"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\folder\\test.xlsx;Extended Properties = 'Excel 12.0 Xml;HDR=YES;'", result); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string filePath = ""; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }

    }
}
