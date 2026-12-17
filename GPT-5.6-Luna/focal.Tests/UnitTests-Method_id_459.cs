using Xunit;

namespace focal.Tests
{
    public class Method_id_459Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeCountReturnsOnlyInitialZero() { var expected = new[] { 0 }; var actual = Method_id_459.GetSequence(-1); Assert.Equal(expected, actual); }
[Fact] public void TestZeroCountReturnsOnlyInitialZero() { var expected = new[] { 0 }; var actual = Method_id_459.GetSequence(0); Assert.Equal(expected, actual); }
[Fact] public void TestOneCountReturnsZeroAndOne() { var expected = new[] { 0, 1 }; var actual = Method_id_459.GetSequence(1); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleCountReturnsFibonacciSequence() { var expected = new[] { 0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55 }; var actual = Method_id_459.GetSequence(10); Assert.Equal(expected, actual); }

    }
}
