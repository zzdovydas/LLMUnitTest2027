using Xunit;

namespace focal.Tests
{
    public class Method_id_38Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedInputReturnsSameArray() { var instance = new Method_id_38(); int[] input = {1,2,3,4,5}; int[] expected = {1,2,3,4,5}; var result = instance.Sorter((int[])input.Clone()); Assert.Equal(expected, result); }
[Fact] public void TestUnsortedInputReturnsSortedArray() { var instance = new Method_id_38(); int[] input = {5,1,4,2,3}; int[] expected = {1,2,3,4,5}; var result = instance.Sorter((int[])input.Clone()); Assert.Equal(expected, result); }
[Fact] public void TestReversedInputReturnsSortedArray() { var instance = new Method_id_38(); int[] input = {5,4,3,2,1}; int[] expected = {1,2,3,4,5}; var result = instance.Sorter((int[])input.Clone()); Assert.Equal(expected, result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_38(); int[] input = {42}; int[] expected = {42}; var result = instance.Sorter((int[])input.Clone()); Assert.Equal(expected, result); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_38(); int[] input = new int[0]; int[] expected = new int[0]; var result = instance.Sorter((int[])input.Clone()); Assert.Equal(expected, result); }
[Fact] public void TestAllElementsEqualReturnsSameArray() { var instance = new Method_id_38(); int[] input = {7,7,7,7}; int[] expected = {7,7,7,7}; var result = instance.Sorter((int[])input.Clone()); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithNegativeNumbersSortsCorrectly() { var instance = new Method_id_38(); int[] input = {3,-2,0,-5,8}; int[] expected = {-5,-2,0,3,8}; var result = instance.Sorter((int[])input.Clone()); Assert.Equal(expected, result); }

    }
}
