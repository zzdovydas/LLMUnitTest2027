using Xunit;

namespace focal.Tests
{
    public class Method_id_262Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void AssertValuesNotNullWithValidStringsDoesNotThrow() { string one = "test1"; string two = "test2"; var exception = Record.Exception(() => Method_id_262.AssertValuesNotNull(one, two)); Assert.Null(exception); }
[Fact] public void AssertValuesNotNullWithFirstNullThrowsArgumentNullException() { string one = null; string two = "test2"; var exception = Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(one, two)); Assert.Equal("one", exception.ParamName); }
[Fact] public void AssertValuesNotNullWithSecondNullThrowsArgumentNullException() { string one = "test1"; string two = null; var exception = Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(one, two)); Assert.Equal("two", exception.ParamName); }

    }
}
