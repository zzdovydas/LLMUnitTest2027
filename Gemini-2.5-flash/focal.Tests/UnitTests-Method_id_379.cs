using Xunit;

namespace focal.Tests
{
    public class Method_id_379Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIsPrimeNegativeNumberReturnsFalse() { int number = -5; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeZeroReturnsFalse() { int number = 0; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeOneReturnsFalse() { int number = 1; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeTwoReturnsTrue() { int number = 2; bool result = Method_id_379.IsPrime(number); Assert.True(result); }
[Fact] public void TestIsPrimeThreeReturnsTrue() { int number = 3; bool result = Method_id_379.IsPrime(number); Assert.True(result); }
[Fact] public void TestIsPrimeEvenNumberFourReturnsFalse() { int number = 4; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeMultipleOfThreeNineReturnsFalse() { int number = 9; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeSixReturnsFalse() { int number = 6; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeFiveReturnsTrue() { int number = 5; bool result = Method_id_379.IsPrime(number); Assert.True(result); }
[Fact] public void TestIsPrimeSevenReturnsTrue() { int number = 7; bool result = Method_id_379.IsPrime(number); Assert.True(result); }
[Fact] public void TestIsPrimeTwentyThreeReturnsTrue() { int number = 23; bool result = Method_id_379.IsPrime(number); Assert.True(result); }
[Fact] public void TestIsPrimeTwentyFiveReturnsFalse() { int number = 25; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeFortyNineReturnsFalse() { int number = 49; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeSeventySevenReturnsFalse() { int number = 77; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeNinetyOneReturnsFalse() { int number = 91; bool result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestIsPrimeTwentyNineReturnsTrue() { int number = 29; bool result = Method_id_379.IsPrime(number); Assert.True(result); }
[Fact] public void TestIsPrimeLargePrime997ReturnsTrue() { int number = 997; bool result = Method_id_379.IsPrime(number); Assert.True(result); }
[Fact] public void TestIsPrimeLargeComposite999ReturnsFalse() { int number = 999; bool result = Method_id_379.IsPrime(number); Assert.False(result); }

    }
}
