using Xunit;

namespace focal.Tests
{
    public class Method_id_493Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestSingleElementArraySkipsLoopAndComputesLength() { var sut = new Method_id_493(); var array = new[] { 7 }; var beginning = 0; var ending = 0; var length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, ending); Assert.Equal(1, length); Assert.Equal(0, beginning); }
[Fact] void TestTwoElementArraySetsEndingToCurrentIndex() { var sut = new Method_id_493(); var array = new[] { 8, 3 }; var beginning = 0; var ending = -1; var length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(1, ending); Assert.Equal(2, length); Assert.Equal(0, beginning); }
[Fact] void TestLargerValueAtFirstCheckedIndexEndsAnomalyBeforeIt() { var sut = new Method_id_493(); var array = new[] { 3, 8, 2 }; var beginning = 0; var ending = -1; var length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(0, ending); Assert.Equal(1, length); Assert.Equal(0, beginning); }
[Fact] void TestNonIncreasingValuesContinueUntilLastElement() { var sut = new Method_id_493(); var array = new[] { 9, 7, 4 }; var beginning = 0; var ending = -1; var length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, ending); Assert.Equal(3, length); Assert.Equal(0, beginning); }
[Fact] void TestBeginningAtLastElementSkipsLoopForLargerArray() { var sut = new Method_id_493(); var array = new[] { 4, 6, 8 }; var beginning = 2; var ending = 2; var length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, ending); Assert.Equal(1, length); Assert.Equal(2, beginning); }
[Fact] void TestBeginningInMiddleUsesIndexBeforeLaterLargerValue() { var sut = new Method_id_493(); var array = new[] { 0, 10, 5, 15 }; var beginning = 1; var ending = -1; var length = 0; sut.FindAnomoly(array, ref beginning, ref ending, ref length); Assert.Equal(2, ending); Assert.Equal(2, length); Assert.Equal(1, beginning); }
[Fact] void TestNullArrayThrowsNullReferenceException() { var sut = new Method_id_493(); var beginning = 0; var ending = 0; var length = 0; Assert.Throws<NullReferenceException>(() => sut.FindAnomoly(null, ref beginning, ref ending, ref length)); }
[Fact] void TestEmptyArrayThrowsIndexOutOfRangeException() { var sut = new Method_id_493(); var array = new int[0]; var beginning = 0; var ending = 0; var length = 0; Assert.Throws<IndexOutOfRangeException>(() => sut.FindAnomoly(array, ref beginning, ref ending, ref length)); }
[Fact] void TestBeginningOutsideArrayThrowsIndexOutOfRangeException() { var sut = new Method_id_493(); var array = new[] { 1, 2, 3 }; var beginning = 3; var ending = 0; var length = 0; Assert.Throws<IndexOutOfRangeException>(() => sut.FindAnomoly(array, ref beginning, ref ending, ref length)); }

    }
}
