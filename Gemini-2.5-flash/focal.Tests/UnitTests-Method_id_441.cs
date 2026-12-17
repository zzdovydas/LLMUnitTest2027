using Xunit;

namespace focal.Tests
{
    public class Method_id_441Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGCDRecursivePositiveNumbersStandard() { int a = 30; int b = 42; int expected = 6; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveOneIsMultipleOfOther() { int a = 10; int b = 5; int expected = 5; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveNumbersCoprime() { int a = 7; int b = 11; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveOneOfNumbersIsOne() { int a = 1; int b = 5; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveBothNumbersAreOne() { int a = 1; int b = 1; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveFirstNumberIsZero() { int a = 0; int b = 5; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveSecondNumberIsZero() { int a = 5; int b = 0; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveBothNumbersAreZero() { int a = 0; int b = 0; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveFirstNumberIsNegative() { int a = -10; int b = 15; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveBothNumbersAreNegative() { int a = -10; int b = -15; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveInitialIndexEqualsSmallerNumber() { int a = 10; int b = 15; int index = 10; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, index, 1); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveInitialDenominatorNotOneAndCommonDivisorFound() { int a = 10; int b = 15; int initialDenominator = 2; int expected = 5; int result = Method_id_441.GCDRecursive(a, b, 0, initialDenominator); Assert.Equal(expected, result); }
[Fact] public void TestGCDRecursiveMinIntValues() { int a = int.MinValue; int b = int.MinValue; int expected = 1; int result = Method_id_441.GCDRecursive(a, b, 0, 1); Assert.Equal(expected, result); }

    }
}
