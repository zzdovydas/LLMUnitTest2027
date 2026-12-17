using Xunit;

namespace focal.Tests
{
    public class Method_id_227Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetExcelConStrXlsExtensionReturnsCorrectString() { string filePath = "C:\\path\\to\\document.xls"; string expected = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={filePath};Extended Properties='Excel 8.0;HDR=Yes;'"; string actual = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, actual); }
[Fact] public void TestGetExcelConStrXlsxExtensionReturnsCorrectString() { string filePath = "C:\\path\\to\\spreadsheet.xlsx"; string expected = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filePath};Extended Properties = 'Excel 12.0 Xml;HDR=YES;'"; string actual = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, actual); }
[Fact] public void TestGetExcelConStrUppercaseXlsReturnsEmptyString() { string filePath = "C:\\path\\to\\document.XLS"; string expected = ""; string actual = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, actual); }
[Fact] public void TestGetExcelConStrUppercaseXlsxReturnsEmptyString() { string filePath = "C:\\path\\to\\spreadsheet.XLSX"; string expected = ""; string actual = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, actual); }
[Fact] public void TestGetExcelConStrDifferentExtensionReturnsEmptyString() { string filePath = "C:\\path\\to\\document.txt"; string expected = ""; string actual = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, actual); }
[Fact] public void TestGetExcelConStrNoExtensionReturnsEmptyString() { string filePath = "C:\\path\\to\\document"; string expected = ""; string actual = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, actual); }
[Fact] public void TestGetExcelConStrEmptyPathReturnsEmptyString() { string filePath = ""; string expected = ""; string actual = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, actual); }

    }
}
