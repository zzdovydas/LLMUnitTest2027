using Xunit;

namespace focal.Tests
{
    public class Method_id_479Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMethodId479MultiplyAllEmptyListReturnsZero() { Method_id_479 sut = new Method_id_479(); System.Collections.Generic.IList<int> list = new System.Collections.Generic.List<int>(); int result = sut.MultiplyAll(list); Assert.Equal(0, result); }
[Fact] public void TestMethodId479MultiplyAllTwoElementsReturnsProduct() { Method_id_479 sut = new Method_id_479(); System.Collections.Generic.IList<int> list = new System.Collections.Generic.List<int> { 2, 3 }; int result = sut.MultiplyAll(list); Assert.Equal(6, result); }
[Fact] public void TestMethodId479MultiplyAllMultipleElementsReturnsProductOfFirstTwo() { Method_id_479 sut = new Method_id_479(); System.Collections.Generic.IList<int> list = new System.Collections.Generic.List<int> { 2, 3, 4, 5 }; int result = sut.MultiplyAll(list); Assert.Equal(6, result); }

    }
}
