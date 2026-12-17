using Xunit;

namespace focal.Tests
{
    public class Method_id_262Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void AssertValuesNotNullThrowsArgumentNullExceptionWhenOneIsNull() { string one = null; string two = "value"; var exception = Record.Exception(() => Method_id_262.AssertValuesNotNull(one, two)); Assert.IsType<ArgumentNullException>(exception); Assert.Contains("one", exception.Message); }
[Fact] public void AssertValuesNotNullThrowsArgumentNullExceptionWhenTwoIsNull() { string one = "value"; string two = null; var exception = Record.Exception(() => Method_id_262.AssertValuesNotNull(one, two)); Assert.IsType<ArgumentNullException>(exception); Assert.Contains("two", exception.Message); }
[Fact] public void AssertValuesNotNullDoesNotThrowExceptionWhenValuesAreNotNull() { string one = "value1"; string two = "value2"; var exception = Record.Exception(() => Method_id_262.AssertValuesNotNull(one, two)); Assert.Null(exception); }

    }
}
