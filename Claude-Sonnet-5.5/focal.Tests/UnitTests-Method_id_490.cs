using Xunit;

namespace focal.Tests
{
    public class Method_id_490Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, "1")] [InlineData(1, "1")] [InlineData(5, "120")] [InlineData(10, "3628800")] [InlineData(20, "2432902008176640000")] [InlineData(25, "15511210043330985984000000")] [InlineData(30, "265252859812191058636308480000000")] [InlineData(-3, "1")] public void TestBusinessLogicPrintsFactorial(int n, string expected) { var instance = new Method_id_490(); var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { try { instance.BusinessLogic(n); } catch (InvalidOperationException) { } } finally { Console.SetOut(originalOut); } Assert.Equal(expected, writer.ToString().Trim()); }
[Fact] public void TestBusinessLogicDoesNotThrowUnexpectedExceptionForPositiveInput() { var instance = new Method_id_490(); var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); Exception caught = null; try { instance.BusinessLogic(3); } catch (Exception ex) { caught = ex; } finally { Console.SetOut(originalOut); } Assert.True(caught == null || caught is InvalidOperationException); Assert.Equal("6", writer.ToString().Trim()); }

    }
}
