using Xunit;

namespace focal.Tests
{
    public class Method_id_227Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void GetExcelConStrReturnsJetConnectionStringForXlsFile()
{
    string filePath = "report.xls";
    string expected = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=report.xls;Extended Properties='Excel 8.0;HDR=Yes;'";
    string actual = Method_id_227.GetExcelConStr(filePath);
    Assert.Equal(expected, actual);
}
[Fact]
void GetExcelConStrReturnsAceConnectionStringForXlsxFile()
{
    string filePath = "report.xlsx";
    string expected = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=report.xlsx;Extended Properties = 'Excel 12.0 Xml;HDR=YES;'";
    string actual = Method_id_227.GetExcelConStr(filePath);
    Assert.Equal(expected, actual);
}
[Fact]
void GetExcelConStrReturnsEmptyStringForUnsupportedExtension()
{
    string filePath = "report.csv";
    string expected = string.Empty;
    string actual = Method_id_227.GetExcelConStr(filePath);
    Assert.Equal(expected, actual);
}
[Fact]
void GetExcelConStrReturnsEmptyStringForFileWithoutExtension()
{
    string filePath = "report";
    string expected = string.Empty;
    string actual = Method_id_227.GetExcelConStr(filePath);
    Assert.Equal(expected, actual);
}
[Fact]
void GetExcelConStrReturnsEmptyStringForEmptyFilePath()
{
    string filePath = string.Empty;
    string expected = string.Empty;
    string actual = Method_id_227.GetExcelConStr(filePath);
    Assert.Equal(expected, actual);
}
[Fact]
void GetExcelConStrTreatsUppercaseXlsExtensionAsUnsupported()
{
    string filePath = "report.XLS";
    string expected = string.Empty;
    string actual = Method_id_227.GetExcelConStr(filePath);
    Assert.Equal(expected, actual);
}
[Fact]
void GetExcelConStrTreatsUppercaseXlsxExtensionAsUnsupported()
{
    string filePath = "report.XLSX";
    string expected = string.Empty;
    string actual = Method_id_227.GetExcelConStr(filePath);
    Assert.Equal(expected, actual);
}
[Fact]
void GetExcelConStrThrowsNullReferenceExceptionForNullFilePath()
{
    string filePath = null;
    System.Action act = () => Method_id_227.GetExcelConStr(filePath);
    Assert.Throws<System.NullReferenceException>(act);
}

    }
}
