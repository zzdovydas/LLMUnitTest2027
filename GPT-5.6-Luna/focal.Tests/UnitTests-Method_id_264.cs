using Xunit;

namespace focal.Tests
{
    public class Method_id_264Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCaseSensitiveEqualCharactersReturnsTrue() { string one = "a"; string two = "a"; bool ignoreCase = false; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] public void TestCaseSensitiveDifferentCharactersReturnsFalse() { string one = "a"; string two = "b"; bool ignoreCase = false; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.False(result); }
[Fact] public void TestIgnoreCaseEqualCharactersWithDifferentCasingReturnsTrue() { string one = "a"; string two = "A"; bool ignoreCase = true; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] public void TestIgnoreCaseDifferentCharactersReturnsFalse() { string one = "a"; string two = "b"; bool ignoreCase = true; int i = 1; int j = 1; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.False(result); }
[Fact] public void TestCaseSensitiveComparisonUsesTheLastValidCharacters() { string one = "abc"; string two = "xyc"; bool ignoreCase = false; int i = 3; int j = 3; bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.True(result); }
[Fact] public void TestZeroFirstIndexThrowsIndexOutOfRangeException() { string one = "a"; string two = "a"; bool ignoreCase = false; int i = 0; int j = 1; System.IndexOutOfRangeException exception = Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j)); Assert.NotNull(exception); }
[Fact] public void TestZeroSecondIndexThrowsIndexOutOfRangeException() { string one = "a"; string two = "a"; bool ignoreCase = false; int i = 1; int j = 0; System.IndexOutOfRangeException exception = Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j)); Assert.NotNull(exception); }
[Fact] public void TestNullFirstStringThrowsNullReferenceException() { string one = null; string two = "a"; bool ignoreCase = false; int i = 1; int j = 1; System.NullReferenceException exception = Assert.Throws<System.NullReferenceException>(() => Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j)); Assert.NotNull(exception); }
[Fact] public void TestNullSecondStringThrowsNullReferenceException() { string one = "a"; string two = null; bool ignoreCase = true; int i = 1; int j = 1; System.NullReferenceException exception = Assert.Throws<System.NullReferenceException>(() => Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j)); Assert.NotNull(exception); }

    }
}
