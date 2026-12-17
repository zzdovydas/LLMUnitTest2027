using Xunit;

namespace focal.Tests
{
    public class Method_id_367Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputReturnsZero() { var first = ""; var second = ""; var firstMatched = new bool[0]; var secondMatched = new bool[0]; var result = Method_id_367.CalculateTranspositions(first, second, firstMatched, secondMatched); Assert.Equal(0, result); }
[Fact] void TestUnmatchedCharactersReturnsZero() { var first = "abc"; var second = ""; var firstMatched = new[] { false, false, false }; var secondMatched = new bool[0]; var result = Method_id_367.CalculateTranspositions(first, second, firstMatched, secondMatched); Assert.Equal(0, result); }
[Fact] void TestMatchedCharactersInOrderReturnsZero() { var first = "abc"; var second = "abc"; var firstMatched = new[] { true, true, true }; var secondMatched = new[] { true, true, true }; var result = Method_id_367.CalculateTranspositions(first, second, firstMatched, secondMatched); Assert.Equal(0, result); }
[Fact] void TestSkippedUnmatchedCharactersWithMatchingCharacterReturnsZero() { var first = "c"; var second = "abc"; var firstMatched = new[] { true }; var secondMatched = new[] { false, false, true }; var result = Method_id_367.CalculateTranspositions(first, second, firstMatched, secondMatched); Assert.Equal(0, result); }
[Fact] void TestOneMismatchedCharacterReturnsZeroAfterIntegerDivision() { var first = "a"; var second = "b"; var firstMatched = new[] { true }; var secondMatched = new[] { true }; var result = Method_id_367.CalculateTranspositions(first, second, firstMatched, secondMatched); Assert.Equal(0, result); }
[Fact] void TestTwoMismatchedCharactersReturnsOneTransposition() { var first = "ab"; var second = "ba"; var firstMatched = new[] { true, true }; var secondMatched = new[] { true, true }; var result = Method_id_367.CalculateTranspositions(first, second, firstMatched, secondMatched); Assert.Equal(1, result); }
[Fact] void TestNullFirstInputThrowsNullReferenceException() { string first = null; var second = ""; var firstMatched = new bool[0]; var secondMatched = new bool[0]; Assert.Throws<System.NullReferenceException>(() => Method_id_367.CalculateTranspositions(first, second, firstMatched, secondMatched)); }

    }
}
