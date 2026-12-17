using Xunit;

namespace focal.Tests
{
    public class Method_id_429Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNullArrayAThrowsArgumentNullException() { char[] a = null; char[] b = new char[] { 'a', 'b', 'c' }; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] internal void TestNullArrayBThrowsArgumentNullException() { char[] a = new char[] { 'a', 'b', 'c' }; char[] b = null; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] internal void TestBothArraysNullThrowsArgumentNullException() { char[] a = null; char[] b = null; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] internal void TestEmptyArraysReturnsZeroLengthResult() { char[] a = new char[0]; char[] b = new char[0]; int[,] result = Method_id_429.Search(a, b); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] internal void TestSingleElementArraysReturnsCorrectDimensions() { char[] a = new char[] { 'a' }; char[] b = new char[] { 'b' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] internal void TestTwoElementArraysWithNoMatch() { char[] a = new char[] { 'x', 'a' }; char[] b = new char[] { 'y', 'b' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[1, 1]); }
[Fact] internal void TestTwoElementArraysWithMatch() { char[] a = new char[] { 'x', 'a' }; char[] b = new char[] { 'y', 'a' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1, result[1, 1]); }
[Fact] internal void TestIdenticalArraysReturnsMaxLCS() { char[] a = new char[] { 'x', 'a', 'b', 'c' }; char[] b = new char[] { 'x', 'a', 'b', 'c' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(3, result[3, 3]); }
[Fact] internal void TestCompletelyDifferentArrays() { char[] a = new char[] { 'x', 'a', 'b', 'c' }; char[] b = new char[] { 'y', 'd', 'e', 'f' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(0, result[3, 3]); }
[Fact] internal void TestPartialMatchArrays() { char[] a = new char[] { 'x', 'a', 'b', 'c', 'd' }; char[] b = new char[] { 'y', 'b', 'c', 'e' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(2, result[4, 3]); }
[Fact] internal void TestArrayBLongerThanArrayA() { char[] a = new char[] { 'x', 'a', 'b' }; char[] b = new char[] { 'y', 'a', 'b', 'c', 'd' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(2, result[2, 4]); }
[Fact] internal void TestArrayALongerThanArrayB() { char[] a = new char[] { 'x', 'a', 'b', 'c', 'd' }; char[] b = new char[] { 'y', 'a', 'b' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(2, result[4, 2]); }
[Fact] internal void TestMaxFunctionBranchWithLeftGreater() { char[] a = new char[] { 'x', 'a', 'b' }; char[] b = new char[] { 'y', 'c', 'b' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(1, result[2, 2]); }
[Fact] internal void TestMaxFunctionBranchWithTopGreater() { char[] a = new char[] { 'x', 'a', 'c' }; char[] b = new char[] { 'y', 'a', 'b' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(1, result[2, 2]); }
[Fact] internal void TestFirstRowRemainZero() { char[] a = new char[] { 'x', 'a', 'b' }; char[] b = new char[] { 'y', 'a', 'b' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[0, 2]); }
[Fact] internal void TestFirstColumnRemainZero() { char[] a = new char[] { 'x', 'a', 'b' }; char[] b = new char[] { 'y', 'a', 'b' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[1, 0]); Assert.Equal(0, result[2, 0]); }

    }
}
