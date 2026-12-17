using Xunit;

namespace focal.Tests
{
    public class Method_id_493Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestArrayLengthTwoEndingSetToLastElement() { var instance = new Method_id_493(); int[] array = new int[] { 2, 1 }; int beginning = 0; int ending = 0; int length = 0; instance.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] public void TestArrayLengthGreaterThanTwoEndingSetWhenValueIncreases() { var instance = new Method_id_493(); int[] array = new int[] { 3, 1, 4, 5 }; int beginning = 0; int ending = 0; int length = 0; instance.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] public void TestAnomolyExtendsToLastElement() { var instance = new Method_id_493(); int[] array = new int[] { 5, 4, 3, 2 }; int beginning = 0; int ending = 0; int length = 0; instance.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(3, ending); Assert.Equal(4, length); }
[Fact] public void TestBeginningNotAtZero() { var instance = new Method_id_493(); int[] array = new int[] { 8, 5, 3, 2, 1, 10 }; int beginning = 2; int ending = 0; int length = 0; instance.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(4, ending); Assert.Equal(3, length); }

    }
}
