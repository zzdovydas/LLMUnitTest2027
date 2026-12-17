using Xunit;

namespace focal.Tests
{
    public class Method_id_441Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBaseCaseReturnsDenominator() { int a = 5; int b = 10; int index = 5; int denominator = 42; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(42, result); }
[Fact] public void TestALessThanBReturnsCorrectGCD() { int a = 12; int b = 18; int index = 0; int denominator = 1; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(6, result); }
[Fact] public void TestAGreaterThanBReturnsCorrectGCD() { int a = 18; int b = 12; int index = 0; int denominator = 1; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(6, result); }
[Fact] public void TestRelativelyPrimeNumbersReturnOne() { int a = 7; int b = 13; int index = 0; int denominator = 1; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(1, result); }
[Fact] public void TestOneIsMultipleOfOtherReturnsSmallerNumber() { int a = 5; int b = 25; int index = 0; int denominator = 1; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(5, result); }

    }
}
