using Xunit;

namespace focal.Tests
{
    public class Method_id_477Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSubtractsNumberFromEveryPositiveElement() { var sut = new Method_id_477(); var array = new[] { 1, 5, 10 }; var number = 2; sut.SubtractElements(array, number); Assert.Equal(new[] { -1, 3, 8 }, array); }
[Fact] public void TestLeavesZeroAndNegativeElementsUnchanged() { var sut = new Method_id_477(); var array = new[] { -4, 0, -1 }; var number = 3; sut.SubtractElements(array, number); Assert.Equal(new[] { -4, 0, -1 }, array); }
[Fact] public void TestProcessesMixedPositiveAndNonPositiveElements() { var sut = new Method_id_477(); var array = new[] { 7, 0, -2, 3 }; var number = 5; sut.SubtractElements(array, number); Assert.Equal(new[] { 2, 0, -2, -2 }, array); }
[Fact] public void TestLeavesEmptyArrayUnchanged() { var sut = new Method_id_477(); var array = Array.Empty<int>(); sut.SubtractElements(array, 10); Assert.Empty(array); }
[Fact] public void TestAddsWhenSubtractingNegativeNumberFromPositiveElement() { var sut = new Method_id_477(); var array = new[] { 2, 0, -3 }; sut.SubtractElements(array, -4); Assert.Equal(new[] { 6, 0, -3 }, array); }
[Fact] public void TestLeavesArrayUnchangedWhenNumberIsZero() { var sut = new Method_id_477(); var array = new[] { 5, 0, -1 }; sut.SubtractElements(array, 0); Assert.Equal(new[] { 5, 0, -1 }, array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var sut = new Method_id_477(); Assert.Throws<NullReferenceException>(() => sut.SubtractElements(null, 1)); }

    }
}
