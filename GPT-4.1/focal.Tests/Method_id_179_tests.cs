using Xunit;

namespace focal.Tests
{
    public class Method_id_179Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleCharacterReturnsItself() { var result = Method_id_179.GetMiddleChar("A"); Assert.Equal("A", result); }
[Fact] public void TestOddLengthStringReturnsMiddleCharacter() { var result = Method_id_179.GetMiddleChar("abcde"); Assert.Equal("c", result); }
[Fact] public void TestEvenLengthStringReturnsTwoMiddleCharacters() { var result = Method_id_179.GetMiddleChar("abcd"); Assert.Equal("bc", result); }
[Fact] public void TestEmptyStringThrowsException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_179.GetMiddleChar("")); }
[Fact] public void TestTwoCharacterStringReturnsBothCharacters() { var result = Method_id_179.GetMiddleChar("ab"); Assert.Equal("ab", result); }
[Fact] public void TestThreeCharacterStringReturnsMiddleCharacter() { var result = Method_id_179.GetMiddleChar("xyz"); Assert.Equal("y", result); }

    }
}
