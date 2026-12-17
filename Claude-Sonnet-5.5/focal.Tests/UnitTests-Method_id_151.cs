using Xunit;

namespace focal.Tests
{
    public class Method_id_151Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMultipleChoiceCanCancelTrueWithOptionsThrowsWithoutConsole() { Assert.ThrowsAny<Exception>(() => Method_id_151.MultipleChoice(true, "A", "B", "C")); }
[Fact] public void TestMultipleChoiceCanCancelFalseWithOptionsThrowsWithoutConsole() { Assert.ThrowsAny<Exception>(() => Method_id_151.MultipleChoice(false, "A", "B", "C", "D")); }
[Fact] public void TestMultipleChoiceNoOptionsThrowsWithoutConsole() { Assert.ThrowsAny<Exception>(() => Method_id_151.MultipleChoice(true)); }
[Fact] public void TestMultipleChoiceManyOptionsThrowsWithoutConsole() { Assert.ThrowsAny<Exception>(() => Method_id_151.MultipleChoice(false, "A", "B", "C", "D", "E", "F", "G")); }
[Fact] public void TestMultipleChoiceSingleOptionThrowsWithoutConsole() { Assert.ThrowsAny<Exception>(() => Method_id_151.MultipleChoice(true, "Only")); }

    }
}
