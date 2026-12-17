using Xunit;

namespace focal.Tests
{
    public class Method_id_364Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetIntersectionEmptyVectorsReturnsEmptySet() { Dictionary<char, int> leftVector = new Dictionary<char, int>(); Dictionary<char, int> rightVector = new Dictionary<char, int>(); HashSet<char> expected = new HashSet<char>(); HashSet<char> actual = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Equal(expected, actual); }
[Fact] public void TestGetIntersectionLeftVectorEmptyReturnsEmptySet() { Dictionary<char, int> leftVector = new Dictionary<char, int>(); Dictionary<char, int> rightVector = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } }; HashSet<char> expected = new HashSet<char>(); HashSet<char> actual = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Equal(expected, actual); }
[Fact] public void TestGetIntersectionRightVectorEmptyReturnsEmptySet() { Dictionary<char, int> leftVector = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } }; Dictionary<char, int> rightVector = new Dictionary<char, int>(); HashSet<char> expected = new HashSet<char>(); HashSet<char> actual = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Equal(expected, actual); }
[Fact] public void TestGetIntersectionNoCommonCharactersReturnsEmptySet() { Dictionary<char, int> leftVector = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 } }; Dictionary<char, int> rightVector = new Dictionary<char, int> { { 'c', 1 }, { 'd', 2 } }; HashSet<char> expected = new HashSet<char>(); HashSet<char> actual = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Equal(expected, actual); }
[Fact] public void TestGetIntersectionSomeCommonCharactersReturnsIntersection() { Dictionary<char, int> leftVector = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 }, { 'c', 3 } }; Dictionary<char, int> rightVector = new Dictionary<char, int> { { 'b', 1 }, { 'c', 2 }, { 'd', 3 } }; HashSet<char> expected = new HashSet<char> { 'b', 'c' }; HashSet<char> actual = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Equal(expected, actual); }
[Fact] public void TestGetIntersectionAllCommonCharactersReturnsAllCharacters() { Dictionary<char, int> leftVector = new Dictionary<char, int> { { 'x', 1 }, { 'y', 2 } }; Dictionary<char, int> rightVector = new Dictionary<char, int> { { 'x', 5 }, { 'y', 10 } }; HashSet<char> expected = new HashSet<char> { 'x', 'y' }; HashSet<char> actual = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Equal(expected, actual); }
[Fact] public void TestGetIntersectionWithNullLeftVectorThrowsNullReferenceException() { Dictionary<char, int> leftVector = null; Dictionary<char, int> rightVector = new Dictionary<char, int> { { 'a', 1 } }; Assert.Throws<NullReferenceException>(() => Method_id_364.GetIntersection(leftVector, rightVector)); }
[Fact] public void TestGetIntersectionWithNullRightVectorThrowsNullReferenceException() { Dictionary<char, int> leftVector = new Dictionary<char, int> { { 'a', 1 } }; Dictionary<char, int> rightVector = null; Assert.Throws<NullReferenceException>(() => Method_id_364.GetIntersection(leftVector, rightVector)); }
[Fact] public void TestGetIntersectionWithMixedCaseCharacters() { Dictionary<char, int> leftVector = new Dictionary<char, int> { { 'A', 1 }, { 'b', 2 } }; Dictionary<char, int> rightVector = new Dictionary<char, int> { { 'a', 1 }, { 'B', 2 } }; HashSet<char> expected = new HashSet<char>(); HashSet<char> actual = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Equal(expected, actual); }

    }
}
