using Xunit;

namespace focal.Tests
{
    public class Method_id_429Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestANullThrowsArgumentNullException() { char[] a = null; char[] b = new char[] { 'a' }; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] public void TestBNullThrowsArgumentNullException() { char[] a = new char[] { 'a' }; char[] b = null; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] public void TestEmptyArraysReturnsEmptyMatrix() { char[] a = new char[0]; char[] b = new char[0]; int[,] result = Method_id_429.Search(a, b); Assert.Equal(0, result.Length); }
[Fact] public void TestSingleElementArraysReturnsZeroMatrix() { char[] a = new char[] { 'a' }; char[] b = new char[] { 'a' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void TestMatchingCharactersReturnsCorrectMatrix() { char[] a = new char[] { ' ', 'x', 'y' }; char[] b = new char[] { ' ', 'x', 'z' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(3, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 1]); Assert.Equal(1, result[1, 2]); Assert.Equal(1, result[2, 1]); Assert.Equal(1, result[2, 2]); }
[Fact] public void TestNonMatchingCharactersUsesMaxCorrectly() { char[] a = new char[] { ' ', 'a', 'b', 'c' }; char[] b = new char[] { ' ', 'b', 'c', 'a' }; int[,] result = Method_id_429.Search(a, b); Assert.Equal(0, result[1, 1]); Assert.Equal(1, result[1, 3]); Assert.Equal(1, result[2, 1]); Assert.Equal(1, result[2, 2]); Assert.Equal(2, result[3, 2]); }

    }
}
