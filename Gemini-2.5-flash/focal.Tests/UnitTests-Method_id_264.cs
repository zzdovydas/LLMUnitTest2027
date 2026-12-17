using Xunit;

namespace focal.Tests
{
    public class Method_id_264Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCheckCharacterEqualIgnoreCaseTrueCharactersMatchCaseSensitive() { string one = "a"; string two = "a"; bool ignoreCase = true; int i = 1; int j = 1; bool expected = true; bool actual = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, actual); }
[Fact] public void TestCheckCharacterEqualIgnoreCaseTrueCharactersMatchCaseInsensitive() { string one = "a"; string two = "A"; bool ignoreCase = true; int i = 1; int j = 1; bool expected = true; bool actual = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, actual); }
[Fact] public void TestCheckCharacterEqualIgnoreCaseTrueCharactersDoNotMatch() { string one = "a"; string two = "b"; bool ignoreCase = true; int i = 1; int j = 1; bool expected = false; bool actual = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, actual); }
[Fact] public void TestCheckCharacterEqualIgnoreCaseFalseCharactersMatchCaseSensitive() { string one = "a"; string two = "a"; bool ignoreCase = false; int i = 1; int j = 1; bool expected = true; bool actual = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, actual); }
[Fact] public void TestCheckCharacterEqualIgnoreCaseFalseCharactersDoNotMatchCaseSensitive() { string one = "a"; string two = "A"; bool ignoreCase = false; int i = 1; int j = 1; bool expected = false; bool actual = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, actual); }
[Fact] public void TestCheckCharacterEqualIgnoreCaseFalseCharactersDoNotMatchDifferentCharacters() { string one = "a"; string two = "b"; bool ignoreCase = false; int i = 1; int j = 1; bool expected = false; bool actual = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, actual); }
[Fact] public void TestCheckCharacterEqualWithDifferentValidIndicesAndNoMatch() { string one = "test"; string two = "best"; bool ignoreCase = false; int i = 3; int j = 3; bool expected = true; bool actual = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, actual); }

    }
}
