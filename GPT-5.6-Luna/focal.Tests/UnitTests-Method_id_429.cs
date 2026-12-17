using Xunit;

namespace focal.Tests
{
    public class Method_id_429Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullFirstArgumentThrowsArgumentNullException() { Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(null, new char[0])); }
[Fact] void TestNullSecondArgumentThrowsArgumentNullException() { Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(new char[0], null)); }
[Fact] void TestBothEmptyInputsReturnZeroSizedMatrix() { var result = Method_id_429.Search(new char[0], new char[0]); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] void TestEmptyFirstInputReturnsMatrixWithExpectedColumnCount() { var result = Method_id_429.Search(new char[0], new[] { 'a', 'b' }); Assert.Equal(0, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); }
[Fact] void TestEmptySecondInputReturnsMatrixWithExpectedRowCount() { var result = Method_id_429.Search(new[] { 'a', 'b' }, new char[0]); Assert.Equal(2, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] void TestMatchingCharactersUseDiagonalValue() { var result = Method_id_429.Search(new[] { 'x', 'a', 'b' }, new[] { 'y', 'a', 'c' }); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 1]); Assert.Equal(1, result[1, 2]); Assert.Equal(0, result[2, 1]); Assert.Equal(1, result[2, 2]); }
[Fact] void TestNonMatchingCharactersUseMaximumNeighbor() { var result = Method_id_429.Search(new[] { 'x', 'a', 'b', 'a' }, new[] { 'y', 'a', 'c', 'a' }); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[0, 2]); Assert.Equal(0, result[0, 3]); Assert.Equal(0, result[1, 0]); Assert.Equal(1, result[1, 1]); Assert.Equal(1, result[1, 2]); Assert.Equal(1, result[1, 3]); Assert.Equal(0, result[2, 0]); Assert.Equal(1, result[2, 1]); Assert.Equal(1, result[2, 2]); Assert.Equal(1, result[2, 3]); Assert.Equal(0, result[3, 0]); Assert.Equal(1, result[3, 1]); Assert.Equal(1, result[3, 2]); Assert.Equal(2, result[3, 3]); }

    }
}
