using Xunit;

namespace focal.Tests
{
    public class Method_id_409Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestNoMatchReturnsEmptyArray()
{
    string source = "abc";
    string substring = "z";

    int[] result = Method_id_409.SubstringPositions(source, substring);

    Assert.Empty(result);
}
[Fact]
public void TestSingleMatchReturnsItsPosition()
{
    string source = "hello world";
    string substring = "world";

    int[] result = Method_id_409.SubstringPositions(source, substring);

    Assert.Equal(new[] { 6 }, result);
}
[Fact]
public void TestMultipleMatchesReturnsAllPositions()
{
    string source = "hello world hello";
    string substring = "hello";

    int[] result = Method_id_409.SubstringPositions(source, substring);

    Assert.Equal(new[] { 0, 12 }, result);
}
[Fact]
public void TestOverlappingMatchesAreIncluded()
{
    string source = "aaaa";
    string substring = "aa";

    int[] result = Method_id_409.SubstringPositions(source, substring);

    Assert.Equal(new[] { 0, 1, 2 }, result);
}
[Fact]
public void TestMatchAtEndReturnsFinalPosition()
{
    string source = "abcx";
    string substring = "x";

    int[] result = Method_id_409.SubstringPositions(source, substring);

    Assert.Equal(new[] { 3 }, result);
}
[Fact]
public void TestEmptySourceReturnsEmptyArray()
{
    string source = "";
    string substring = "a";

    int[] result = Method_id_409.SubstringPositions(source, substring);

    Assert.Empty(result);
}
[Fact]
public void TestSubstringLongerThanSourceReturnsEmptyArray()
{
    string source = "short";
    string substring = "longer";

    int[] result = Method_id_409.SubstringPositions(source, substring);

    Assert.Empty(result);
}
[Fact]
public void TestExactMatchReturnsZero()
{
    string source = "match";
    string substring = "match";

    int[] result = Method_id_409.SubstringPositions(source, substring);

    Assert.Equal(new[] { 0 }, result);
}
[Fact]
public void TestNullSourceThrowsNullReferenceException()
{
    string source = default(string);
    string substring = "a";

    System.Action action = () => Method_id_409.SubstringPositions(source, substring);

    Assert.Throws<System.NullReferenceException>(action);
}
[Fact]
public void TestNullSubstringThrowsArgumentNullException()
{
    string source = "abc";
    string substring = default(string);

    System.Action action = () => Method_id_409.SubstringPositions(source, substring);

    Assert.Throws<System.ArgumentNullException>(action);
}
[Fact]
public void TestEmptySubstringThrowsArgumentOutOfRangeException()
{
    string source = "abc";
    string substring = "";

    System.Action action = () => Method_id_409.SubstringPositions(source, substring);

    Assert.Throws<System.ArgumentOutOfRangeException>(action);
}

    }
}
