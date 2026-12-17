using Xunit;

namespace focal.Tests
{
    public class Method_id_348Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("", "", 0)] [InlineData("abc", "", 3)] [InlineData("", "abcd", 4)] [InlineData("abc", "abc", 0)] [InlineData("kitten", "sitting", 3)] [InlineData("flaw", "lawn", 2)] [InlineData("a", "b", 1)] [InlineData("saturday", "sunday", 3)] public void TestCalculateReturnsExpectedDistance(string source, string target, int expected) { int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestCalculateIsSymmetric() { string source = "intention"; string target = "execution"; int forward = Method_id_348.Calculate(source, target); int backward = Method_id_348.Calculate(target, source); Assert.Equal(5, forward); Assert.Equal(forward, backward); }
[Fact] public void TestCalculateNullSourceThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_348.Calculate(null, "abc")); }
[Fact] public void TestCalculateNullTargetThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_348.Calculate("abc", null)); }

    }
}
