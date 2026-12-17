using Xunit;

namespace focal.Tests
{
    public class Method_id_262Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFirstNullThrowsArgumentNullException() { var ex = Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(null, "b")); Assert.Equal("one", ex.ParamName); }
[Fact] public void TestSecondNullThrowsArgumentNullException() { var ex = Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull("a", null)); Assert.Equal("two", ex.ParamName); }
[Fact] public void TestBothNullThrowsArgumentNullExceptionForFirst() { var ex = Assert.Throws<ArgumentNullException>(() => Method_id_262.AssertValuesNotNull(null, null)); Assert.Equal("one", ex.ParamName); }
[Fact] public void TestBothNotNullDoesNotThrow() { var exception = Record.Exception(() => Method_id_262.AssertValuesNotNull("a", "b")); Assert.Null(exception); }
[Fact] public void TestEmptyStringsDoNotThrow() { var exception = Record.Exception(() => Method_id_262.AssertValuesNotNull(string.Empty, string.Empty)); Assert.Null(exception); }

    }
}
