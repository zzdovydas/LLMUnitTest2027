using Xunit;

namespace focal.Tests
{
    public class Method_id_479Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyListReturnsZero() { var instance = new Method_id_479(); var list = new List<int>(); var result = instance.MultiplyAll(list); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementListReturnsElement() { var instance = new Method_id_479(); var list = new List<int> { 5 }; var result = instance.MultiplyAll(list); Assert.Equal(5, result); }
[Fact] internal void TestTwoElementListReturnsProduct() { var instance = new Method_id_479(); var list = new List<int> { 3, 4 }; var result = instance.MultiplyAll(list); Assert.Equal(12, result); }
[Fact] internal void TestThreeElementListReturnsProductOfFirstTwo() { var instance = new Method_id_479(); var list = new List<int> { 2, 3, 5 }; var result = instance.MultiplyAll(list); Assert.Equal(6, result); }
[Fact] internal void TestListWithZeroReturnsZero() { var instance = new Method_id_479(); var list = new List<int> { 0, 5 }; var result = instance.MultiplyAll(list); Assert.Equal(0, result); }
[Fact] internal void TestListWithNegativeNumbers() { var instance = new Method_id_479(); var list = new List<int> { -2, 3 }; var result = instance.MultiplyAll(list); Assert.Equal(-6, result); }
[Fact] internal void TestListWithTwoNegativeNumbers() { var instance = new Method_id_479(); var list = new List<int> { -2, -3 }; var result = instance.MultiplyAll(list); Assert.Equal(6, result); }
[Fact] internal void TestListWithOnesReturnsOne() { var instance = new Method_id_479(); var list = new List<int> { 1, 1 }; var result = instance.MultiplyAll(list); Assert.Equal(1, result); }

    }
}
