using Xunit;

namespace focal.Tests
{
    public class Method_id_367Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateTranspositionsNoTranspositionsReturnsZero() { string s1 = "abc"; string s2 = "abc"; bool[] s1Matches = new bool[] { true, true, true }; bool[] s2Matches = new bool[] { true, true, true }; int result = Method_id_367.CalculateTranspositions(s1, s2, s1Matches, s2Matches); Assert.Equal(0, result); }
[Fact] public void CalculateTranspositionsWithTranspositionsReturnsCorrectCount() { string s1 = "martha"; string s2 = "marhta"; bool[] s1Matches = new bool[] { true, true, true, true, true, true }; bool[] s2Matches = new bool[] { true, true, true, true, true, true }; int result = Method_id_367.CalculateTranspositions(s1, s2, s1Matches, s2Matches); Assert.Equal(1, result); }
[Fact] public void CalculateTranspositionsWithUnmatchedCharsReturnsCorrectCount() { string s1 = "abcde"; string s2 = "xcdbey"; bool[] s1Matches = new bool[] { false, true, true, true, true }; bool[] s2Matches = new bool[] { false, true, true, true, true, false }; int result = Method_id_367.CalculateTranspositions(s1, s2, s1Matches, s2Matches); Assert.Equal(1, result); }
[Fact] public void CalculateTranspositionsNoMatchesReturnsZero() { string s1 = "abc"; string s2 = "def"; bool[] s1Matches = new bool[] { false, false, false }; bool[] s2Matches = new bool[] { false, false, false }; int result = Method_id_367.CalculateTranspositions(s1, s2, s1Matches, s2Matches); Assert.Equal(0, result); }
[Fact] public void CalculateTranspositionsEmptyInputsReturnsZero() { string s1 = ""; string s2 = ""; bool[] s1Matches = new bool[0]; bool[] s2Matches = new bool[0]; int result = Method_id_367.CalculateTranspositions(s1, s2, s1Matches, s2Matches); Assert.Equal(0, result); }
[Fact] public void CalculateTranspositionsMultipleTranspositionsReturnsCorrectCount() { string s1 = "abcdef"; string s2 = "badcfe"; bool[] s1Matches = new bool[] { true, true, true, true, true, true }; bool[] s2Matches = new bool[] { true, true, true, true, true, true }; int result = Method_id_367.CalculateTranspositions(s1, s2, s1Matches, s2Matches); Assert.Equal(3, result); }

    }
}
