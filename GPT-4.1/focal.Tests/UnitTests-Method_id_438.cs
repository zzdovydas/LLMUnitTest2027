using Xunit;

namespace focal.Tests
{
    public class Method_id_438Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckIfTheNumberIsPrimeTwoReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(2); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeThreeReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(3); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeFourReturnsFalse() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(4); Assert.False(result); }
[Fact] public void CheckIfTheNumberIsPrimeNegativeReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(-5); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeOneReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(1); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeZeroReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(0); Assert.True(result); }

    }
}
