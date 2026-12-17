using Xunit;

namespace focal.Tests
{
    public class Method_id_30Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void RunAppSortsAndPrintsStudentsCorrectly() { var stringWriter = new System.IO.StringWriter(); System.Console.SetOut(stringWriter); string expectedOutput = "Advaith" + System.Environment.NewLine + "Chandni" + System.Environment.NewLine + "Faisal" + System.Environment.NewLine + "Guru" + System.Environment.NewLine + "Kamleshwar" + System.Environment.NewLine + "Karuna" + System.Environment.NewLine + "Mark" + System.Environment.NewLine + "Nazia" + System.Environment.NewLine + "Sangeeta" + System.Environment.NewLine + "Tania" + System.Environment.NewLine; Method_id_30.runApp(); string actualOutput = stringWriter.ToString(); Xunit.Assert.Equal(expectedOutput, actualOutput); var standardOutput = new System.IO.StreamWriter(System.Console.OpenStandardOutput()); standardOutput.AutoFlush = true; System.Console.SetOut(standardOutput); }

    }
}
