using Xunit;

namespace focal.Tests
{
    public class Method_id_255Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReadFileLineByLineSkipsCommentLinesAndReturnsCorrectLines() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllLines(tempFile, new string[] { "# Comment", "Data1", "", "# Another comment", "Data2" }); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Equal(new[] { "Data1", "Data2" }, result); } finally { System.IO.File.Delete(tempFile); } }
[Fact] public void TestReadFileLineByLineWithOnlyCommentLinesReturnsEmptyArray() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllLines(tempFile, new string[] { "# Comment1", "# Comment2" }); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Empty(result); } finally { System.IO.File.Delete(tempFile); } }
[Fact] public void TestReadFileLineByLineWithEmptyFileReturnsEmptyArray() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllText(tempFile, string.Empty); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Empty(result); } finally { System.IO.File.Delete(tempFile); } }
[Fact] public void TestReadFileLineByLineHandlesLinesWithLeadingHashButNoCharacters() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllLines(tempFile, new string[] { "#", "Data1" }); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Equal(new[] { "Data1" }, result); } finally { System.IO.File.Delete(tempFile); } }
[Fact] public void TestReadFileLineByLineHandlesLinesWithoutHash() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllLines(tempFile, new string[] { "Data1", "Data2" }); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Equal(new[] { "Data1", "Data2" }, result); } finally { System.IO.File.Delete(tempFile); } }
[Fact] public void TestReadFileLineByLineThrowsIfFileDoesNotExist() { var nonExistentPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString() + ".txt"); Assert.Throws<System.IO.FileNotFoundException>(() => Method_id_255.ReadFileLineByLine(nonExistentPath)); }

    }
}
