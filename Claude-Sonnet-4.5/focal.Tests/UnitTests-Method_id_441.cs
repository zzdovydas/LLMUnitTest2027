using Xunit;

namespace focal.Tests
{
    public class Method_id_441Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothNumbersAreOneReturnsOne() { int a = 1; int b = 1; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(1, result); }
[Fact] internal void TestBothNumbersEqualReturnsNumber() { int a = 12; int b = 12; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(12, result); }
[Fact] internal void TestCoprimesReturnsOne() { int a = 13; int b = 17; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(1, result); }
[Fact] internal void TestCommonDivisorReturnsGCD() { int a = 12; int b = 18; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(6, result); }
[Fact] internal void TestFirstNumberSmallerReturnsGCD() { int a = 8; int b = 12; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(4, result); }
[Fact] internal void TestSecondNumberSmallerReturnsGCD() { int a = 20; int b = 15; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(5, result); }
[Fact] internal void TestLargeNumbersReturnsGCD() { int a = 100; int b = 50; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(50, result); }
[Fact] internal void TestOneIsMultipleOfOtherReturnsSmaller() { int a = 24; int b = 6; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(6, result); }
[Fact] internal void TestBothNumbersAreTwoReturnsTwo() { int a = 2; int b = 2; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(2, result); }
[Fact] internal void TestNonZeroIndexAndDenominatorReturnsGCD() { int a = 12; int b = 18; int index = 2; int denominator = 2; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(6, result); }
[Fact] internal void TestIndexEqualToSmallerNumberReturnsDenominator() { int a = 5; int b = 10; int index = 5; int denominator = 5; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(5, result); }
[Fact] internal void TestPrimeNumbersReturnOne() { int a = 7; int b = 11; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(1, result); }

    }
}
