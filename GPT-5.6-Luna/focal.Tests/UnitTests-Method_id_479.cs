using Xunit;

namespace focal.Tests
{
    public class Method_id_479Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyListReturnsZero() { var method = new Method_id_479(); var input = new int[0]; var result = method.MultiplyAll(input); Assert.Equal(0, result); }
[Fact] public void TestTwoElementListReturnsProduct() { var method = new Method_id_479(); var input = new int[] { 6, 7 }; var result = method.MultiplyAll(input); Assert.Equal(42, result); }
[Fact] public void TestListWithMoreThanTwoElementsMultipliesOnlyFirstTwo() { var method = new Method_id_479(); var input = new int[] { 3, 4, 100 }; var result = method.MultiplyAll(input); Assert.Equal(12, result); }
[Fact] public void TestListContainingZeroReturnsZero() { var method = new Method_id_479(); var input = new int[] { 8, 0 }; var result = method.MultiplyAll(input); Assert.Equal(0, result); }
[Fact] public void TestNegativeElementsReturnTheirProduct() { var method = new Method_id_479(); var input = new int[] { -6, 7 }; var result = method.MultiplyAll(input); Assert.Equal(-42, result); }
[Fact] public void TestSingleElementListThrowsArgumentOutOfRangeException() { var method = new Method_id_479(); var input = new System.Collections.Generic.List<int> { 9 }; Assert.Throws<System.ArgumentOutOfRangeException>(() => method.MultiplyAll(input)); }
[Fact] public void TestNullListThrowsNullReferenceException() { var method = new Method_id_479(); Assert.Throws<System.NullReferenceException>(() => method.MultiplyAll(null)); }

    }
}
