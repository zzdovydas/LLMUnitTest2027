using Xunit;

namespace focal.Tests
{
    public class Method_id_438Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestCompositeNumberReturnsFalse()
{
    var instance = new Method_id_438();
    bool result = instance.CheckIfTheNumberIsPrime(4);
    Assert.False(result);
}
[Fact]
public void TestPrimeNumberReturnsTrue()
{
    var instance = new Method_id_438();
    bool result = instance.CheckIfTheNumberIsPrime(5);
    Assert.True(result);
}
[Fact]
public void TestNumberTwoReturnsTrue()
{
    var instance = new Method_id_438();
    bool result = instance.CheckIfTheNumberIsPrime(2);
    Assert.True(result);
}
[Fact]
public void TestNumberLessOrEqualOneReturnsTrue()
{
    var instance = new Method_id_438();
    bool result = instance.CheckIfTheNumberIsPrime(1);
    Assert.True(result);
}

    }
}
