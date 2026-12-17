using Xunit;

namespace focal.Tests
{
    public class Method_id_498Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestEmptyArrayReturnsZero()
{
    var instance = new Method_id_498();
    int[] array = new int[0];
    long result = instance.CountPairsMath(array);
    Assert.Equal(0, result);
}
[Fact]
public void TestUniqueElementsReturnsZero()
{
    var instance = new Method_id_498();
    int[] array = new int[] { 1, 2, 3, 4, 5 };
    long result = instance.CountPairsMath(array);
    Assert.Equal(0, result);
}
[Fact]
public void TestElementsWithMultipleOccurrencesReturnsCorrectCount()
{
    var instance = new Method_id_498();
    int[] array = new int[] { 1, 1, 1, 2, 2, 3 };
    long result = instance.CountPairsMath(array);
    Assert.Equal(8, result);
}
[Fact]
public void TestNullInputThrowsArgumentNullException()
{
    var instance = new Method_id_498();
    int[] array = null;
    Assert.Throws<ArgumentNullException>(() => instance.CountPairsMath(array));
}

    }
}
