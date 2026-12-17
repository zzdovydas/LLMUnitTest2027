using Xunit;

namespace focal.Tests
{
    public class Method_id_267Tests
    {
        // Generated tests will be inserted below.
        class MethodId267Tests
{
    private static string InvokeBackTrack(int[,] lcsMatrix, string one, string two, int oneLength, int twoLength, bool ignoreCase)
    {
        var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        return (string)method.Invoke(null, new object[] { lcsMatrix, one, two, oneLength, twoLength, ignoreCase });
    }

    [Fact]
    void TestZeroOneLengthReturnsEmpty()
    {
        var matrix = new int[1, 3];

        var actual = InvokeBackTrack(matrix, "abc", "xy", 0, 2, false);

        Assert.Equal(string.Empty, actual);
    }

    [Fact]
    void TestZeroTwoLengthReturnsEmpty()
    {
        var matrix = new int[4, 1];

        var actual = InvokeBackTrack(matrix, "abc", string.Empty, 3, 0, true);

        Assert.Equal(string.Empty, actual);
    }

    [Fact]
    void TestCaseSensitiveMatchingReturnsCharacter()
    {
        var matrix = new int[2, 2];

        var actual = InvokeBackTrack(matrix, "a", "a", 1, 1, false);

        Assert.Equal("a", actual);
    }

    [Fact]
    void TestIgnoreCaseMatchingReturnsOriginalCharacter()
    {
        var matrix = new int[2, 2];

        var actual = InvokeBackTrack(matrix, "a", "A", 1, 1, true);

        Assert.Equal("a", actual);
    }

    [Fact]
    void TestLargerLeftValueBacktracksToShorterSecondInput()
    {
        var matrix = new int[4, 4]
        {
            { 0, 0, 0, 0 },
            { 0, 1, 1, 1 },
            { 0, 1, 1, 1 },
            { 0, 1, 2, 2 }
        };

        var actual = InvokeBackTrack(matrix, "abc", "acx", 3, 3, false);

        Assert.Equal("ac", actual);
    }

    [Fact]
    void TestEqualMatrixValuesBacktrackToShorterFirstInput()
    {
        var matrix = new int[3, 3]
        {
            { 0, 0, 0 },
            { 0, 0, 1 },
            { 0, 1, 1 }
        };

        var actual = InvokeBackTrack(matrix, "ab", "ba", 2, 2, false);

        Assert.Equal("a", actual);
    }
}

    }
}
