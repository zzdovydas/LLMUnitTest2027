using Xunit;

namespace focal.Tests
{
    public class Method_id_394Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestNullArrayThrowsNullReferenceException()
{
    int[] array = null;
    System.Action act = () => Method_id_394.selectionSort(array);
    Assert.Throws<System.NullReferenceException>(act);
}
[Fact]
public void TestEmptyArrayReturnsSameEmptyArray()
{
    int[] array = new int[0];
    int[] result = Method_id_394.selectionSort(array);
    Assert.Empty(result);
    Assert.Same(array, result);
}
[Fact]
public void TestSingleElementArrayReturnsSameElement()
{
    int[] array = new[] { 42 };
    int[] result = Method_id_394.selectionSort(array);
    Assert.Equal(new[] { 42 }, result);
    Assert.Same(array, result);
}
[Fact]
public void TestAlreadySortedArrayRemainsSorted()
{
    int[] array = new[] { -3, 0, 2, 7, 11 };
    int[] result = Method_id_394.selectionSort(array);
    Assert.Equal(new[] { -3, 0, 2, 7, 11 }, result);
    Assert.Same(array, result);
}
[Fact]
public void TestReverseSortedArrayIsSortedAscending()
{
    int[] array = new[] { 5, 4, 3, 2, 1 };
    int[] result = Method_id_394.selectionSort(array);
    Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result);
    Assert.Same(array, result);
}
[Fact]
public void TestArrayWithDuplicatesIsSortedAscending()
{
    int[] array = new[] { 4, 2, 4, 1, 2, 1 };
    int[] result = Method_id_394.selectionSort(array);
    Assert.Equal(new[] { 1, 1, 2, 2, 4, 4 }, result);
    Assert.Same(array, result);
}
[Fact]
public void TestNegativeAndExtremeValuesAreSortedAscending()
{
    int[] array = new[] { int.MaxValue, int.MinValue, 0, -1, int.MaxValue, int.MinValue };
    int[] result = Method_id_394.selectionSort(array);
    Assert.Equal(new[] { int.MinValue, int.MinValue, -1, 0, int.MaxValue, int.MaxValue }, result);
    Assert.Same(array, result);
}

    }
}
