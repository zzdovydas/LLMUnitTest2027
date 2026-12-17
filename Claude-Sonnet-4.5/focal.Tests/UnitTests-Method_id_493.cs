using Xunit;

namespace focal.Tests
{
    public class Method_id_493Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestArrayLengthTwoSetsEndingToOne() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 5, 3 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] internal void TestArrayLengthOneSetsEndingToZero() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 5 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, ending); Assert.Equal(1, length); }
[Fact] internal void TestAnomolyEndsWhenValueIncreases() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 5, 4, 3, 2, 6, 7 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(3, ending); Assert.Equal(4, length); }
[Fact] internal void TestAnomolyEndsAtLastElementWhenNoIncrease() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 10, 9, 8, 7, 6 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(4, ending); Assert.Equal(5, length); }
[Fact] internal void TestBeginningNotAtZero() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 1, 2, 8, 7, 6, 9 }; int beginning = 2; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(4, ending); Assert.Equal(3, length); }
[Fact] internal void TestArrayLengthThreeWithIncreasingValue() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 5, 3, 7 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] internal void TestArrayLengthThreeDecreasing() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 5, 4, 3 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, ending); Assert.Equal(3, length); }
[Fact] internal void TestEqualValuesEndsAtLast() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 5, 5, 5, 5 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(3, ending); Assert.Equal(4, length); }
[Fact] internal void TestImmediateIncrease() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 5, 6, 7, 8 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, ending); Assert.Equal(1, length); }
[Fact] internal void TestBeginningAtLastIndex() { Method_id_493 sut = new Method_id_493(); int[] array = new int[] { 1, 2, 3, 5 }; int beginning = 3; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(3, ending); Assert.Equal(1, length); }

    }
}
