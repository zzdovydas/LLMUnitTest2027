using Xunit;

namespace focal.Tests
{
    public class Method_id_442Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(1)] [InlineData(7)] public void TestIsHappyReturnsTrueForOneAndSeven(int n) { bool result = Method_id_442.IsHappy(n); Assert.True(result); }
[Theory] [InlineData(10)] [InlineData(13)] [InlineData(19)] [InlineData(49)] [InlineData(100)] public void TestIsHappyReturnsTrueWhenSumBecomesOneInLoop(int n) { bool result = Method_id_442.IsHappy(n); Assert.True(result); }
[Fact] public void TestIsHappyReturnsTrueWhenSumBecomesSevenAfterLoop() { int n = 1111111; bool result = Method_id_442.IsHappy(n); Assert.True(result); }
[Theory] [InlineData(2)] [InlineData(4)] [InlineData(9)] [InlineData(20)] [InlineData(0)] public void TestIsHappyReturnsFalseForUnhappyNumbers(int n) { bool result = Method_id_442.IsHappy(n); Assert.False(result); }
[Fact] public void TestIsHappyReturnsFalseForNegativeNumber() { bool result = Method_id_442.IsHappy(-5); Assert.False(result); }

    }
}
