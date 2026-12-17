using Xunit;

namespace focal.Tests
{
    public class Method_id_317Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleDigitNarcissisticNumberReturnsTrue() { var result = Method_id_317.IsNarcissistic(5); Assert.True(result); }
[Fact] public void TestPositiveNarcissisticNumberReturnsTrue() { var result = Method_id_317.IsNarcissistic(153); Assert.True(result); }
[Fact] public void TestPositiveNonNarcissisticNumberReturnsFalse() { var result = Method_id_317.IsNarcissistic(123); Assert.False(result); }
[Fact] public void TestZeroAsInput() { var result = Method_id_317.IsNarcissistic(0); Assert.True(result); }
[Fact] public void TestNegativeNumberReturnsFalse() { var result = Method_id_317.IsNarcissistic(-153); Assert.False(result); }

    }
}
