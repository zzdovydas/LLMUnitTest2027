using Xunit;

namespace focal.Tests
{
    public class Method_id_387Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNZeroReturnsPrev() { int n = 0; int val = 1; int prev = 0; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(0, result); }
[Fact] public void TestNOneReturnsVal() { int n = 1; int val = 1; int prev = 0; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(1, result); }
[Fact] public void TestNTwoRecursesOnceReturnsSum() { int n = 2; int val = 1; int prev = 0; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(1, result); }
[Fact] public void TestNTenReturnsFiftyFive() { int n = 10; int val = 1; int prev = 0; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(55, result); }
[Fact] public void TestNZeroWithCustomValuesReturnsPrev() { int result = Method_id_387.fibonacciRecursivelyEfficient(0, 7, 3); Assert.Equal(3, result); }
[Fact] public void TestNThreeWithCustomSeedValues() { int result = Method_id_387.fibonacciRecursivelyEfficient(3, 2, 1); Assert.Equal(5, result); }

    }
}
