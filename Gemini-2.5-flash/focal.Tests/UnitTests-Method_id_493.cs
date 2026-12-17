using Xunit;

namespace focal.Tests
{
    public class Method_id_493Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementArray() { Method_id_493 sut = new Method_id_493(); int[] array = { 5 }; int beginning = 0; int ending = beginning; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, beginning); Assert.Equal(0, ending); Assert.Equal(1, length); }
[Fact] public void TestBeginningIsLastElementOfMultiElementArray() { Method_id_493 sut = new Method_id_493(); int[] array = { 10, 20, 30 }; int beginning = 2; int ending = beginning; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, beginning); Assert.Equal(2, ending); Assert.Equal(1, length); }
[Fact] public void TestTwoElementArrayDescending() { Method_id_493 sut = new Method_id_493(); int[] array = { 10, 5 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, beginning); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] public void TestTwoElementArrayAscending() { Method_id_493 sut = new Method_id_493(); int[] array = { 5, 10 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, beginning); Assert.Equal(1, ending); Assert.Equal(2, length); }
[Fact] public void TestAnomalyEndsInMiddleOfArray() { Method_id_493 sut = new Method_id_493(); int[] array = { 5, 4, 3, 10, 9 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, beginning); Assert.Equal(2, ending); Assert.Equal(3, length); }
[Fact] public void TestAnomalyContainsDuplicateValuesThenEnds() { Method_id_493 sut = new Method_id_493(); int[] array = { 5, 5, 4, 10, 9 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, beginning); Assert.Equal(2, ending); Assert.Equal(3, length); }
[Fact] public void TestAnomalyExtendsToEndOfArray() { Method_id_493 sut = new Method_id_493(); int[] array = { 10, 9, 8, 7 }; int beginning = 0; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, beginning); Assert.Equal(3, ending); Assert.Equal(4, length); }
[Fact] public void TestAnomalyWithBeginningNotZeroEndsInMiddle() { Method_id_493 sut = new Method_id_493(); int[] array = { 1, 2, 5, 4, 3, 10 }; int beginning = 2; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, beginning); Assert.Equal(4, ending); Assert.Equal(3, length); }
[Fact] public void TestAnomalyWithBeginningNotZeroExtendsToEnd() { Method_id_493 sut = new Method_id_493(); int[] array = { 1, 2, 5, 4 }; int beginning = 2; int ending = 0; int length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, beginning); Assert.Equal(3, ending); Assert.Equal(2, length); }
[Fact] public void TestEmptyArrayThrowsIndexOutOfRangeException() { Method_id_493 sut = new Method_id_493(); int[] array = new int[0]; int beginning = 0; int ending = 0; int length = 0; Assert.Throws<IndexOutOfRangeException>(() => sut.FindAnomoly(array, ref beginning, ref ending, ref length)); }
[Fact] public void TestBeginningIndexOutOfBoundsThrowsIndexOutOfRangeException() { Method_id_493 sut = new Method_id_493(); int[] array = { 1, 2, 3 }; int beginning = 3; int ending = 0; int length = 0; Assert.Throws<IndexOutOfRangeException>(() => sut.FindAnomoly(array, ref beginning, ref ending, ref length)); }

    }
}
