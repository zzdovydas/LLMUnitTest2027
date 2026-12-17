using Xunit;

namespace focal.Tests
{
    public class Method_id_338Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrimeNumberWithMultipleChecks() { var result = Method_id_338.IsPrime(17, 10); Assert.True(result); }
[Fact] public void TestCompositeNumberWithMultipleChecks() { var result = Method_id_338.IsPrime(15, 10); Assert.False(result); }
[Fact] public void TestPrimeNumberWithSingleCheck() { var result = Method_id_338.IsPrime(7, 1); Assert.True(result); }
[Fact] public void TestCompositeNumberWithSingleCheck() { var result = Method_id_338.IsPrime(9, 1); Assert.False(result); }
[Fact] public void TestSmallPrimeNumber() { var result = Method_id_338.IsPrime(3, 5); Assert.True(result); }
[Fact] public void TestSmallCompositeNumber() { var result = Method_id_338.IsPrime(4, 5); Assert.False(result); }
[Fact] public void TestLargePrimeNumber() { var result = Method_id_338.IsPrime(97, 20); Assert.True(result); }
[Fact] public void TestLargeCompositeNumber() { var result = Method_id_338.IsPrime(99, 20); Assert.False(result); }
[Fact] public void TestNumberTwoWithMultipleChecks() { var result = Method_id_338.IsPrime(2, 10); Assert.True(result); }
[Fact] public void TestNumberOneWithMultipleChecks() { var result = Method_id_338.IsPrime(1, 10); Assert.True(result); }
[Fact] public void TestZeroTimesToCheck() { var result = Method_id_338.IsPrime(17, 0); Assert.True(result); }
[Fact] public void TestPrimeNumberWithHighIterations() { var result = Method_id_338.IsPrime(13, 50); Assert.True(result); }
[Fact] public void TestCompositeNumberWithHighIterations() { var result = Method_id_338.IsPrime(14, 50); Assert.False(result); }
[Fact] public void TestPrimeNumberEleven() { var result = Method_id_338.IsPrime(11, 15); Assert.True(result); }
[Fact] public void TestCompositeNumberSix() { var result = Method_id_338.IsPrime(6, 15); Assert.False(result); }

    }
}
