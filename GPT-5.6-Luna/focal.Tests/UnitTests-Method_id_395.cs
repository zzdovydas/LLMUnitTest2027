using Xunit;

namespace focal.Tests
{
    public class Method_id_395Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyInputReturnsNegativeOne()
{
    var input = string.Empty;
    var left = 0;
    var right = 0;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(-1, actual);
}
[Fact]
void TestNegativeLeftReturnsComputedLength()
{
    var input = "abc";
    var left = -1;
    var right = 0;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(0, actual);
}
[Fact]
void TestRightAtStringLengthReturnsComputedLength()
{
    var input = "abc";
    var left = 1;
    var right = input.Length;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(1, actual);
}
[Fact]
void TestMismatchedCharactersReturnsZero()
{
    var input = "ab";
    var left = 0;
    var right = 1;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(0, actual);
}
[Fact]
void TestMatchingCharactersStopsAtLeftBoundary()
{
    var input = "aab";
    var left = 0;
    var right = 1;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(2, actual);
}
[Fact]
void TestMatchingCharactersStopsAtRightBoundary()
{
    var input = "abcb";
    var left = 1;
    var right = 3;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(3, actual);
}
[Fact]
void TestExpansionStopsAtMismatch()
{
    var input = "babad";
    var left = 2;
    var right = 2;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(3, actual);
}
[Fact]
void TestSingleCharacterReturnsOne()
{
    var input = "a";
    var left = 0;
    var right = 0;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(1, actual);
}
[Fact]
void TestNullInputThrowsNullReferenceException()
{
    var input = (string)null;
    var left = 0;
    var right = 0;

    Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_395.LongestPalindrom_CheckLength(input, left, right));
}
[Fact]
void TestNegativeRightThrowsArgumentOutOfRangeException()
{
    var input = "abc";
    var left = 0;
    var right = -1;

    Xunit.Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_395.LongestPalindrom_CheckLength(input, left, right));
}
[Fact]
void TestLeftBeyondStringThrowsArgumentOutOfRangeException()
{
    var input = "abc";
    var left = input.Length;
    var right = 0;

    Xunit.Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_395.LongestPalindrom_CheckLength(input, left, right));
}
[Fact]
void TestNullInputWithNegativeLeftReturnsComputedLength()
{
    var input = (string)null;
    var left = -1;
    var right = 0;

    var actual = Method_id_395.LongestPalindrom_CheckLength(input, left, right);

    Xunit.Assert.Equal(0, actual);
}

    }
}
