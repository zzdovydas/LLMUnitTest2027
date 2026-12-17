using Xunit;

namespace focal.Tests
{
    public class Method_id_504Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullRightReturnsZero() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("abc", null); Assert.Equal(0, result); }
[Fact] void TestEmptyRightReturnsZero() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("abc", string.Empty); Assert.Equal(0, result); }
[Fact] void TestNullLeftReturnsZero() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance(null, "abc"); Assert.Equal(0, result); }
[Fact] void TestEmptyLeftReturnsZero() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance(string.Empty, "abc"); Assert.Equal(0, result); }
[Fact] void TestBothInputsNullReturnZero() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance(null, null); Assert.Equal(0, result); }
[Fact] void TestEqualNonEmptyInputsReturnZero() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("kitten", "kitten"); Assert.Equal(0, result); }
[Fact] void TestSingleCharacterReplacementReturnsOne() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("a", "b"); Assert.Equal(1, result); }
[Fact] void TestInsertionReturnsOne() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("a", "ab"); Assert.Equal(1, result); }
[Fact] void TestDeletionReturnsOne() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("ab", "a"); Assert.Equal(1, result); }
[Fact] void TestMixedEditsReturnExpectedDistance() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("kitten", "sitting"); Assert.Equal(3, result); }
[Fact] void TestTranspositionRequiresTwoEdits() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("ab", "ba"); Assert.Equal(2, result); }
[Fact] void TestMatchingAndMismatchingCharactersAreHandled() { var sut = new Method_id_504(); var result = sut.GetLevenstineDistance("abc", "axc"); Assert.Equal(1, result); }

    }
}
