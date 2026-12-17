using Xunit;

namespace focal.Tests
{
    public class Method_id_266Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyInputsReturnZeroMatrix()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var result = (int[,])method.Invoke(null, new object[] { "", "", false });

    Assert.Equal(1, result.GetLength(0));
    Assert.Equal(1, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
}
[Fact]
void TestEmptyFirstInputReturnsZeroRowMatrix()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var expected = new int[,] { { 0, 0, 0, 0 } };

    var result = (int[,])method.Invoke(null, new object[] { "", "abc", false });

    Assert.Equal(expected.GetLength(0), result.GetLength(0));
    Assert.Equal(expected.GetLength(1), result.GetLength(1));
    for (var i = 0; i < expected.GetLength(0); i++)
    {
        for (var j = 0; j < expected.GetLength(1); j++)
        {
            Assert.Equal(expected[i, j], result[i, j]);
        }
    }
}
[Fact]
void TestEmptySecondInputReturnsZeroColumnMatrix()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var expected = new int[,] { { 0 }, { 0 }, { 0 }, { 0 } };

    var result = (int[,])method.Invoke(null, new object[] { "abc", "", false });

    Assert.Equal(expected.GetLength(0), result.GetLength(0));
    Assert.Equal(expected.GetLength(1), result.GetLength(1));
    for (var i = 0; i < expected.GetLength(0); i++)
    {
        for (var j = 0; j < expected.GetLength(1); j++)
        {
            Assert.Equal(expected[i, j], result[i, j]);
        }
    }
}
[Fact]
void TestCaseSensitiveMatchingBuildsExpectedMatrix()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var expected = new int[,]
    {
        { 0, 0, 0, 0 },
        { 0, 1, 1, 1 },
        { 0, 1, 2, 2 },
        { 0, 1, 2, 3 }
    };

    var result = (int[,])method.Invoke(null, new object[] { "ABC", "ABC", false });

    Assert.Equal(expected.GetLength(0), result.GetLength(0));
    Assert.Equal(expected.GetLength(1), result.GetLength(1));
    for (var i = 0; i < expected.GetLength(0); i++)
    {
        for (var j = 0; j < expected.GetLength(1); j++)
        {
            Assert.Equal(expected[i, j], result[i, j]);
        }
    }
}
[Fact]
void TestCaseSensitiveMismatchesUseMaximum()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var expected = new int[,]
    {
        { 0, 0, 0 },
        { 0, 1, 1 },
        { 0, 1, 1 }
    };

    var result = (int[,])method.Invoke(null, new object[] { "ab", "ac", false });

    Assert.Equal(expected.GetLength(0), result.GetLength(0));
    Assert.Equal(expected.GetLength(1), result.GetLength(1));
    for (var i = 0; i < expected.GetLength(0); i++)
    {
        for (var j = 0; j < expected.GetLength(1); j++)
        {
            Assert.Equal(expected[i, j], result[i, j]);
        }
    }
}
[Fact]
void TestIgnoreCaseMatchingBuildsExpectedMatrix()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var expected = new int[,]
    {
        { 0, 0, 0 },
        { 0, 1, 1 },
        { 0, 1, 2 }
    };

    var result = (int[,])method.Invoke(null, new object[] { "aB", "Ab", true });

    Assert.Equal(expected.GetLength(0), result.GetLength(0));
    Assert.Equal(expected.GetLength(1), result.GetLength(1));
    for (var i = 0; i < expected.GetLength(0); i++)
    {
        for (var j = 0; j < expected.GetLength(1); j++)
        {
            Assert.Equal(expected[i, j], result[i, j]);
        }
    }
}
[Fact]
void TestIgnoreCaseMismatchesUseMaximum()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var expected = new int[,]
    {
        { 0, 0, 0 },
        { 0, 1, 1 },
        { 0, 1, 1 }
    };

    var result = (int[,])method.Invoke(null, new object[] { "aB", "AC", true });

    Assert.Equal(expected.GetLength(0), result.GetLength(0));
    Assert.Equal(expected.GetLength(1), result.GetLength(1));
    for (var i = 0; i < expected.GetLength(0); i++)
    {
        for (var j = 0; j < expected.GetLength(1); j++)
        {
            Assert.Equal(expected[i, j], result[i, j]);
        }
    }
}
[Fact]
void TestCaseSensitiveComparisonDistinguishesCase()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

    var result = (int[,])method.Invoke(null, new object[] { "a", "A", false });

    Assert.Equal(2, result.GetLength(0));
    Assert.Equal(2, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
    Assert.Equal(0, result[0, 1]);
    Assert.Equal(0, result[1, 0]);
    Assert.Equal(0, result[1, 1]);
}
[Fact]
void TestNullFirstInputThrowsNullReferenceException()
{
    var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    var action = new System.Action(() => method.Invoke(null, new object[] { null, "a", false }));

    var exception = Assert.Throws<System.Reflection.TargetInvocationException>(action);

    Assert.IsType<System.NullReferenceException>(exception.InnerException);
}

    }
}
