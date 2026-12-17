using Xunit;

namespace focal.Tests
{
    public class Method_id_479Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyListReturnsZero() { var obj = new Method_id_479(); var result = obj.MultiplyAll(new List<int>()); Assert.Equal(0, result); }
[Fact] public void TestTwoElementsReturnsProduct() { var obj = new Method_id_479(); var result = obj.MultiplyAll(new List<int> { 3, 4 }); Assert.Equal(12, result); }
[Fact] public void TestMoreThanTwoElementsMultipliesOnlyFirstTwo() { var obj = new Method_id_479(); var result = obj.MultiplyAll(new List<int> { 2, 5, 10 }); Assert.Equal(10, result); }
[Fact] public void TestNegativeNumbersReturnsProduct() { var obj = new Method_id_479(); var result = obj.MultiplyAll(new List<int> { -2, 5 }); Assert.Equal(-10, result); }
[Fact] public void TestZeroElementReturnsZero() { var obj = new Method_id_479(); var result = obj.MultiplyAll(new List<int> { 0, 7 }); Assert.Equal(0, result); }
[Fact] public void TestSingleElementThrowsArgumentOutOfRangeException() { var obj = new Method_id_479(); Assert.Throws<ArgumentOutOfRangeException>(() => obj.MultiplyAll(new List<int> { 5 })); }
[Fact] public void TestNullListThrowsNullReferenceException() { var obj = new Method_id_479(); Assert.Throws<NullReferenceException>(() => obj.MultiplyAll(null)); }

    }
}
