using Xunit;

namespace focal.Tests
{
    public class Method_id_504Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullLeftReturnsZero() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance(null, "abc"); Assert.Equal(0, result); }
[Fact] public void TestNullRightReturnsZero() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", null); Assert.Equal(0, result); }
[Fact] public void TestEmptyLeftReturnsZero() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("", "abc"); Assert.Equal(0, result); }
[Fact] public void TestEmptyRightReturnsZero() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", ""); Assert.Equal(0, result); }
[Fact] public void TestBothEmptyReturnsZero() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("", ""); Assert.Equal(0, result); }
[Fact] public void TestIdenticalStringsReturnsZero() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("kitten", "kitten"); Assert.Equal(0, result); }
[Fact] public void TestKittenSittingReturnsThree() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("kitten", "sitting"); Assert.Equal(3, result); }
[Fact] public void TestSingleCharacterSubstitutionReturnsOne() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("a", "b"); Assert.Equal(1, result); }
[Fact] public void TestInsertionReturnsOne() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", "abcd"); Assert.Equal(1, result); }
[Fact] public void TestDeletionReturnsOne() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abcd", "abc"); Assert.Equal(1, result); }
[Fact] public void TestCompletelyDifferentStringsReturnsLength() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", "xyz"); Assert.Equal(3, result); }
[Theory] [InlineData("flaw", "lawn", 2)] [InlineData("saturday", "sunday", 3)] [InlineData("intention", "execution", 5)] public void TestKnownDistances(string left, string right, int expected) { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance(left, right); Assert.Equal(expected, result); }

    }
}
