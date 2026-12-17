using Xunit;

namespace focal.Tests
{
    public class Method_id_264Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIgnoreCaseTrueDifferentCaseReturnsTrue() { bool result = Method_id_264.CheckCharacterEqual("abc", "ABC", true, 1, 1); Assert.True(result); }
[Fact] public void TestIgnoreCaseTrueDifferentCharactersReturnsFalse() { bool result = Method_id_264.CheckCharacterEqual("abc", "xyz", true, 2, 2); Assert.False(result); }
[Fact] public void TestIgnoreCaseFalseSameCharactersReturnsTrue() { bool result = Method_id_264.CheckCharacterEqual("abc", "abc", false, 3, 3); Assert.True(result); }
[Fact] public void TestIgnoreCaseFalseDifferentCaseReturnsFalse() { bool result = Method_id_264.CheckCharacterEqual("abc", "ABC", false, 1, 1); Assert.False(result); }
[Fact] public void TestDifferentIndicesComparesCorrectCharacters() { bool result = Method_id_264.CheckCharacterEqual("xa", "bA", true, 2, 2); Assert.True(result); bool result2 = Method_id_264.CheckCharacterEqual("xa", "ba", false, 1, 2); Assert.False(result2); }
[Fact] public void TestIndexOutOfRangeThrowsException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_264.CheckCharacterEqual("abc", "abc", false, 0, 1)); Assert.Throws<IndexOutOfRangeException>(() => Method_id_264.CheckCharacterEqual("abc", "abc", true, 1, 4)); }

    }
}
