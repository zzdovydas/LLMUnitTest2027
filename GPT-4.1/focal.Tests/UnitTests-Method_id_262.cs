using Xunit;

namespace focal.Tests
{
    public class Method_id_262Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void AssertValuesNotNull_NullOne_ThrowsArgumentNullException() { string one = null; string two = "value"; Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(one, two)); }
[Fact] public void AssertValuesNotNull_NullTwo_ThrowsArgumentNullException() { string one = "value"; string two = null; Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(one, two)); }
[Fact] public void AssertValuesNotNull_BothNonNull_DoesNotThrow() { string one = "value1"; string two = "value2"; Method_id_262.AssertValuesNotNull(one, two); }

    }
}
