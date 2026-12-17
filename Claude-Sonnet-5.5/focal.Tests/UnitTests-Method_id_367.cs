using Xunit;

namespace focal.Tests
{
    public class Method_id_367Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNoMatchesReturnsZero() { var s1 = "abc"; var s2 = "xyz"; var m1 = new bool[] { false, false, false }; var m2 = new bool[] { false, false, false }; var result = Method_id_367.CalculateTranspositions(s1, s2, m1, m2); Assert.Equal(0, result); }
[Fact] public void TestEmptyStringsReturnsZero() { var m1 = new bool[0]; var m2 = new bool[0]; var result = Method_id_367.CalculateTranspositions("", "", m1, m2); Assert.Equal(0, result); }
[Fact] public void TestAllMatchedSameOrderReturnsZero() { var s1 = "abc"; var s2 = "abc"; var m1 = new bool[] { true, true, true }; var m2 = new bool[] { true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, m1, m2); Assert.Equal(0, result); }
[Fact] public void TestSwappedAdjacentCharactersReturnsOne() { var s1 = "ab"; var s2 = "ba"; var m1 = new bool[] { true, true }; var m2 = new bool[] { true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, m1, m2); Assert.Equal(1, result); }
[Fact] public void TestSkipsUnmatchedInSecondStringAndFirstString() { var s1 = "axbc"; var s2 = "yabzc"; var m1 = new bool[] { true, false, true, true }; var m2 = new bool[] { false, true, true, false, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, m1, m2); Assert.Equal(0, result); }
[Fact] public void TestSkipsUnmatchedWithTranspositionReturnsOne() { var s1 = "xabq"; var s2 = "bzaw"; var m1 = new bool[] { false, true, true, false }; var m2 = new bool[] { true, false, true, false }; var result = Method_id_367.CalculateTranspositions(s1, s2, m1, m2); Assert.Equal(1, result); }
[Fact] public void TestOddMismatchCountIsIntegerDividedReturnsZero() { var s1 = "abc"; var s2 = "abd"; var m1 = new bool[] { true, true, true }; var m2 = new bool[] { true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, m1, m2); Assert.Equal(0, result); }
[Fact] public void TestMultipleTranspositionsReturnsTwo() { var s1 = "abcd"; var s2 = "badc"; var m1 = new bool[] { true, true, true, true }; var m2 = new bool[] { true, true, true, true }; var result = Method_id_367.CalculateTranspositions(s1, s2, m1, m2); Assert.Equal(2, result); }

    }
}
