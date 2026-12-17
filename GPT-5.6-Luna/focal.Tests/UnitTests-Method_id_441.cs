using Xunit;

namespace focal.Tests
{
    public class Method_id_441Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestReturnsDenominatorWhenIndexEqualsSmallerNumber() { int first = 2; int second = 3; int index = 2; int denominator = 9; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(9, result); }
[Fact] void TestReturnsDenominatorWhenIndexExceedsSmallerNumber() { int first = 7; int second = 3; int index = 4; int denominator = 11; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(11, result); }
[Fact] void TestFindsCommonDivisorWhenBothModuloChecksAreTrue() { int first = 6; int second = 9; int index = 1; int denominator = 0; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(3, result); }
[Fact] void TestSkipsNonDivisorWhenFirstModuloCheckIsFalse() { int first = 4; int second = 6; int index = 2; int denominator = 13; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(13, result); }
[Fact] void TestUsesSecondNumberAsSmallerWhenFirstIsGreater() { int first = 6; int second = 4; int index = 1; int denominator = 0; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(2, result); }
[Fact] void TestHandlesEqualNumbers() { int first = 5; int second = 5; int index = 0; int denominator = 0; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(5, result); }
[Fact] void TestPreservesDenominatorWhenSecondModuloCheckIsFalse() { int first = 2; int second = 3; int index = 1; int denominator = 17; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(17, result); }
[Fact] void TestReturnsInitialDenominatorWhenSmallerNumberIsZero() { int first = 0; int second = 5; int index = 0; int denominator = 23; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(23, result); }
[Fact] void TestReturnsInitialDenominatorForNegativeSmallerNumber() { int first = -4; int second = 6; int index = 0; int denominator = 29; int result = Method_id_441.GCDRecursive(first, second, index, denominator); Assert.Equal(29, result); }
[Fact] void TestThrowsDivideByZeroExceptionForNegativeOneIndex() { System.Action action = () => Method_id_441.GCDRecursive(2, 3, -1, 0); System.DivideByZeroException exception = Assert.Throws<System.DivideByZeroException>(action); Assert.NotNull(exception); }

    }
}
