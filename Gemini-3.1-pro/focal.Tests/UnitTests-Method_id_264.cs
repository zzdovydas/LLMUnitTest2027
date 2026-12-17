using Xunit;

namespace focal.Tests
{
    public class Method_id_264Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("hello", "HELLO", true, 1, 1, true)] [InlineData("hello", "HELLO", false, 1, 1, false)] [InlineData("test", "best", true, 2, 2, true)] [InlineData("test", "best", false, 2, 2, true)] [InlineData("foo", "bar", true, 1, 1, false)] [InlineData("foo", "bar", false, 1, 1, false)] public void CheckCharacterEqualReturnsCorrectBoolean(string one, string two, bool ignoreCase, int i, int j, bool expected) { bool result = Method_id_264.CheckCharacterEqual(one, two, ignoreCase, i, j); Assert.Equal(expected, result); }
[Fact] public void CheckCharacterEqualThrowsIndexOutOfRangeWhenIndexTooLarge() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_264.CheckCharacterEqual("a", "b", false, 5, 1)); }
[Fact] public void CheckCharacterEqualThrowsIndexOutOfRangeWhenIndexTooSmall() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_264.CheckCharacterEqual("a", "b", false, 0, 1)); }

    }
}
