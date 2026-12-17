using Xunit;

namespace focal.Tests
{
    public class Method_id_352Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortEmptyArrayDoesNothing() { var obj = new Method_id_352(); var arr = new int[] { }; obj.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSortSingleElementArrayRemainsSame() { var obj = new Method_id_352(); var arr = new int[] {5}; obj.Sort(arr); Assert.Equal(new int[] {5}, arr); }
[Fact] public void TestSortSortedArrayRemainsSame() { var obj = new Method_id_352(); var arr = new int[] {1,2,3,4,5}; obj.Sort(arr); Assert.Equal(new int[] {1,2,3,4,5}, arr); }
[Fact] public void TestSortReverseArraySortedCorrectly() { var obj = new Method_id_352(); var arr = new int[] {5,4,3,2,1}; obj.Sort(arr); Assert.Equal(new int[] {1,2,3,4,5}, arr); }
[Fact] public void TestSortArrayWithDuplicatesSortedCorrectly() { var obj = new Method_id_352(); var arr = new int[] {3,5,2,3,4}; obj.Sort(arr); Assert.Equal(new int[] {2,3,3,4,5}, arr); }
[Fact] public void TestSortArrayWithNegativeNumbersSortedCorrectly() { var obj = new Method_id_352(); var arr = new int[] {-2,-5,0,3,-5}; obj.Sort(arr); Assert.Equal(new int[] {-5,-5,-2,0,3}, arr); }
[Fact] public void TestSortAllElementsEqualArrayRemainsSame() { var obj = new Method_id_352(); var arr = new int[] {7,7,7,7}; obj.Sort(arr); Assert.Equal(new int[] {7,7,7,7}, arr); }

    }
}
