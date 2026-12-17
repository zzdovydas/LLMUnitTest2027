using Xunit;

namespace focal.Tests
{
    public class Method_id_264Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestCharacterEqualIgnoreCaseTrueMatchingCharacters() { string one = "ABC"; string two = "abc"; bool ignoreCase = true; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] internal void TestCharacterEqualIgnoreCaseTrueNonMatchingCharacters() { string one = "ABC"; string two = "XYZ"; bool ignoreCase = true; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.False(result); }
[Fact] internal void TestCharacterEqualIgnoreCaseFalseMatchingCharacters() { string one = "ABC"; string two = "ABC"; bool ignoreCase = false; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] internal void TestCharacterEqualIgnoreCaseFalseNonMatchingCharacters() { string one = "ABC"; string two = "abc"; bool ignoreCase = false; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.False(result); }
[Fact] internal void TestCharacterEqualDifferentIndices() { string one = "ABCD"; string two = "XBYZ"; bool ignoreCase = true; int i = 2; int j = 2; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] internal void TestCharacterEqualLowerCaseIgnoreCaseTrue() { string one = "abc"; string two = "ABC"; bool ignoreCase = true; int i = 3; int j = 3; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] internal void TestCharacterEqualSameStringIgnoreCaseFalse() { string one = "Test"; string two = "Test"; bool ignoreCase = false; int i = 2; int j = 2; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] internal void TestCharacterEqualSpecialCharacters() { string one = "@#$"; string two = "@#$"; bool ignoreCase = false; int i = 2; int j = 2; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] internal void TestCharacterEqualNumbersIgnoreCaseTrue() { string one = "123"; string two = "123"; bool ignoreCase = true; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] internal void TestCharacterEqualMixedCaseIgnoreCaseFalse() { string one = "AaBbCc"; string two = "aAbBcC"; bool ignoreCase = false; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.False(result); }

    }
}
