using Xunit;

namespace focal.Tests
{
    public class Method_id_25Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothInputsEmptyReturnsEmptyArray() { var instance = new Method_id_25(); int[] input1 = new int[0]; int[] input2 = new int[0]; var result = instance.Merger(input1, input2); Assert.Empty(result); }
[Fact] public void TestFirstArrayEmptySecondNonEmptyReturnsSecond() { var instance = new Method_id_25(); int[] input1 = new int[0]; int[] input2 = new int[] {1,2,3}; var result = instance.Merger(input1, input2); Assert.Equal(new int[] {1,2,3}, result); }
[Fact] public void TestSecondArrayEmptyFirstNonEmptyReturnsFirst() { var instance = new Method_id_25(); int[] input1 = new int[] {4,5,6}; int[] input2 = new int[0]; var result = instance.Merger(input1, input2); Assert.Equal(new int[] {4,5,6}, result); }
[Fact] public void TestBothInputsSortedMergedProperly() { var instance = new Method_id_25(); int[] input1 = new int[] {1,3,5}; int[] input2 = new int[] {2,4,6}; var result = instance.Merger(input1, input2); Assert.Equal(new int[] {1,2,3,4,5,6}, result); }
[Fact] public void TestArraysWithDuplicates() { var instance = new Method_id_25(); int[] input1 = new int[] {1,2,2}; int[] input2 = new int[] {2,3}; var result = instance.Merger(input1, input2); Assert.Equal(new int[] {1,2,2,2,3}, result); }
[Fact] public void TestArraysWithNegativeNumbers() { var instance = new Method_id_25(); int[] input1 = new int[] {-3,-1,0}; int[] input2 = new int[] {-2,2}; var result = instance.Merger(input1, input2); Assert.Equal(new int[] {-3,-2,-1,0,2}, result); }
[Fact] public void TestFirstArrayLonger() { var instance = new Method_id_25(); int[] input1 = new int[] {1,3,5,7}; int[] input2 = new int[] {2,4}; var result = instance.Merger(input1, input2); Assert.Equal(new int[] {1,2,3,4,5,7}, result); }
[Fact] public void TestSecondArrayLonger() { var instance = new Method_id_25(); int[] input1 = new int[] {1,3}; int[] input2 = new int[] {2,4,5,6}; var result = instance.Merger(input1, input2); Assert.Equal(new int[] {1,2,3,4,5,6}, result); }
[Fact] public void TestSecondArrayEqualLengthOverlapInValues() { var instance = new Method_id_25(); int[] input1 = new int[] {2,4,6}; int[] input2 = new int[] {2,5,7}; var result = instance.Merger(input1, input2); Assert.Equal(new int[] {2,2,4,5,6,7}, result); }

    }
}
