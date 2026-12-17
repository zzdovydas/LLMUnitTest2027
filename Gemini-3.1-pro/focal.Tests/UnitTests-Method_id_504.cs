using Xunit;

namespace focal.Tests
{
    public class Method_id_504Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void LeftIsNullReturnsZero() { var target = new Method_id_504(); string left = null; string right = "abc"; var result = target.GetLevenstineDistance(left, right); Assert.Equal(0, result); }
[Fact] public void RightIsNullReturnsZero() { var target = new Method_id_504(); string left = "abc"; string right = null; var result = target.GetLevenstineDistance(left, right); Assert.Equal(0, result); }
[Fact] public void LeftIsEmptyReturnsZero() { var target = new Method_id_504(); string left = string.Empty; string right = "abc"; var result = target.GetLevenstineDistance(left, right); Assert.Equal(0, result); }
[Fact] public void RightIsEmptyReturnsZero() { var target = new Method_id_504(); string left = "abc"; string right = string.Empty; var result = target.GetLevenstineDistance(left, right); Assert.Equal(0, result); }
[Fact] public void IdenticalStringsReturnZero() { var target = new Method_id_504(); string left = "test"; string right = "test"; var result = target.GetLevenstineDistance(left, right); Assert.Equal(0, result); }
[Fact] public void SingleReplacementReturnsOne() { var target = new Method_id_504(); string left = "abc"; string right = "adc"; var result = target.GetLevenstineDistance(left, right); Assert.Equal(1, result); }
[Fact] public void SingleDeletionReturnsOne() { var target = new Method_id_504(); string left = "abc"; string right = "ab"; var result = target.GetLevenstineDistance(left, right); Assert.Equal(1, result); }
[Fact] public void SingleInsertionReturnsOne() { var target = new Method_id_504(); string left = "ab"; string right = "abc"; var result = target.GetLevenstineDistance(left, right); Assert.Equal(1, result); }
[Fact] public void MultipleOperationsReturnsCorrectDistance() { var target = new Method_id_504(); string left = "kitten"; string right = "sitting"; var result = target.GetLevenstineDistance(left, right); Assert.Equal(3, result); }
[Fact] public void CompletelyDifferentStringsReturnMaxDistance() { var target = new Method_id_504(); string left = "abc"; string right = "xyz"; var result = target.GetLevenstineDistance(left, right); Assert.Equal(3, result); }

    }
}
