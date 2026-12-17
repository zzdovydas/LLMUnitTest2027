using Xunit;

namespace focal.Tests
{
    public class Method_id_255Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidFileReadsLinesCorrectly() { var path = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllLines(path, new string[] { "valid", "#comment", "valid2" }); var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (string[])method.Invoke(null, new object[] { path }); Assert.Equal(2, result.Length); Assert.Equal("valid", result[0]); Assert.Equal("valid2", result[1]); } finally { System.IO.File.Delete(path); } }
[Fact] public void TestEmptyFileReturnsEmptyArray() { var path = System.IO.Path.GetTempFileName(); try { var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (string[])method.Invoke(null, new object[] { path }); Assert.Empty(result); } finally { System.IO.File.Delete(path); } }
[Fact] public void TestEmptyLineThrowsTargetInvocationException() { var path = System.IO.Path.GetTempFileName(); try { System.IO.File.WriteAllLines(path, new string[] { "" }); var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { path })); Assert.IsType<System.IndexOutOfRangeException>(ex.InnerException); } finally { System.IO.File.Delete(path); } }
[Fact] public void TestFileNotFoundThrowsTargetInvocationException() { var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { "some_random_non_existent_file.txt" })); Assert.IsType<System.IO.FileNotFoundException>(ex.InnerException); }

    }
}
