using Xunit;

namespace focal.Tests
{
    public class Method_id_306Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsUnchanged() { var method = new Method_id_306(); int[] arr = new int[0]; var expected = new int[0]; method.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var method = new Method_id_306(); int[] arr = new int[] {5}; var expected = new int[] {5}; method.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { var method = new Method_id_306(); int[] arr = new int[] {1,2,3,4,5}; var expected = new int[] {1,2,3,4,5}; method.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestUnsortedArrayIsSorted() { var method = new Method_id_306(); int[] arr = new int[] {5,3,4,1,2}; var expected = new int[] {1,2,3,4,5}; method.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { var method = new Method_id_306(); int[] arr = new int[] {5,4,3,2,1}; var expected = new int[] {1,2,3,4,5}; method.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { var method = new Method_id_306(); int[] arr = new int[] {2,3,2,1,1}; var expected = new int[] {1,1,2,2,3}; method.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { var method = new Method_id_306(); int[] arr = new int[] {-1,-3,2,0,1}; var expected = new int[] {-3,-1,0,1,2}; method.Sort(arr); Assert.Equal(expected, arr); }

    }
}
