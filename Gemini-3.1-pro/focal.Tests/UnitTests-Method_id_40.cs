using Xunit;

namespace focal.Tests
{
    public class Method_id_40Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestInsertionSortRandomElements()
{
    int[] input = new int[] { 5, 2, 4, 6, 1, 3 };
    int[] expected = new int[] { 1, 2, 3, 4, 5, 6 };
    Method_id_40.InsertionSort(input);
    Assert.Equal(expected, input);
}
[Fact]
public void TestInsertionSortAlreadySorted()
{
    int[] input = new int[] { 1, 2, 3, 4, 5 };
    int[] expected = new int[] { 1, 2, 3, 4, 5 };
    Method_id_40.InsertionSort(input);
    Assert.Equal(expected, input);
}
[Fact]
public void TestInsertionSortReverseSorted()
{
    int[] input = new int[] { 5, 4, 3, 2, 1 };
    int[] expected = new int[] { 1, 2, 3, 4, 5 };
    Method_id_40.InsertionSort(input);
    Assert.Equal(expected, input);
}
[Fact]
public void TestInsertionSortEmptyArray()
{
    int[] input = new int[0];
    int[] expected = new int[0];
    Method_id_40.InsertionSort(input);
    Assert.Equal(expected, input);
}
[Fact]
public void TestInsertionSortSingleElement()
{
    int[] input = new int[] { 42 };
    int[] expected = new int[] { 42 };
    Method_id_40.InsertionSort(input);
    Assert.Equal(expected, input);
}
[Fact]
public void TestInsertionSortNullArrayThrowsNullReferenceException()
{
    int[] input = null;
    Assert.Throws<System.NullReferenceException>(() => Method_id_40.InsertionSort(input));
}

    }
}
