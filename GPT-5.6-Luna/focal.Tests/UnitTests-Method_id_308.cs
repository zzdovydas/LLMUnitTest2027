using Xunit;

namespace focal.Tests
{
    public class Method_id_308Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayReturnsSameArray() { var sut = new Method_id_308(); var input = new int[0]; var result = sut.Sort(input); Assert.Same(input, result); Assert.Empty(result); }
[Fact] void TestSingleElementRemainsUnchanged() { var sut = new Method_id_308(); var input = new[] { 42 }; var result = sut.Sort(input); Assert.Same(input, result); Assert.Equal(new[] { 42 }, result); }
[Fact] void TestAlreadySortedArrayRemainsSorted() { var sut = new Method_id_308(); var input = new[] { -5, 0, 3, 9, 12 }; var result = sut.Sort(input); Assert.Same(input, result); Assert.Equal(new[] { -5, 0, 3, 9, 12 }, result); }
[Fact] void TestReverseSortedArrayIsSorted() { var sut = new Method_id_308(); var input = new[] { 5, 4, 3, 2, 1 }; var result = sut.Sort(input); Assert.Same(input, result); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result); }
[Fact] void TestMixedValuesAndDuplicatesAreSorted() { var sut = new Method_id_308(); var input = new[] { 3, -1, 3, 2, -1, 0 }; var result = sut.Sort(input); Assert.Same(input, result); Assert.Equal(new[] { -1, -1, 0, 2, 3, 3 }, result); }
[Fact] void TestNullInputThrowsNullReferenceException() { var sut = new Method_id_308(); Assert.Throws<NullReferenceException>(() => sut.Sort(null)); }

    }
}
