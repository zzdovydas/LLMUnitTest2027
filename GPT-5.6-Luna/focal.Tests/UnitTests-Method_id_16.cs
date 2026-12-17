using Xunit;

namespace focal.Tests
{
    public class Method_id_16Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void BubbleSortNullArrayThrowsNullReferenceException()
{
    int[] values = null;
    System.Action act = () => Method_id_16.Bubble_Sort(values);

    Assert.Throws<System.NullReferenceException>(act);
}
[Fact]
void BubbleSortEmptyArrayLeavesArrayUnchanged()
{
    int[] values = System.Array.Empty<int>();
    int[] expected = System.Array.Empty<int>();

    Method_id_16.Bubble_Sort(values);

    Assert.Equal(expected, values);
}
[Fact]
void BubbleSortSingleElementArrayLeavesArrayUnchanged()
{
    int[] values = new[] { 42 };
    int[] expected = new[] { 42 };

    Method_id_16.Bubble_Sort(values);

    Assert.Equal(expected, values);
}
[Fact]
void BubbleSortAlreadySortedArrayLeavesOrderUnchanged()
{
    int[] values = new[] { -3, 0, 0, 7, 12 };
    int[] expected = new[] { -3, 0, 0, 7, 12 };

    Method_id_16.Bubble_Sort(values);

    Assert.Equal(expected, values);
}
[Fact]
void BubbleSortReverseOrderedArraySortsAscending()
{
    int[] values = new[] { 5, 4, 3, 2, 1 };
    int[] expected = new[] { 1, 2, 3, 4, 5 };

    Method_id_16.Bubble_Sort(values);

    Assert.Equal(expected, values);
}
[Fact]
void BubbleSortArrayWithDuplicatesAndNegativeValuesSortsAscending()
{
    int[] values = new[] { 3, -1, 3, 2, -1, 0, 2 };
    int[] expected = new[] { -1, -1, 0, 2, 2, 3, 3 };

    Method_id_16.Bubble_Sort(values);

    Assert.Equal(expected, values);
}
[Fact]
void BubbleSortExtremeIntegerValuesSortsAscending()
{
    int[] values = new[] { 0, int.MaxValue, int.MinValue, -1 };
    int[] expected = new[] { int.MinValue, -1, 0, int.MaxValue };

    Method_id_16.Bubble_Sort(values);

    Assert.Equal(expected, values);
}

    }
}
