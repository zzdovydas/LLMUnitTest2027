using Xunit;

namespace focal.Tests
{
    public class Method_id_440Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGcdPositiveNumbersASmaller() { int a = 10; int b = 20; int expected = 10; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdPositiveNumbersBSmaller() { int a = 20; int b = 10; int expected = 10; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdPositiveNumbersCoprime() { int a = 7; int b = 13; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdOneIsMultipleOfOther() { int a = 25; int b = 5; int expected = 5; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdEqualPositiveNumbers() { int a = 7; int b = 7; int expected = 7; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdOneNumberIsOne() { int a = 1; int b = 10; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdBothNumbersAreOne() { int a = 1; int b = 1; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdOneNumberIsZeroA() { int a = 0; int b = 10; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdOneNumberIsZeroB() { int a = 10; int b = 0; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdBothNumbersAreZero() { int a = 0; int b = 0; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdOneNumberIsNegativeA() { int a = -10; int b = 5; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdOneNumberIsNegativeB() { int a = 10; int b = -5; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdBothNumbersAreNegative() { int a = -10; int b = -5; int expected = 1; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }
[Fact] public void TestGcdLargePositiveNumbers() { int a = 2147483646; int b = 2147483644; int expected = 2; int actual = Method_id_440.GCD(a, b); Assert.Equal(expected, actual); }

    }
}
