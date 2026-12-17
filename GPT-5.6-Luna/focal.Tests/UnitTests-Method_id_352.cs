using Xunit;

namespace focal.Tests
{
    public class Method_id_352Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyArrayRemainsEmpty()
{
    var sorter = new Method_id_352();
    var array = new int[0];

    sorter.Sort(array);

    Assert.Empty(array);
}
[Fact]
void TestSingleElementArrayRemainsUnchanged()
{
    var sorter = new Method_id_352();
    var array = new[] { 7 };

    sorter.Sort(array);

    Assert.Equal(new[] { 7 }, array);
}
[Fact]
void TestSortsMixedNegativePositiveAndDuplicateValues()
{
    var sorter = new Method_id_352();
    var array = new[] { 3, -1, 2, -1, 0, 3 };

    sorter.Sort(array);

    Assert.Equal(new[] { -1, -1, 0, 2, 3, 3 }, array);
}
[Fact]
void TestSortsReverseOrderedValues()
{
    var sorter = new Method_id_352();
    var array = new[] { 5, 4, 3, 2, 1, 0 };

    sorter.Sort(array);

    Assert.Equal(new[] { 0, 1, 2, 3, 4, 5 }, array);
}
[Fact]
void TestSortsArrayContainingOnlyDuplicateValues()
{
    var sorter = new Method_id_352();
    var array = new[] { -4, -4, -4, -4 };

    sorter.Sort(array);

    Assert.Equal(new[] { -4, -4, -4, -4 }, array);
}
[Fact]
void TestNullArrayThrowsNullReferenceException()
{
    var sorter = new Method_id_352();

    Assert.Throws<NullReferenceException>(() => sorter.Sort(null));
}

    }
}
