using Xunit;

namespace focal.Tests
{
    public class Method_id_367Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNoMatchesReturnsZero() { var s1 = "abc"; var s2 = "def"; var s1MatchedIndeces = new bool[] { false, false, false }; var s2MatchedIndeces = new bool[] { false, false, false }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(0, result); }
[Fact] internal void TestAllMatchesInOrderReturnsZero() { var s1 = "abc"; var s2 = "abc"; var s1MatchedIndeces = new bool[] { true, true, true }; var s2MatchedIndeces = new bool[] { true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(0, result); }
[Fact] internal void TestSingleTransposition() { var s1 = "ab"; var s2 = "ba"; var s1MatchedIndeces = new bool[] { true, true }; var s2MatchedIndeces = new bool[] { true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(1, result); }
[Fact] internal void TestMultipleTranspositions() { var s1 = "abcd"; var s2 = "badc"; var s1MatchedIndeces = new bool[] { true, true, true, true }; var s2MatchedIndeces = new bool[] { true, true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(2, result); }
[Fact] internal void TestPartialMatchesWithTranspositions() { var s1 = "abcde"; var s2 = "baedc"; var s1MatchedIndeces = new bool[] { true, true, false, true, true }; var s2MatchedIndeces = new bool[] { true, true, true, true, false }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(1, result); }
[Fact] internal void TestEmptyStringsReturnsZero() { var s1 = ""; var s2 = ""; var s1MatchedIndeces = new bool[0]; var s2MatchedIndeces = new bool[0]; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(0, result); }
[Fact] internal void TestSingleCharacterMatch() { var s1 = "a"; var s2 = "a"; var s1MatchedIndeces = new bool[] { true }; var s2MatchedIndeces = new bool[] { true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(0, result); }
[Fact] internal void TestSingleCharacterMismatch() { var s1 = "a"; var s2 = "b"; var s1MatchedIndeces = new bool[] { true }; var s2MatchedIndeces = new bool[] { true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(0, result); }
[Fact] internal void TestSkippingUnmatchedIndicesInS2() { var s1 = "abc"; var s2 = "xaxbxc"; var s1MatchedIndeces = new bool[] { true, true, true }; var s2MatchedIndeces = new bool[] { false, true, false, true, false, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(0, result); }
[Fact] internal void TestSkippingUnmatchedIndicesWithTranspositions() { var s1 = "abc"; var s2 = "xbxaxc"; var s1MatchedIndeces = new bool[] { true, true, true }; var s2MatchedIndeces = new bool[] { false, true, false, true, false, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(1, result); }
[Fact] internal void TestComplexScenarioWithMixedMatches() { var s1 = "martha"; var s2 = "marhta"; var s1MatchedIndeces = new bool[] { true, true, true, true, true, true }; var s2MatchedIndeces = new bool[] { true, true, true, true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(1, result); }
[Fact] internal void TestOddNumberOfMismatches() { var s1 = "abc"; var s2 = "bca"; var s1MatchedIndeces = new bool[] { true, true, true }; var s2MatchedIndeces = new bool[] { true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(1, result); }
[Fact] internal void TestFirstIndexUnmatchedInS1() { var s1 = "xabc"; var s2 = "abc"; var s1MatchedIndeces = new bool[] { false, true, true, true }; var s2MatchedIndeces = new bool[] { true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(0, result); }
[Fact] internal void TestLastIndexUnmatchedInS1() { var s1 = "abcx"; var s2 = "abc"; var s1MatchedIndeces = new bool[] { true, true, true, false }; var s2MatchedIndeces = new bool[] { true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, s1MatchedIndeces, s2MatchedIndeces); Assert.Equal(0, result); }

    }
}
