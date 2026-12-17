using Xunit;

namespace focal.Tests
{
    public class Method_id_407Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { string s = ""; int result = Method_id_407.CountGaps(s); Assert.Equal(0, result); }
[Fact] public void TestNoGapsReturnsZero() { string s = "ACGT"; int result = Method_id_407.CountGaps(s); Assert.Equal(0, result); }
[Fact] public void TestSingleGapReturnsOne() { string s = "-"; int result = Method_id_407.CountGaps(s); Assert.Equal(1, result); }
[Fact] public void TestConsecutiveGapsCountAsOne() { string s = "A---C"; int result = Method_id_407.CountGaps(s); Assert.Equal(1, result); }
[Fact] public void TestSeparatedGapsCountedSeparately() { string s = "-A--C-"; int result = Method_id_407.CountGaps(s); Assert.Equal(3, result); }
[Fact] public void TestAllGapsReturnsOne() { string s = "-----"; int result = Method_id_407.CountGaps(s); Assert.Equal(1, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string s = null; Assert.Throws<NullReferenceException>(() => Method_id_407.CountGaps(s)); }

    }
}
