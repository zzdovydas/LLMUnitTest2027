using Xunit;

namespace focal.Tests
{
    public class Method_id_510Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; System.Action act = () => Method_id_510.Encode(input); Assert.Throws<System.NullReferenceException>(act); }
[Fact] public void TestEmptyInputReturnsEmptyString() { string input = string.Empty; var result = Method_id_510.Encode(input); Assert.Equal(string.Empty, result); }
[Fact] public void TestSingleCharacterReturnsCharacterWithCountOne() { string input = "A"; var result = Method_id_510.Encode(input); Assert.Equal("A1", result); }
[Fact] public void TestDifferentCharactersReturnCountOneForEach() { string input = "abc"; var result = Method_id_510.Encode(input); Assert.Equal("a1b1c1", result); }
[Fact] public void TestConsecutiveCharactersAreGrouped() { string input = "aaabbc"; var result = Method_id_510.Encode(input); Assert.Equal("a3b2c1", result); }
[Fact] public void TestMultiDigitRunCountIsEncoded() { string input = "aaaaaaaaaa"; var result = Method_id_510.Encode(input); Assert.Equal("a10", result); }

    }
}
