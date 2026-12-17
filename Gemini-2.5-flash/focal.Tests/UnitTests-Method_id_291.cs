using Xunit;

namespace focal.Tests
{
    public class Method_id_291Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmpty() { string input = ""; string expected = ""; string actual = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestAllUniqueCharactersReturnsAll() { string input = "abcdefg"; string expectedSorted = "abcdefg"; string actual = Method_id_291.FindUniqueCharsOp(input); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }
[Fact] public void TestNoUniqueCharactersReturnsEmpty() { string input = "aabbccddeeff"; string expected = ""; string actual = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestSomeUniqueSomeDuplicateCharacters() { string input = "abacaba"; string expectedSorted = "c"; string actual = Method_id_291.FindUniqueCharsOp(input); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }
[Fact] public void TestAnotherSomeUniqueSomeDuplicateCharacters() { string input = "programming"; string expectedSorted = "ainop"; string actual = Method_id_291.FindUniqueCharsOp(input); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }
[Fact] public void TestSingleCharacterReturnsItself() { string input = "x"; string expected = "x"; string actual = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestSingleRepeatedCharacterReturnsEmpty() { string input = "aaaaa"; string expected = ""; string actual = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithMixedCaseCharacters() { string input = "AaBbCcA"; string expectedSorted = "BCabc"; string actual = Method_id_291.FindUniqueCharsOp(input); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }
[Fact] public void TestStringWithDigitsAndSymbols() { string input = "123!@#12"; string expectedSorted = "!#3@"; string actual = Method_id_291.FindUniqueCharsOp(input); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }

    }
}
