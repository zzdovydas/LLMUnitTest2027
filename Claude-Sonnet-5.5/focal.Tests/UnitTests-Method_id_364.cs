using Xunit;

namespace focal.Tests
{
    public class Method_id_364Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCommonKeysReturnsIntersection() { var left = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 }, { 'c', 3 } }; var right = new Dictionary<char, int> { { 'b', 5 }, { 'c', 7 }, { 'd', 9 } }; var result = Method_id_364.GetIntersection(left, right); Assert.Equal(2, result.Count); Assert.Contains('b', result); Assert.Contains('c', result); Assert.DoesNotContain('a', result); Assert.DoesNotContain('d', result); }
[Fact] public void TestNoCommonKeysReturnsEmptySet() { var left = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } }; var right = new Dictionary<char, int> { { 'x', 1 }, { 'y', 2 } }; var result = Method_id_364.GetIntersection(left, right); Assert.Empty(result); }
[Fact] public void TestEmptyLeftVectorReturnsEmptySet() { var left = new Dictionary<char, int>(); var right = new Dictionary<char, int> { { 'a', 1 } }; var result = Method_id_364.GetIntersection(left, right); Assert.Empty(result); }
[Fact] public void TestEmptyRightVectorReturnsEmptySet() { var left = new Dictionary<char, int> { { 'a', 1 } }; var right = new Dictionary<char, int>(); var result = Method_id_364.GetIntersection(left, right); Assert.Empty(result); }
[Fact] public void TestBothEmptyReturnsEmptySet() { var left = new Dictionary<char, int>(); var right = new Dictionary<char, int>(); var result = Method_id_364.GetIntersection(left, right); Assert.Empty(result); }
[Fact] public void TestIdenticalVectorsReturnsAllKeys() { var left = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } }; var right = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } }; var result = Method_id_364.GetIntersection(left, right); Assert.Equal(2, result.Count); Assert.Contains('a', result); Assert.Contains('b', result); }
[Fact] public void TestNullLeftVectorThrowsNullReferenceException() { var right = new Dictionary<char, int> { { 'a', 1 } }; Assert.Throws<NullReferenceException>(() => Method_id_364.GetIntersection(null, right)); }
[Fact] public void TestNullRightVectorThrowsNullReferenceException() { var left = new Dictionary<char, int> { { 'a', 1 } }; Assert.Throws<NullReferenceException>(() => Method_id_364.GetIntersection(left, null)); }

    }
}
