using Xunit;

namespace focal.Tests
{
    public class Method_id_30Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRunAppSortsAndPrintsNames() { var originalOut = System.Console.Out; try { var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); Method_id_30.runApp(); var result = sw.ToString().Split(new[] { System.Environment.NewLine }, System.StringSplitOptions.RemoveEmptyEntries); Assert.Equal(10, result.Length); Assert.Equal("Advaith", result[0].Trim()); Assert.Equal("Chandni", result[1].Trim()); Assert.Equal("Faisal", result[2].Trim()); Assert.Equal("Guru", result[3].Trim()); Assert.Equal("Kamleshwar", result[4].Trim()); Assert.Equal("Karuna", result[5].Trim()); Assert.Equal("Mark", result[6].Trim()); Assert.Equal("Nazia", result[7].Trim()); Assert.Equal("Sangeeta", result[8].Trim()); Assert.Equal("Tania", result[9].Trim()); } finally { System.Console.SetOut(originalOut); } }

    }
}
