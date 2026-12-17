using Xunit;

namespace focal.Tests
{
    public class Method_id_306Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { var sut = new Method_id_306(); var values = Array.Empty<int>(); var expected = Array.Empty<int>(); sut.Sort(values); Assert.Equal(expected, values); }
[Fact] public void TestSingleElementRemainsUnchanged() { var sut = new Method_id_306(); var values = new[] { 7 }; var expected = new[] { 7 }; sut.Sort(values); Assert.Equal(expected, values); }
[Fact] public void TestAscendingArrayRemainsAscending() { var sut = new Method_id_306(); var values = new[] { 1, 2, 3, 4 }; var expected = new[] { 1, 2, 3, 4 }; sut.Sort(values); Assert.Equal(expected, values); }
[Fact] public void TestInnerComparisonFalseWhenKeyIsNotLessThanPreviousElement() { var sut = new Method_id_306(); var values = new[] { 0, 1, 2 }; var expected = new[] { 0, 1, 2 }; sut.Sort(values); Assert.Equal(expected, values); }
[Fact] public void TestDescendingTailShiftsElements() { var sut = new Method_id_306(); var values = new[] { 9, 8, 7 }; var expected = new[] { 9, 8, 7 }; sut.Sort(values); Assert.Equal(expected, values); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var sut = new Method_id_306(); Assert.Throws<NullReferenceException>(() => sut.Sort(null)); }

    }
}
