using Xunit;

namespace focal.Tests
{
    public class Method_id_464Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_464.Shuffle(null)); }
[Fact] void TestEmptyArrayRemainsUnchanged() { var array = Array.Empty<int>(); var original = (int[])array.Clone(); Method_id_464.Shuffle(array); Assert.Equal(original, array); }
[Fact] void TestSingleElementArrayRemainsUnchanged() { var array = new[] { 42 }; var original = (int[])array.Clone(); Method_id_464.Shuffle(array); Assert.Equal(original, array); }
[Fact] void TestTwoElementArraySwapsElements() { var array = new[] { 1, 2 }; Method_id_464.Shuffle(array); Assert.Equal(new[] { 2, 1 }, array); }
[Fact] void TestMultipleElementArrayPreservesLengthAndValues() { var array = new[] { 1, 2, 3, 4, 5, 6 }; var expectedValues = array.OrderBy(value => value).ToArray(); Method_id_464.Shuffle(array); Assert.Equal(expectedValues, array.OrderBy(value => value)); Assert.Equal(expectedValues.Length, array.Length); }

    }
}
