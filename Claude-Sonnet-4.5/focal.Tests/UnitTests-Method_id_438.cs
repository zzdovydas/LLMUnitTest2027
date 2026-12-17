using Xunit;

namespace focal.Tests
{
    public class Method_id_438Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrimeNumberTwo() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(2); Assert.True(result); }
[Fact] public void TestPrimeNumberThree() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(3); Assert.True(result); }
[Fact] public void TestPrimeNumberFive() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(5); Assert.True(result); }
[Fact] public void TestPrimeNumberSeven() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(7); Assert.True(result); }
[Fact] public void TestPrimeNumberEleven() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(11); Assert.True(result); }
[Fact] public void TestPrimeNumberThirteen() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(13); Assert.True(result); }
[Fact] public void TestCompositeNumberFour() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(4); Assert.False(result); }
[Fact] public void TestCompositeNumberSix() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(6); Assert.False(result); }
[Fact] public void TestCompositeNumberEight() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(8); Assert.False(result); }
[Fact] public void TestCompositeNumberNine() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(9); Assert.False(result); }
[Fact] public void TestCompositeNumberTen() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(10); Assert.False(result); }
[Fact] public void TestNumberOne() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(1); Assert.True(result); }
[Fact] public void TestNumberZero() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(0); Assert.True(result); }
[Fact] public void TestNegativeNumber() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(-5); Assert.True(result); }
[Fact] public void TestLargePrimeNumber() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(17); Assert.True(result); }
[Fact] public void TestLargeCompositeNumber() { var instance = new Method_id_438(); var result = instance.CheckIfTheNumberIsPrime(100); Assert.False(result); }

    }
}
