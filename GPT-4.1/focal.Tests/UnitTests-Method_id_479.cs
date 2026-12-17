using Xunit;

namespace focal.Tests
{
    public class Method_id_479Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MultiplyAllEmptyListReturnsZero() { var instance = new Method_id_479(); var list = new List<int>(); var result = instance.MultiplyAll(list); Assert.Equal(0, result); }
[Fact] public void MultiplyAllListWithOneElementThrowsArgumentOutOfRangeException() { var instance = new Method_id_479(); var list = new List<int> { 2 }; Assert.Throws<ArgumentOutOfRangeException>(() => instance.MultiplyAll(list)); }
[Fact] public void MultiplyAllListWithTwoElementsReturnsProduct() { var instance = new Method_id_479(); var list = new List<int> { 3, 5 }; var result = instance.MultiplyAll(list); Assert.Equal(15, result); }
[Fact] public void MultiplyAllListWithMoreThanTwoElementsIgnoresRest() { var instance = new Method_id_479(); var list = new List<int> { 4, 2, 9, 8 }; var result = instance.MultiplyAll(list); Assert.Equal(8, result); }

    }
}
