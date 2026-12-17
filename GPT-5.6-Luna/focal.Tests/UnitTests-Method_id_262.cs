using Xunit;

namespace focal.Tests
{
    public class Method_id_262Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void AssertValuesNotNullThrowsWhenOneIsNull()
{
    string one = null;
    string two = "value";
    Action act = () => Method_id_262.AssertValuesNotNull(one, two);

    ArgumentNullException exception = Assert.Throws<ArgumentNullException>(act);

    Assert.Equal("one", exception.ParamName);
}
[Fact]
void AssertValuesNotNullThrowsWhenTwoIsNull()
{
    string one = "value";
    string two = null;
    Action act = () => Method_id_262.AssertValuesNotNull(one, two);

    ArgumentNullException exception = Assert.Throws<ArgumentNullException>(act);

    Assert.Equal("two", exception.ParamName);
}
[Fact]
void AssertValuesNotNullChecksOneBeforeTwoWhenBothAreNull()
{
    string one = null;
    string two = null;
    Action act = () => Method_id_262.AssertValuesNotNull(one, two);

    ArgumentNullException exception = Assert.Throws<ArgumentNullException>(act);

    Assert.Equal("one", exception.ParamName);
}
[Fact]
void AssertValuesNotNullDoesNotThrowForEmptyStrings()
{
    string one = string.Empty;
    string two = string.Empty;

    Exception exception = Record.Exception(() => Method_id_262.AssertValuesNotNull(one, two));

    Assert.Null(exception);
}

    }
}
