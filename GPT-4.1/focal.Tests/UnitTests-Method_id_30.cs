using Xunit;

namespace focal.Tests
{
    public class Method_id_30Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRunAppSortsAndPrintsNamesInOrder() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_30.runApp(); Console.SetOut(originalOut); var output = stringWriter.ToString().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries); var expected = new[] { "Advaith", "Chandni", "Faisal", "Guru", "Kamleshwar", "Karuna", "Mark", "Nazia", "Sangeeta", "Tania" }; Assert.Equal(expected, output); }

    }
}
