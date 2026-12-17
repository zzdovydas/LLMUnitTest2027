using Xunit;

namespace focal.Tests
{
    public class Method_id_438Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForZero() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(0); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForOne() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(1); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForNegativeNumber() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(-5); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForTwo() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(2); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForThree() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(3); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForAPrimeNumber() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(7); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForALargerPrimeNumber() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(17); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsFalseForSmallestCompositeNumber() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(4); Assert.False(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsFalseForEvenCompositeNumber() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(6); Assert.False(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsFalseForOddCompositeNumber() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(9); Assert.False(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsFalseForALargerCompositeNumber() { Method_id_438 instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(25); Assert.False(result); }

    }
}
