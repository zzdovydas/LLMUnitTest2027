using Xunit;

namespace focal.Tests
{
    public class Method_id_442Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestOneIsHappy() { var input = 1; var result = Method_id_442.IsHappy(input); Assert.True(result); }
[Fact] void TestSevenIsHappy() { var input = 7; var result = Method_id_442.IsHappy(input); Assert.True(result); }
[Fact] void TestTwoIsNotHappy() { var input = 2; var result = Method_id_442.IsHappy(input); Assert.False(result); }
[Fact] void TestZeroIsNotHappy() { var input = 0; var result = Method_id_442.IsHappy(input); Assert.False(result); }
[Fact] void TestNegativeNumberIsNotHappy() { var input = -5; var result = Method_id_442.IsHappy(input); Assert.False(result); }
[Fact] void TestTenReachesOneAndIsHappy() { var input = 10; var result = Method_id_442.IsHappy(input); Assert.True(result); }
[Fact] void TestElevenExitsWithNonHappySingleDigit() { var input = 11; var result = Method_id_442.IsHappy(input); Assert.False(result); }
[Fact] void TestNineteenIsHappyAfterMultipleIterations() { var input = 19; var result = Method_id_442.IsHappy(input); Assert.True(result); }
[Fact] void TestTwoThousandOneHundredElevenReachesSeven() { var input = 2111; var result = Method_id_442.IsHappy(input); Assert.True(result); }
[Fact] void TestMaximumIntegerIsNotHappy() { var input = int.MaxValue; var result = Method_id_442.IsHappy(input); Assert.False(result); }

    }
}
