using Xunit;

namespace focal.Tests
{
    public class Method_id_441Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCommonDivisorFoundReturnsGreatest() { int a = 12; int b = 18; int index = 0; int denominator = 1; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(6, result); }
[Fact] public void TestIndexNotLessThanSmallerReturnsDenominator() { int a = 5; int b = 10; int index = 5; int denominator = 7; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(7, result); }
[Fact] public void TestFirstArgumentLargerUsesSecondAsSmaller() { int a = 18; int b = 12; int index = 0; int denominator = 1; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(6, result); }
[Fact] public void TestCoprimeNumbersReturnsOne() { int a = 7; int b = 5; int index = 0; int denominator = 1; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(1, result); }
[Fact] public void TestEqualNumbersReturnsNumber() { int a = 6; int b = 6; int index = 0; int denominator = 1; int result = Method_id_441.GCDRecursive(a, b, index, denominator); Assert.Equal(6, result); }

    }
}
