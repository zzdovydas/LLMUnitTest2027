using Xunit;

namespace focal.Tests
{
    public class Method_id_359Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestExactMatchReturnsStartingIndex()
{
    var content = "hello";
    var pattern = "ell";

    var actual = Method_id_359.NaiveSearch(content, pattern);

    Assert.Equal(new[] { 1 }, actual);
}
[Fact]
void TestOverlappingMatchesReturnsAllIndices()
{
    var content = "aaaa";
    var pattern = "aa";

    var actual = Method_id_359.NaiveSearch(content, pattern);

    Assert.Equal(new[] { 0, 1, 2 }, actual);
}
[Fact]
void TestPartialMismatchDoesNotReportMatch()
{
    var content = "abx";
    var pattern = "abc";

    var actual = Method_id_359.NaiveSearch(content, pattern);

    Assert.Empty(actual);
}
[Fact]
void TestNoMatchReturnsEmptyArray()
{
    var content = "xyz";
    var pattern = "a";

    var actual = Method_id_359.NaiveSearch(content, pattern);

    Assert.Empty(actual);
}
[Fact]
void TestPatternLongerThanContentReturnsEmptyArray()
{
    var content = "ab";
    var pattern = "abcd";

    var actual = Method_id_359.NaiveSearch(content, pattern);

    Assert.Empty(actual);
}
[Fact]
void TestEmptyPatternReturnsEveryBoundaryIndex()
{
    var content = "abc";
    var pattern = string.Empty;

    var actual = Method_id_359.NaiveSearch(content, pattern);

    Assert.Equal(new[] { 0, 1, 2, 3 }, actual);
}
[Fact]
void TestEmptyContentAndPatternReturnsZeroIndex()
{
    var content = string.Empty;
    var pattern = string.Empty;

    var actual = Method_id_359.NaiveSearch(content, pattern);

    Assert.Equal(new[] { 0 }, actual);
}
[Fact]
void TestEmptyContentWithNonEmptyPatternReturnsEmptyArray()
{
    var content = string.Empty;
    var pattern = "a";

    var actual = Method_id_359.NaiveSearch(content, pattern);

    Assert.Empty(actual);
}
[Fact]
void TestNullContentThrowsNullReferenceException()
{
    string content = null;
    var pattern = "a";

    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_359.NaiveSearch(content, pattern));

    Assert.NotNull(exception);
}
[Fact]
void TestNullPatternThrowsNullReferenceException()
{
    var content = "a";
    string pattern = null;

    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_359.NaiveSearch(content, pattern));

    Assert.NotNull(exception);
}

    }
}
