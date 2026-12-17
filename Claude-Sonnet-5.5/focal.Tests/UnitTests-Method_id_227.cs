using Xunit;

namespace focal.Tests
{
    public class Method_id_227Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestXlsExtensionReturnsJetConnectionString() { string filePath = "data.xls"; string expected = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=data.xls;Extended Properties='Excel 8.0;HDR=Yes;'"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void TestXlsxExtensionReturnsAceConnectionString() { string filePath = "data.xlsx"; string expected = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=data.xlsx;Extended Properties = 'Excel 12.0 Xml;HDR=YES;'"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void TestUnsupportedExtensionReturnsEmptyString() { string filePath = "data.txt"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }
[Fact] public void TestNoExtensionReturnsEmptyString() { string filePath = "datafile"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }
[Fact] public void TestUppercaseExtensionReturnsEmptyString() { string filePath = "data.XLS"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal("", result); }
[Fact] public void TestNullPathThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_227.GetExcelConStr(null)); }

    }
}
