using Xunit;

namespace focal.Tests
{
    public class Method_id_429Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullFirstArrayThrowsArgumentNullException() { char[] a = null; char[] b = new char[] { 'a' }; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] public void TestNullSecondArrayThrowsArgumentNullException() { char[] a = new char[] { 'a' }; char[] b = null; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] public void TestEmptyArraysReturnEmptyMatrix() { char[] a = new char[0]; char[] b = new char[0]; int[,] result = Method_id_429.Search(a, b); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] public void TestSingleElementArraysReturnZeroMatrix() { char[] a = new char[] { 'a' }; char[] b = new char[] { 'a' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void TestIdenticalArraysComputeExpectedMatrix() { char[] a = new char[] { 'a', 'b', 'c' }; char[] b = new char[] { 'a', 'b', 'c' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(3, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(1, result[1, 1]); Assert.Equal(1, result[1, 2]); Assert.Equal(1, result[2, 1]); Assert.Equal(2, result[2, 2]); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[1, 0]); }
[Fact] public void TestNoMatchingCharactersReturnAllZeros() { char[] a = new char[] { 'a', 'b' }; char[] b = new char[] { 'c', 'd' }; int[,] result = Method_id_429.Search(a, b); for (int i = 0; i < 2; i++) { for (int j = 0; j < 2; j++) { Assert.Equal(0, result[i, j]); } } }
[Fact] public void TestDifferentLengthArraysReturnCorrectDimensionsAndValues() { char[] a = new char[] { 'x', 'a', 'a' }; char[] b = new char[] { 'x', 'a' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(3, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1, result[1, 1]); Assert.Equal(1, result[2, 1]); }
[Fact] public void TestMismatchUsesMaxOfNeighbors() { char[] a = new char[] { 'z', 'a', 'b' }; char[] b = new char[] { 'z', 'a', 'c' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(1, result[1, 1]); Assert.Equal(1, result[1, 2]); Assert.Equal(1, result[2, 1]); Assert.Equal(1, result[2, 2]); }

    }
}
