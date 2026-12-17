using Xunit;

namespace focal.Tests
{
    public class Method_id_27Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidIntegersUntilInvalidInput() { var originalInput = Console.In; try { Console.SetIn(new System.IO.StringReader("1\n-2\n0\nstop\n")); var method = typeof(Method_id_27).GetMethod("GetInputArray", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(null, null); Assert.Equal(new[] { 1, -2, 0 }, result); } finally { Console.SetIn(originalInput); } }
[Fact] public void TestInvalidInputImmediatelyReturnsEmptyArray() { var originalInput = Console.In; try { Console.SetIn(new System.IO.StringReader("notanumber\n")); var method = typeof(Method_id_27).GetMethod("GetInputArray", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(null, null); Assert.Empty(result); } finally { Console.SetIn(originalInput); } }
[Fact] public void TestIntegerBoundaryValuesAreAccepted() { var originalInput = Console.In; try { Console.SetIn(new System.IO.StringReader("-2147483648\n2147483647\nend\n")); var method = typeof(Method_id_27).GetMethod("GetInputArray", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(null, null); Assert.Equal(new[] { int.MinValue, int.MaxValue }, result); } finally { Console.SetIn(originalInput); } }

    }
}
