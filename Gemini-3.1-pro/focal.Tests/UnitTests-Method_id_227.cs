using Xunit;

namespace focal.Tests
{
    public class Method_id_227Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestXlsExtensionReturnsJetConnectionString() { string filePath = "test.xls"; string expected = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=test.xls;Extended Properties='Excel 8.0;HDR=Yes;'"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void TestXlsxExtensionReturnsAceConnectionString() { string filePath = "test.xlsx"; string expected = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=test.xlsx;Extended Properties = 'Excel 12.0 Xml;HDR=YES;'"; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void TestOtherExtensionReturnsEmptyString() { string filePath = "test.txt"; string expected = ""; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void TestNoExtensionReturnsEmptyString() { string filePath = "testfile"; string expected = ""; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void TestUppercaseExtensionReturnsEmptyString() { string filePath = "test.XLSX"; string expected = ""; string result = Method_id_227.GetExcelConStr(filePath); Assert.Equal(expected, result); }
[Fact] public void TestNullFilePathThrowsNullReferenceException() { string filePath = null; Assert.Throws<System.NullReferenceException>(() => Method_id_227.GetExcelConStr(filePath)); }

    }
}
