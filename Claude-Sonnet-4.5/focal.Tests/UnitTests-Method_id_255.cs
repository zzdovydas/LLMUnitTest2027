using Xunit;

namespace focal.Tests
{
    public class Method_id_255Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidFileWithNoCommentsReturnsAllLines() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllText(tempFile, "line1\nline2\nline3\n"); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Equal(2, result.Length); Assert.Equal("line1", result[0]); Assert.Equal("line2", result[1]); } finally { if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile); } }
[Fact] public void TestFileWithCommentLinesSkipsComments() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllText(tempFile, "#comment1\nline1\n#comment2\nline2\n"); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Equal(2, result.Length); Assert.Equal("line1", result[0]); Assert.Equal("line2", result[1]); } finally { if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile); } }
[Fact] public void TestFileWithOnlyCommentsReturnsEmptyArray() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllText(tempFile, "#comment1\n#comment2\n"); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Empty(result); } finally { if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile); } }
[Fact] public void TestFileWithEmptyLinesSkipsEmptyLines() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllText(tempFile, "line1\n\nline2\n"); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Equal(2, result.Length); Assert.Equal("line1", result[0]); Assert.Equal("line2", result[1]); } finally { if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile); } }
[Fact] public void TestFileWithMixedContentReturnsOnlyNonCommentNonEmptyLines() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllText(tempFile, "line1\n\n#comment\nline2\nline3\n"); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Equal(3, result.Length); Assert.Equal("line1", result[0]); Assert.Equal("line2", result[1]); Assert.Equal("line3", result[2]); } finally { if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile); } }
[Fact] public void TestSingleLineFileReturnsArrayWithOneLine() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllText(tempFile, "line1\n"); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Single(result); Assert.Equal("line1", result[0]); } finally { if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile); } }
[Fact] public void TestEmptyFileReturnsEmptyArray() { var tempFile = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllText(tempFile, string.Empty); var result = Method_id_255.ReadFileLineByLine(tempFile); Assert.Empty(result); } finally { if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile); } }

    }
}
