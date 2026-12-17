using Xunit;

namespace focal.Tests
{
    public class Method_id_493Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSmallArrayLengthTwoSetsEndingToLastIndex() { var obj = new Method_id_493(); int[] array = new int[] { 1, 2 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, beginning); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] public void TestSingleElementArrayLoopNotExecuted() { var obj = new Method_id_493(); int[] array = new int[] { 7 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, ending); Assert.Equal(1, length); }
[Fact] public void TestLargerValueFoundEndsBeforeIt() { var obj = new Method_id_493(); int[] array = new int[] { 3, 2, 5, 1 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] public void TestDescendingArrayEndsAtLastIndex() { var obj = new Method_id_493(); int[] array = new int[] { 5, 4, 3 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, ending); Assert.Equal(3, length); }
[Fact] public void TestBeginningInMiddleOfArray() { var obj = new Method_id_493(); int[] array = new int[] { 1, 5, 4, 3, 2 }; int beginning = 1; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(4, ending); Assert.Equal(4, length); }
[Fact] public void TestImmediateLargerNextElementGivesLengthOne() { var obj = new Method_id_493(); int[] array = new int[] { 1, 2, 3 }; int beginning = 0; int ending = 5; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, ending); Assert.Equal(1, length); }
[Fact] public void TestBeginningAtLastIndexLoopNotExecuted() { var obj = new Method_id_493(); int[] array = new int[] { 1, 2, 3 }; int beginning = 2; int ending = 2; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, ending); Assert.Equal(1, length); }
[Fact] public void TestEqualValuesContinueUntilLastIndex() { var obj = new Method_id_493(); int[] array = new int[] { 4, 4, 4, 4 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(3, ending); Assert.Equal(4, length); }

    }
}
