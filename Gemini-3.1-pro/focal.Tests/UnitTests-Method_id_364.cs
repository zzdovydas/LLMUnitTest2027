using Xunit;

namespace focal.Tests
{
    public class Method_id_364Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIntersectionWithCommonElementsReturnsCommonKeys() { var leftVector = new Dictionary<char, int> { { 'a', 1 }, { 'b', 2 }, { 'c', 3 } }; var rightVector = new Dictionary<char, int> { { 'b', 1 }, { 'c', 2 }, { 'd', 3 } }; var expected = new HashSet<char> { 'b', 'c' }; var result = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Equal(expected, result); }
[Fact] public void TestIntersectionWithNoCommonElementsReturnsEmptyHashSet() { var leftVector = new Dictionary<char, int> { { 'a', 1 } }; var rightVector = new Dictionary<char, int> { { 'b', 2 } }; var result = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Empty(result); }
[Fact] public void TestIntersectionWithEmptyLeftVectorReturnsEmptyHashSet() { var leftVector = new Dictionary<char, int>(); var rightVector = new Dictionary<char, int> { { 'a', 1 } }; var result = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Empty(result); }
[Fact] public void TestIntersectionWithEmptyRightVectorReturnsEmptyHashSet() { var leftVector = new Dictionary<char, int> { { 'a', 1 } }; var rightVector = new Dictionary<char, int>(); var result = Method_id_364.GetIntersection(leftVector, rightVector); Assert.Empty(result); }
[Fact] public void TestNullLeftVectorThrowsArgumentNullException() { Dictionary<char, int> leftVector = null; var rightVector = new Dictionary<char, int> { { 'a', 1 } }; Assert.Throws<ArgumentNullException>(() => Method_id_364.GetIntersection(leftVector, rightVector)); }
[Fact] public void TestNullRightVectorThrowsArgumentNullException() { var leftVector = new Dictionary<char, int> { { 'a', 1 } }; Dictionary<char, int> rightVector = null; Assert.Throws<ArgumentNullException>(() => Method_id_364.GetIntersection(leftVector, rightVector)); }

    }
}
