using Xunit;

namespace focal.Tests
{
    public class Method_id_27Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetInputArrayWithValidIntegersAndStringQuit() { var input = "1\n2\n3\nquit\n"; using (var stringReader = new System.IO.StringReader(input)) using (var stringWriter = new System.IO.StringWriter()) { System.Console.SetIn(stringReader); System.Console.SetOut(stringWriter); var method = typeof(Method_id_27).GetMethod("GetInputArray", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(null, null); Assert.Equal(new int[] { 1, 2, 3 }, result); } }
[Fact] public void TestGetInputArrayImmediateQuit() { var input = "quit\n"; using (var stringReader = new System.IO.StringReader(input)) using (var stringWriter = new System.IO.StringWriter()) { System.Console.SetIn(stringReader); System.Console.SetOut(stringWriter); var method = typeof(Method_id_27).GetMethod("GetInputArray", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(null, null); Assert.Empty(result); } }
[Fact] public void TestGetInputArrayEofQuit() { var input = "42\n-5"; using (var stringReader = new System.IO.StringReader(input)) using (var stringWriter = new System.IO.StringWriter()) { System.Console.SetIn(stringReader); System.Console.SetOut(stringWriter); var method = typeof(Method_id_27).GetMethod("GetInputArray", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(null, null); Assert.Equal(new int[] { 42, -5 }, result); } }

    }
}
