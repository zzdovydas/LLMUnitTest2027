using Xunit;

namespace focal.Tests
{
    public class Method_id_263Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyStringsCreateSingleCellMatrix()
{
    var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var result = (int[,])method.Invoke(null, new object[] { string.Empty, string.Empty });
    Assert.Equal(1, result.GetLength(0));
    Assert.Equal(1, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
}
[Fact]
void TestNonEmptyFirstStringInitializesFirstColumn()
{
    var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var result = (int[,])method.Invoke(null, new object[] { "abc", string.Empty });
    Assert.Equal(4, result.GetLength(0));
    Assert.Equal(1, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
    Assert.Equal(1, result[1, 0]);
    Assert.Equal(2, result[2, 0]);
    Assert.Equal(3, result[3, 0]);
}
[Fact]
void TestNonEmptySecondStringInitializesFirstRow()
{
    var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var result = (int[,])method.Invoke(null, new object[] { string.Empty, "xyz" });
    Assert.Equal(1, result.GetLength(0));
    Assert.Equal(4, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
    Assert.Equal(1, result[0, 1]);
    Assert.Equal(2, result[0, 2]);
    Assert.Equal(3, result[0, 3]);
}
[Fact]
void TestBothStringsInitializeDimensionsAndBorders()
{
    var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var result = (int[,])method.Invoke(null, new object[] { "ab", "xyz" });
    Assert.Equal(3, result.GetLength(0));
    Assert.Equal(4, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
    Assert.Equal(1, result[1, 0]);
    Assert.Equal(2, result[2, 0]);
    Assert.Equal(1, result[0, 1]);
    Assert.Equal(2, result[0, 2]);
    Assert.Equal(3, result[0, 3]);
    Assert.Equal(0, result[1, 1]);
    Assert.Equal(0, result[1, 2]);
    Assert.Equal(0, result[1, 3]);
    Assert.Equal(0, result[2, 1]);
    Assert.Equal(0, result[2, 2]);
    Assert.Equal(0, result[2, 3]);
}
[Fact]
void TestNullFirstStringThrowsNullReferenceException()
{
    var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { null, string.Empty }));
    Assert.IsType<NullReferenceException>(exception.InnerException);
}
[Fact]
void TestNullSecondStringThrowsNullReferenceException()
{
    var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { string.Empty, null }));
    Assert.IsType<NullReferenceException>(exception.InnerException);
}

    }
}
