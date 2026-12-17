using Xunit;

namespace focal.Tests
{
    public class Method_id_510Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyInputReturnsEmptyString() { var result = Method_id_510.Encode(""); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterReturnsCharacterWithOne() { var result = Method_id_510.Encode("A"); Assert.Equal("A1", result); }
[Fact] public void TestConsecutiveCharactersReturnsCorrectEncoding() { var result = Method_id_510.Encode("AAA"); Assert.Equal("A3", result); }
[Fact] public void TestNonConsecutiveCharactersReturnsEachWithOne() { var result = Method_id_510.Encode("ABC"); Assert.Equal("A1B1C1", result); }
[Fact] public void TestMixedCharactersReturnsCorrectEncoding() { var result = Method_id_510.Encode("AABCCC"); Assert.Equal("A2B1C3", result); }
[Fact] public void TestHandlesDigitsInInput() { var result = Method_id_510.Encode("11222"); Assert.Equal("1223", result); }
[Fact] public void TestLongRepeatedCharacters() { var result = Method_id_510.Encode("ZZZZZZ"); Assert.Equal("Z6", result); }
[Fact] public void TestCaseSensitivity() { var result = Method_id_510.Encode("aAA"); Assert.Equal("a1A2", result); }

    }
}
