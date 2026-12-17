using Xunit;

namespace focal.Tests
{
    public class Method_id_151Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void MultipleChoiceWithValidOptionsThrowsException()
{
    Assert.ThrowsAny<Exception>(() => Method_id_151.MultipleChoice(false, "Option1", "Option2", "Option3"));
}
[Fact]
public void MultipleChoiceWithEmptyOptionsThrowsException()
{
    Assert.ThrowsAny<Exception>(() => Method_id_151.MultipleChoice(true));
}
[Fact]
public void MultipleChoiceWithNullOptionsThrowsException()
{
    Assert.ThrowsAny<Exception>(() => Method_id_151.MultipleChoice(true, null));
}

    }
}
