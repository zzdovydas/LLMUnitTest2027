using Xunit;

namespace focal.Tests
{
    public class Method_id_479Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MultiplyAllEmptyListReturnsZero() { var instance = new Method_id_479(); var list = new List<int>(); var result = instance.MultiplyAll(list); Assert.Equal(0, result); }
[Fact] public void MultiplyAllTwoElementsReturnsProduct() { var instance = new Method_id_479(); var list = new List<int> { 3, 4 }; var result = instance.MultiplyAll(list); Assert.Equal(12, result); }
[Fact] public void MultiplyAllMoreThanTwoElementsReturnsProductOfFirstTwo() { var instance = new Method_id_479(); var list = new List<int> { 5, 2, 9 }; var result = instance.MultiplyAll(list); Assert.Equal(10, result); }
[Fact] public void MultiplyAllOneElementThrowsArgumentOutOfRangeException() { var instance = new Method_id_479(); var list = new List<int> { 5 }; Assert.Throws<ArgumentOutOfRangeException>(() => instance.MultiplyAll(list)); }

    }
}
