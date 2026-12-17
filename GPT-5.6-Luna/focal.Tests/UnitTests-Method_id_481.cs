using Xunit;

namespace focal.Tests
{
    public class Method_id_481Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEncryptsValuesColumnByColumn() { var sut = new Method_id_481(); var grid = new string[,] { { "a", "b", "c" }, { "d", "e", "f" } }; var result = sut.Encrypt(grid); Assert.Equal("ad be cf ", result); }
[Fact] void TestEmptyColumnDimensionReturnsEmptyString() { var sut = new Method_id_481(); var grid = new string[3, 0]; var result = sut.Encrypt(grid); Assert.Equal(string.Empty, result); }
[Fact] void TestEmptyRowDimensionAddsSpaceForEachColumn() { var sut = new Method_id_481(); var grid = new string[0, 3]; var result = sut.Encrypt(grid); Assert.Equal("   ", result); }
[Fact] void TestNullGridThrowsNullReferenceException() { var sut = new Method_id_481(); string[,] grid = null; var exception = Record.Exception(() => sut.Encrypt(grid)); Assert.IsType<NullReferenceException>(exception); }
[Fact] void TestNullCellIsTreatedAsEmptyDuringConcatenation() { var sut = new Method_id_481(); var grid = new string[,] { { null, "b" } }; var result = sut.Encrypt(grid); Assert.Equal(" b ", result); }

    }
}
