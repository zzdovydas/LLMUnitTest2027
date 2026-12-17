using Xunit;

namespace focal.Tests
{
    public class Method_id_381Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPatternNotFoundReturnsMinusOne() { var instance = new Method_id_381(); var input = "abcdefg"; var pattern = "xyz"; var result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void TestPatternAtBeginningReturnsZero() { var instance = new Method_id_381(); var input = "abcdef"; var pattern = "abc"; var result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void TestPatternInMiddleReturnsCorrectIndex() { var instance = new Method_id_381(); var input = "aaaabaaa"; var pattern = "ab"; var result = instance.Search(input, pattern); Assert.Equal(3, result); }
[Fact] public void TestPatternAtEndReturnsCorrectIndex() { var instance = new Method_id_381(); var input = "abcde"; var pattern = "de"; var result = instance.Search(input, pattern); Assert.Equal(3, result); }
[Fact] public void TestPatternSameAsInputReturnsZero() { var instance = new Method_id_381(); var input = "pattern"; var pattern = "pattern"; var result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void TestEmptyPatternReturnsMinusOne() { var instance = new Method_id_381(); var input = "abc"; var pattern = string.Empty; var result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void TestEmptyInputReturnsMinusOne() { var instance = new Method_id_381(); var input = string.Empty; var pattern = "a"; var result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void TestPatternLongerThanInputReturnsMinusOne() { var instance = new Method_id_381(); var input = "ab"; var pattern = "abc"; var result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void TestOverlappingPatternMatch() { var instance = new Method_id_381(); var input = "aaaaaa"; var pattern = "aaa"; var result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void TestSingleCharacterPatternSingleMatch() { var instance = new Method_id_381(); var input = "bbb"; var pattern = "b"; var result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void TestCaseSensitiveMismatchReturnsMinusOne() { var instance = new Method_id_381(); var input = "AbCdEf"; var pattern = "cde"; var result = instance.Search(input, pattern); Assert.Equal(-1, result); }

    }
}
