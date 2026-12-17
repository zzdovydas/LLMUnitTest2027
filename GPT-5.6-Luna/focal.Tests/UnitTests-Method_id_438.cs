using Xunit;

namespace focal.Tests
{
    public class Method_id_438Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForTwo() { var method = new Method_id_438(); var result = method.CheckIfTheNumberIsPrime(2); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForThree() { var method = new Method_id_438(); var result = method.CheckIfTheNumberIsPrime(3); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsFalseForCompositeNumber() { var method = new Method_id_438(); var result = method.CheckIfTheNumberIsPrime(4); Assert.False(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForOne() { var method = new Method_id_438(); var result = method.CheckIfTheNumberIsPrime(1); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForZero() { var method = new Method_id_438(); var result = method.CheckIfTheNumberIsPrime(0); Assert.True(result); }
[Fact] public void CheckIfTheNumberIsPrimeReturnsTrueForNegativeNumber() { var method = new Method_id_438(); var result = method.CheckIfTheNumberIsPrime(-7); Assert.True(result); }

    }
}
