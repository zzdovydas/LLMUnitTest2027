using Xunit;

namespace focal.Tests
{
    public class Method_id_441Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGCDRecursiveNoCommonDivisorsReturnsOne() { var result = Method_id_441.GCDRecursive(8, 27, 1, 1); Assert.Equal(1, result); }
[Fact] public void TestGCDRecursiveCommonDivisorAtBeginning() { var result = Method_id_441.GCDRecursive(4, 6, 1, 1); Assert.Equal(2, result); }
[Fact] public void TestGCDRecursiveEarlyIndexEqualsSmallerNumber() { var result = Method_id_441.GCDRecursive(5, 9, 5, 3); Assert.Equal(3, result); }
[Fact] public void TestGCDRecursiveIndexStartsZero() { var result = Method_id_441.GCDRecursive(12, 18, 0, 1); Assert.Equal(6, result); }
[Fact] public void TestGCDRecursiveSameNumbers() { var result = Method_id_441.GCDRecursive(7, 7, 1, 1); Assert.Equal(7, result); }
[Fact] public void TestGCDRecursiveOneNumberIsOne() { var result = Method_id_441.GCDRecursive(1, 9, 1, 1); Assert.Equal(1, result); }
[Fact] public void TestGCDRecursiveNegativeInputs() { var result = Method_id_441.GCDRecursive(-8, -12, 1, 1); Assert.Equal(4, result); }

    }
}
