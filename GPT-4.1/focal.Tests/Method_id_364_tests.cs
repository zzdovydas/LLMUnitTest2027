using Xunit;

namespace focal.Tests
{
    public class Method_id_364Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetIntersectionEmptyVectorsReturnsEmptySet() { var left = new Dictionary<char, int>(); var right = new Dictionary<char, int>(); var result = Method_id_364.GetIntersection(left, right); Assert.Empty(result); }
[Fact] public void GetIntersectionNoCommonKeysReturnsEmptySet() { var left = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } }; var right = new Dictionary<char, int> { { 'c', 3 }, { 'd', 4 } }; var result = Method_id_364.GetIntersection(left, right); Assert.Empty(result); }
[Fact] public void GetIntersectionSomeCommonKeysReturnsCommonSet() { var left = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 }, { 'c', 1 } }; var right = new Dictionary<char, int> { { 'b', 5 }, { 'c', 2 }, { 'd', 2 } }; var result = Method_id_364.GetIntersection(left, right); var expected = new HashSet<char> { 'b', 'c' }; Assert.True(expected.SetEquals(result)); }
[Fact] public void GetIntersectionAllCommonKeysReturnsLeftKeys() { var left = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } }; var right = new Dictionary<char, int> { { 'a', 5 }, { 'b', 3 }, { 'c', 7 } }; var result = Method_id_364.GetIntersection(left, right); var expected = new HashSet<char> { 'a', 'b' }; Assert.True(expected.SetEquals(result)); }
[Fact] public void GetIntersectionLeftVectorEmptyReturnsEmptySet() { var left = new Dictionary<char, int>(); var right = new Dictionary<char, int> { { 'x', 1 }, { 'y', 2 } }; var result = Method_id_364.GetIntersection(left, right); Assert.Empty(result); }
[Fact] public void GetIntersectionRightVectorEmptyReturnsEmptySet() { var left = new Dictionary<char, int> { { 'k', 1 }, { 'l', 2 } }; var right = new Dictionary<char, int>(); var result = Method_id_364.GetIntersection(left, right); Assert.Empty(result); }

    }
}
