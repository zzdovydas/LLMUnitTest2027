using Xunit;

namespace focal.Tests
{
    public class Method_id_364Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyLeftVectorReturnsEmptyIntersection()
{
    var leftVector = new System.Collections.Generic.Dictionary<char, int>();
    var rightVector = new System.Collections.Generic.Dictionary<char, int> { { 'a', 1 } };

    var result = Method_id_364.GetIntersection(leftVector, rightVector);

    Xunit.Assert.Empty(result);
}
[Fact]
void TestMatchingKeyIsIncludedInIntersection()
{
    var leftVector = new System.Collections.Generic.Dictionary<char, int> { { 'a', 0 } };
    var rightVector = new System.Collections.Generic.Dictionary<char, int> { { 'a', -10 } };

    var result = Method_id_364.GetIntersection(leftVector, rightVector);

    Xunit.Assert.Single(result);
    Xunit.Assert.Contains('a', result);
}
[Fact]
void TestNonmatchingKeyIsExcludedFromIntersection()
{
    var leftVector = new System.Collections.Generic.Dictionary<char, int> { { 'a', 1 } };
    var rightVector = new System.Collections.Generic.Dictionary<char, int> { { 'b', 1 } };

    var result = Method_id_364.GetIntersection(leftVector, rightVector);

    Xunit.Assert.Empty(result);
}
[Fact]
void TestMixedKeysReturnOnlyKeysPresentInBothVectors()
{
    var leftVector = new System.Collections.Generic.Dictionary<char, int>
    {
        { 'a', 100 },
        { 'b', 0 },
        { 'c', -5 }
    };
    var rightVector = new System.Collections.Generic.Dictionary<char, int>
    {
        { 'b', 7 },
        { 'c', 8 },
        { 'd', 9 }
    };

    var result = Method_id_364.GetIntersection(leftVector, rightVector);

    Xunit.Assert.Equal(2, result.Count);
    Xunit.Assert.True(result.SetEquals(new System.Collections.Generic.HashSet<char> { 'b', 'c' }));
}
[Fact]
void TestEmptyRightVectorReturnsEmptyIntersection()
{
    var leftVector = new System.Collections.Generic.Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } };
    var rightVector = new System.Collections.Generic.Dictionary<char, int>();

    var result = Method_id_364.GetIntersection(leftVector, rightVector);

    Xunit.Assert.Empty(result);
}
[Fact]
void TestNullLeftVectorThrowsNullReferenceException()
{
    var rightVector = new System.Collections.Generic.Dictionary<char, int> { { 'a', 1 } };

    Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_364.GetIntersection(null, rightVector));
}
[Fact]
void TestNullRightVectorThrowsNullReferenceExceptionForNonemptyLeftVector()
{
    var leftVector = new System.Collections.Generic.Dictionary<char, int> { { 'a', 1 } };

    Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_364.GetIntersection(leftVector, null));
}
[Fact]
void TestNullRightVectorWithEmptyLeftVectorReturnsEmptyIntersection()
{
    var leftVector = new System.Collections.Generic.Dictionary<char, int>();

    var result = Method_id_364.GetIntersection(leftVector, null);

    Xunit.Assert.Empty(result);
}

    }
}
