using Xunit;

namespace focal.Tests
{
    public class Method_id_494Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseWithFullArrayReversesSection() { var obj = new Method_id_494(); int[] array = { 1, 2, 3, 4, 5 }; int[] expected = { 1, 4, 3, 2, 5 }; obj.Reverse(array, 1, 3); Assert.Equal(expected, array); }
[Fact] public void TestReverseSingleElementDoesNotChangeArray() { var obj = new Method_id_494(); int[] array = { 10, 20, 30 }; int[] expected = { 10, 20, 30 }; obj.Reverse(array, 1, 1); Assert.Equal(expected, array); }
[Fact] public void TestReverseWholeArrayReversesAll() { var obj = new Method_id_494(); int[] array = { 1, 2, 3, 4 }; int[] expected = { 4, 3, 2, 1 }; obj.Reverse(array, 0, 3); Assert.Equal(expected, array); }
[Fact] public void TestReverseWithBeginAndEndIndicesAreSame() { var obj = new Method_id_494(); int[] array = { 5 }; int[] expected = { 5 }; obj.Reverse(array, 0, 0); Assert.Equal(expected, array); }
[Fact] public void TestReverseWithEmptyArrayThrowsArgumentOutOfRangeException() { var obj = new Method_id_494(); int[] array = new int[0]; Assert.Throws<ArgumentOutOfRangeException>(() => obj.Reverse(array, 0, 0)); }

    }
}
