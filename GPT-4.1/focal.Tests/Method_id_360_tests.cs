using Xunit;

namespace focal.Tests
{
    public class Method_id_360Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindAllOccurrencesWithEmptyTextReturnsEmptyList() { var result = Method_id_360.FindAllOccurrences("", "a"); Assert.Empty(result); }
[Fact] public void FindAllOccurrencesWithEmptyPatternReturnsEmptyList() { var result = Method_id_360.FindAllOccurrences("abc", ""); Assert.Empty(result); }
[Fact] public void FindAllOccurrencesWithPatternLongerThanTextReturnsEmptyList() { var result = Method_id_360.FindAllOccurrences("abc", "abcd"); Assert.Empty(result); }
[Fact] public void FindAllOccurrencesPatternNotFoundReturnsEmptyList() { var result = Method_id_360.FindAllOccurrences("abcdefg", "xyz"); Assert.Empty(result); }
[Fact] public void FindAllOccurrencesSingleOccurrenceReturnsCorrectIndex() { var result = Method_id_360.FindAllOccurrences("hello world", "world"); Assert.Single(result); Assert.Equal(6, result[0]); }
[Fact] public void FindAllOccurrencesMultipleOccurrencesReturnsAllIndices() { var result = Method_id_360.FindAllOccurrences("ababab", "ab"); Assert.Equal(new List<int>{0,2,4}, result); }
[Fact] public void FindAllOccurrencesOverlappingOccurrencesReturnCorrectIndices() { var result = Method_id_360.FindAllOccurrences("aaaaa", "aaa"); Assert.Equal(new List<int>{0,1,2}, result); }
[Fact] public void FindAllOccurrencesPatternEqualsTextReturnsZeroIndex() { var result = Method_id_360.FindAllOccurrences("pattern", "pattern"); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] public void FindAllOccurrencesPatternAtStartOnly() { var result = Method_id_360.FindAllOccurrences("start here", "start"); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] public void FindAllOccurrencesPatternAtEndOnly() { var result = Method_id_360.FindAllOccurrences("ending", "ing"); Assert.Single(result); Assert.Equal(3, result[0]); }
[Fact] public void FindAllOccurrencesPatternIsSingleChar() { var result = Method_id_360.FindAllOccurrences("aabaa", "a"); Assert.Equal(new List<int>{0,1,3,4}, result); }
[Fact] public void FindAllOccurrencesTextAndPatternAreSingleCharEqual() { var result = Method_id_360.FindAllOccurrences("a", "a"); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] public void FindAllOccurrencesTextAndPatternAreSingleCharNotEqual() { var result = Method_id_360.FindAllOccurrences("a", "b"); Assert.Empty(result); }

    }
}
