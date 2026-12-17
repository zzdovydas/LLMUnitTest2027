using Xunit;

namespace focal.Tests
{
    public class Method_id_292Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_292.FindDupCharsOp(input)); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string expected = ""; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithNoDuplicatesReturnsEmptyString() { string input = "abcdefg"; string expected = ""; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithSingleDuplicateCharacterReturnsCorrectCharacter() { string input = "apple"; string expected = "p"; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithMultipleDistinctDuplicateCharactersReturnsCorrectCharacters() { string input = "banana"; string actual = Method_id_292.FindDupCharsOp(input); string expectedSorted = string.Concat("an".OrderBy(c => c)); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }
[Fact] public void TestStringWithAllSameCharactersReturnsSingleCharacter() { string input = "aaaaa"; string expected = "a"; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithMixedCaseDuplicatesReturnsCaseSensitiveDuplicates() { string input = "Programming"; string actual = Method_id_292.FindDupCharsOp(input); string expectedSorted = string.Concat("rgm".OrderBy(c => c)); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }
[Fact] public void TestStringWithDuplicatesAtBeginningMiddleAndEnd() { string input = "level"; string actual = Method_id_292.FindDupCharsOp(input); string expectedSorted = string.Concat("le".OrderBy(c => c)); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }
[Fact] public void TestStringWithSpacesAsDuplicates() { string input = "hello world  "; string actual = Method_id_292.FindDupCharsOp(input); string expectedSorted = string.Concat(" lo".OrderBy(c => c)); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }
[Fact] public void TestStringWithSpecialCharactersAndDuplicates() { string input = "!@#$%^&*()!@#"; string actual = Method_id_292.FindDupCharsOp(input); string expectedSorted = string.Concat("!@#".OrderBy(c => c)); string actualSorted = string.Concat(actual.OrderBy(c => c)); Assert.Equal(expectedSorted, actualSorted); }

    }
}
