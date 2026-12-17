using Xunit;

namespace focal.Tests
{
    public class Method_id_466Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { var result = Method_id_466.Find(new int[0], 42); Assert.Equal(-1, result); }
[Fact] public void TestTargetAtFirstIndexReturnsZero() { var result = Method_id_466.Find(new[] { 5, 10, 15 }, 5); Assert.Equal(0, result); }
[Fact] public void TestTargetAtMiddleIndexReturnsCorrectIndex() { var result = Method_id_466.Find(new[] { 5, 10, 15 }, 10); Assert.Equal(1, result); }
[Fact] public void TestTargetAtLastIndexReturnsCorrectIndex() { var result = Method_id_466.Find(new[] { 5, 10, 15 }, 15); Assert.Equal(2, result); }
[Fact] public void TestTargetNotFoundReturnsMinusOne() { var result = Method_id_466.Find(new[] { 5, 10, 15 }, 20); Assert.Equal(-1, result); }
[Fact] public void TestDuplicateTargetReturnsFirstIndex() { var result = Method_id_466.Find(new[] { 7, 3, 7, 9 }, 7); Assert.Equal(0, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_466.Find(null, 1)); }

    }
}
