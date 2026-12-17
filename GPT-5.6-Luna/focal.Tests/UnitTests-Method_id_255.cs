using Xunit;

namespace focal.Tests
{
    public class Method_id_255Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestReadFileLineByLineReturnsNonCommentLines()
{
    var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N") + ".txt");
    var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
        System.IO.File.WriteAllText(path, "#ignored\nfirst\n##alsoIgnored\nsecond\n");
        var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var result = (string[])method!.Invoke(null, new object[] { path });
        Xunit.Assert.Equal(new[] { "first", "second" }, result);
        Xunit.Assert.Equal("en-US", System.Globalization.CultureInfo.CurrentCulture.Name);
    }
    finally
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
        System.Globalization.CultureInfo.CurrentCulture = originalCulture;
    }
}
[Fact]
void TestReadFileLineByLineReturnsEmptyArrayForEmptyFile()
{
    var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N") + ".txt");
    var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
        System.IO.File.WriteAllText(path, string.Empty);
        var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var result = (string[])method!.Invoke(null, new object[] { path });
        Xunit.Assert.Empty(result);
    }
    finally
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
        System.Globalization.CultureInfo.CurrentCulture = originalCulture;
    }
}
[Fact]
void TestReadFileLineByLineIgnoresAllCommentLines()
{
    var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N") + ".txt");
    var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
        System.IO.File.WriteAllText(path, "#first\n#second\n#\n");
        var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var result = (string[])method!.Invoke(null, new object[] { path });
        Xunit.Assert.Empty(result);
    }
    finally
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
        System.Globalization.CultureInfo.CurrentCulture = originalCulture;
    }
}
[Fact]
void TestReadFileLineByLinePreservesLinesWhoseFirstCharacterIsNotHash()
{
    var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N") + ".txt");
    var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
        System.IO.File.WriteAllText(path, "  leading spaces\nvalue#suffix\n#ignored\n");
        var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var result = (string[])method!.Invoke(null, new object[] { path });
        Xunit.Assert.Equal(new[] { "  leading spaces", "value#suffix" }, result);
    }
    finally
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
        System.Globalization.CultureInfo.CurrentCulture = originalCulture;
    }
}
[Fact]
void TestReadFileLineByLineThrowsForBlankLine()
{
    var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N") + ".txt");
    var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
        System.IO.File.WriteAllText(path, "\n");
        var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var exception = Xunit.Assert.Throws<System.Reflection.TargetInvocationException>(() => method!.Invoke(null, new object[] { path }));
        Xunit.Assert.IsType<System.IndexOutOfRangeException>(exception.InnerException);
    }
    finally
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
        System.Globalization.CultureInfo.CurrentCulture = originalCulture;
    }
}
[Fact]
void TestReadFileLineByLineThrowsForMissingFile()
{
    var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N") + ".txt");
    var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
        var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var exception = Xunit.Assert.Throws<System.Reflection.TargetInvocationException>(() => method!.Invoke(null, new object[] { path }));
        Xunit.Assert.IsType<System.IO.FileNotFoundException>(exception.InnerException);
    }
    finally
    {
        System.Globalization.CultureInfo.CurrentCulture = originalCulture;
    }
}
[Fact]
void TestReadFileLineByLineThrowsForNullPath()
{
    var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
        var method = typeof(Method_id_255).GetMethod("ReadFileLineByLine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var exception = Xunit.Assert.Throws<System.Reflection.TargetInvocationException>(() => method!.Invoke(null, new object[] { null! }));
        Xunit.Assert.IsType<System.ArgumentNullException>(exception.InnerException);
    }
    finally
    {
        System.Globalization.CultureInfo.CurrentCulture = originalCulture;
    }
}

    }
}
