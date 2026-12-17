using Xunit;

namespace focal.Tests
{
    public class Method_id_504Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothStringsNullReturnsDefault() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance(null, null); Assert.Equal(default(int), result); }
[Fact] public void TestLeftStringNullReturnsDefault() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance(null, "test"); Assert.Equal(default(int), result); }
[Fact] public void TestRightStringNullReturnsDefault() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("test", null); Assert.Equal(default(int), result); }
[Fact] public void TestBothStringsEmptyReturnsDefault() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("", ""); Assert.Equal(default(int), result); }
[Fact] public void TestLeftStringEmptyReturnsDefault() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("", "test"); Assert.Equal(default(int), result); }
[Fact] public void TestRightStringEmptyReturnsDefault() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("test", ""); Assert.Equal(default(int), result); }
[Fact] public void TestIdenticalStringsReturnsZero() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("kitten", "kitten"); Assert.Equal(0, result); }
[Fact] public void TestSingleCharacterIdenticalReturnsZero() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("a", "a"); Assert.Equal(0, result); }
[Fact] public void TestSingleCharacterDifferentReturnsOne() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("a", "b"); Assert.Equal(1, result); }
[Fact] public void TestClassicExampleKittenToSitting() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("kitten", "sitting"); Assert.Equal(3, result); }
[Fact] public void TestCompletelyDifferentStrings() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", "xyz"); Assert.Equal(3, result); }
[Fact] public void TestOneCharacterVsMultipleCharacters() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("a", "abc"); Assert.Equal(2, result); }
[Fact] public void TestMultipleCharactersVsOneCharacter() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", "a"); Assert.Equal(2, result); }
[Fact] public void TestInsertionOnly() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", "abcdef"); Assert.Equal(3, result); }
[Fact] public void TestDeletionOnly() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abcdef", "abc"); Assert.Equal(3, result); }
[Fact] public void TestSubstitutionOnly() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", "xyz"); Assert.Equal(3, result); }
[Fact] public void TestMixedOperations() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("saturday", "sunday"); Assert.Equal(3, result); }
[Fact] public void TestLongerStrings() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("rosettacode", "raisethysword"); Assert.Equal(8, result); }
[Fact] public void TestReversedStrings() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("abc", "cba"); Assert.Equal(2, result); }
[Fact] public void TestPartialMatch() { var instance = new Method_id_504(); var result = instance.GetLevenstineDistance("book", "back"); Assert.Equal(2, result); }

    }
}
