using Xunit;

namespace focal.Tests
{
    public class Method_id_264Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("abc", "abc", false, 1, 1, true)] [InlineData("abc", "abd", false, 3, 3, false)] public void TestCheckCharacterEqualCaseSensitive(string one, string two, bool ignoreCase, int i, int j, bool expected) { var result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, result); }
[Theory] [InlineData("abc", "ABC", true, 1, 1, true)] [InlineData("abc", "abd", true, 3, 3, false)] [InlineData("abc", "Abd", true, 2, 2, true)] public void TestCheckCharacterEqualIgnoreCase(string one, string two, bool ignoreCase, int i, int j, bool expected) { var result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, result); }
[Fact] public void TestNullFirstStringThrowsException() { Assert.Throws<ArgumentNullException>(() => Method_id_264.CheckCharacterEqual(null, "abc", false, 1, 1)); }
[Fact] public void TestNullSecondStringThrowsException() { Assert.Throws<ArgumentNullException>(() => Method_id_264.CheckCharacterEqual("abc", null, false, 1, 1)); }
[Fact] public void TestIndexOutOfBoundsIThrowsException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_264.CheckCharacterEqual("abc", "abc", false, 0, 1)); }
[Fact] public void TestIndexOutOfBoundsJThrowsException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_264.CheckCharacterEqual("abc", "abc", false, 1, 0)); }
[Fact] public void TestIndexOutOfBoundsILargerThanLengthThrowsException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_264.CheckCharacterEqual("abc", "abc", false, 4, 1)); }
[Fact] public void TestIndexOutOfBoundsJLargerThanLengthThrowsException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_264.CheckCharacterEqual("abc", "abc", false, 1, 4)); }

    }
}
