using Xunit;

namespace focal.Tests
{
    public class Method_id_495Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDescendingArrayReturnsTrue() { var sut = new Method_id_495(); var array = new[] { 9, 7, 7, 2 }; var result = sut.SectionSortedDescending(array, 0, 3); Assert.True(result); }
[Fact] public void TestAscendingPairAtEndReturnsFalse() { var sut = new Method_id_495(); var array = new[] { 1, 2, 3 }; var result = sut.SectionSortedDescending(array, 0, 2); Assert.False(result); }
[Fact] public void TestUnsortedPairAfterDescendingSuffixReturnsFalse() { var sut = new Method_id_495(); var array = new[] { 1, 5, 4, 3 }; var result = sut.SectionSortedDescending(array, 0, 3); Assert.False(result); }
[Fact] public void TestSingleElementRangeReturnsTrue() { var sut = new Method_id_495(); var array = new[] { 42 }; var result = sut.SectionSortedDescending(array, 0, 0); Assert.True(result); }
[Fact] public void TestSortedSubrangeReturnsTrue() { var sut = new Method_id_495(); var array = new[] { 1, 5, 4, 3, 9 }; var result = sut.SectionSortedDescending(array, 1, 3); Assert.True(result); }
[Fact] public void TestEmptyArrayWithEmptyRangeReturnsTrue() { var sut = new Method_id_495(); var array = System.Array.Empty<int>(); var result = sut.SectionSortedDescending(array, 0, -1); Assert.True(result); }
[Fact] public void TestReversedRangeReturnsTrue() { var sut = new Method_id_495(); var array = new[] { 1, 2, 3 }; var result = sut.SectionSortedDescending(array, 2, 1); Assert.True(result); }
[Fact] public void TestEndingBeyondArrayThrowsIndexOutOfRangeException() { var sut = new Method_id_495(); var array = new[] { 1, 2 }; var action = () => sut.SectionSortedDescending(array, 0, 2); var exception = Assert.Throws<System.IndexOutOfRangeException>(action); Assert.NotNull(exception); }
[Fact] public void TestNullArrayWithActiveRangeThrowsNullReferenceException() { var sut = new Method_id_495(); int[] array = null; var action = () => sut.SectionSortedDescending(array, 0, 1); var exception = Assert.Throws<System.NullReferenceException>(action); Assert.NotNull(exception); }

    }
}
