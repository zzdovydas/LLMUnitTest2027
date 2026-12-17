using Xunit;

namespace focal.Tests
{
    public class Method_id_493Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindAnomolyArrayLengthTwoOrLess() { var obj = new Method_id_493(); int[] array = new int[] { 5, 10 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] public void TestFindAnomolyArrayLengthOne() { var obj = new Method_id_493(); int[] array = new int[] { 5 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, ending); Assert.Equal(1, length); }
[Fact] public void TestFindAnomolyValueLessThanNext() { var obj = new Method_id_493(); int[] array = new int[] { 5, 10, 15 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, ending); Assert.Equal(1, length); }
[Fact] public void TestFindAnomolyValueLessThanLater() { var obj = new Method_id_493(); int[] array = new int[] { 10, 5, 15 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] public void TestFindAnomolyReachesEnd() { var obj = new Method_id_493(); int[] array = new int[] { 10, 5, 2 }; int beginning = 0; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, ending); Assert.Equal(3, length); }
[Fact] public void TestFindAnomolyNonZeroBeginning() { var obj = new Method_id_493(); int[] array = new int[] { 1, 10, 5, 15 }; int beginning = 1; int ending = 0; int length = 0; obj.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, ending); Assert.Equal(2, length); }

    }
}
