using Xunit;

namespace focal.Tests
{
    public class Method_id_463Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckNumberReturnsFalseForZero() { int number = 0; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void CheckNumberReturnsFalseForOne() { int number = 1; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void CheckNumberReturnsFalseForNegativeNumber() { int number = -5; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void CheckNumberReturnsTrueForTwo() { int number = 2; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] public void CheckNumberReturnsTrueForThree() { int number = 3; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] public void CheckNumberReturnsFalseForFour() { int number = 4; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void CheckNumberReturnsFalseForNine() { int number = 9; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void CheckNumberReturnsTrueForTwentyNine() { int number = 29; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] public void CheckNumberReturnsFalseForOneHundred() { int number = 100; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }

    }
}
