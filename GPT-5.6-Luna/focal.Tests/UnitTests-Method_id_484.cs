using Xunit;

namespace focal.Tests
{
    public class Method_id_484Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyMatrixReturnsEmptyString()
{
    var instance = new Method_id_484();
    var input = new string[0, 0];

    var result = instance.Result(input);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestZeroRowsReturnsEmptyString()
{
    var instance = new Method_id_484();
    var input = new string[0, 3];

    var result = instance.Result(input);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestZeroColumnsReturnsEmptyString()
{
    var instance = new Method_id_484();
    var input = new string[3, 0];

    var result = instance.Result(input);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestSingleValueReturnsValue()
{
    var instance = new Method_id_484();
    var input = new string[,] { { "value" } };

    var result = instance.Result(input);

    Assert.Equal("value", result);
}
[Fact]
void TestMatrixConcatenatesValuesInRowMajorOrder()
{
    var instance = new Method_id_484();
    var input = new string[,] { { "a", "b" }, { "c", "d" } };

    var result = instance.Result(input);

    Assert.Equal("abcd", result);
}
[Fact]
void TestNullCellIsTreatedAsEmptyString()
{
    var instance = new Method_id_484();
    var input = new string[,] { { "a", null, "b" } };

    var result = instance.Result(input);

    Assert.Equal("ab", result);
}
[Fact]
void TestNullInputThrowsNullReferenceException()
{
    var instance = new Method_id_484();

    Assert.Throws<System.NullReferenceException>(() => instance.Result(null));
}

    }
}
