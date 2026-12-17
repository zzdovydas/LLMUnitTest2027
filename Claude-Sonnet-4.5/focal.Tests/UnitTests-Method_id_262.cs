using Xunit;

namespace focal.Tests
{
    public class Method_id_262Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothParametersNullThrowsArgumentNullException() { string one = null; string two = null; Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(one, two)); }
[Fact] internal void TestFirstParameterNullThrowsArgumentNullException() { string one = null; string two = "valid"; Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(one, two)); }
[Fact] internal void TestSecondParameterNullThrowsArgumentNullException() { string one = "valid"; string two = null; Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(one, two)); }
[Fact] internal void TestBothParametersValidDoesNotThrow() { string one = "valid"; string two = "valid"; Method_id_262.AssertValuesNotNull(one, two); }
[Fact] internal void TestBothParametersEmptyStringsDoesNotThrow() { string one = ""; string two = ""; Method_id_262.AssertValuesNotNull(one, two); }
[Fact] internal void TestFirstParameterEmptySecondValidDoesNotThrow() { string one = ""; string two = "valid"; Method_id_262.AssertValuesNotNull(one, two); }
[Fact] internal void TestFirstParameterValidSecondEmptyDoesNotThrow() { string one = "valid"; string two = ""; Method_id_262.AssertValuesNotNull(one, two); }

    }
}
