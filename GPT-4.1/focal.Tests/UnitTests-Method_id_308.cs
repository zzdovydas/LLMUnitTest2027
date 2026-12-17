using Xunit;

namespace focal.Tests
{
    public class Method_id_308Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var method = new Method_id_308(); var result = method.Sort(new int[0]); Assert.Equal(new int[0], result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var method = new Method_id_308(); var result = method.Sort(new int[] { 42 }); Assert.Equal(new int[] { 42 }, result); }
[Fact] public void TestAlreadySortedArrayReturnsSameArray() { var method = new Method_id_308(); var input = new int[] { 1, 2, 3, 4, 5 }; var result = method.Sort((int[])input.Clone()); Assert.Equal(input, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { var method = new Method_id_308(); var input = new int[] { 5, 4, 3, 2, 1 }; var expected = new int[] { 1, 2, 3, 4, 5 }; var result = method.Sort(input); Assert.Equal(expected, result); }
[Fact] public void TestUnsortedArrayReturnsSortedArray() { var method = new Method_id_308(); var input = new int[] { 4, 2, 5, 1, 3 }; var expected = new int[] { 1, 2, 3, 4, 5 }; var result = method.Sort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithDuplicateElementsReturnsSortedArray() { var method = new Method_id_308(); var input = new int[] { 4, 2, 2, 3, 1, 4 }; var expected = new int[] { 1, 2, 2, 3, 4, 4 }; var result = method.Sort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithNegativeAndPositiveNumbersReturnsSortedArray() { var method = new Method_id_308(); var input = new int[] { -3, 0, 2, -1, 5 }; var expected = new int[] { -3, -1, 0, 2, 5 }; var result = method.Sort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithAllEqualElementsReturnsSameArray() { var method = new Method_id_308(); var input = new int[] { 7, 7, 7, 7 }; var result = method.Sort(input); Assert.Equal(input, result); }

    }
}
