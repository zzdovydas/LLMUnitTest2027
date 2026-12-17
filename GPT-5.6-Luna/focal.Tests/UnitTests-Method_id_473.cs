using Xunit;

namespace focal.Tests
{
    public class Method_id_473Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestArrayWithNonzeroElementReturnsTrue() { var method = new Method_id_473(); var array = new[] { 0, 7, 0 }; var result = method.ContainsALadders(array); Assert.True(result); }
[Fact] void TestArrayWithOnlyZerosReturnsFalse() { var method = new Method_id_473(); var array = new[] { 0, 0, 0 }; var result = method.ContainsALadders(array); Assert.False(result); }
[Fact] void TestEmptyArrayReturnsFalse() { var method = new Method_id_473(); var array = Array.Empty<int>(); var result = method.ContainsALadders(array); Assert.False(result); }
[Fact] void TestNullArrayThrowsNullReferenceException() { var method = new Method_id_473(); Assert.Throws<NullReferenceException>(() => method.ContainsALadders(null)); }

    }
}
