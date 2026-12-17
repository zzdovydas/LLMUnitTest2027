using Xunit;

namespace focal.Tests
{
    public class Method_id_37Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void Main_WhenCalled_OutputsSortedArray() { 
    var stringWriter = new System.IO.StringWriter();
    System.Console.SetOut(stringWriter);
    Method_id_37.Main(new string[0]);
    string output = stringWriter.ToString();
    var expected = string.Join(" ", new[] {2,2,4,4,5,8,9,15,16,20,23}) + " "+System.Environment.NewLine;
    expected = string.Join(" ", expected.Trim().Split(' ').Where(x => x != string.Empty)) + " ";
    string actual = string.Join(" ", output.Trim().Split(' ').Where(x => x != string.Empty)) + " ";
    Assert.Equal(expected, actual);
}

    }
}
