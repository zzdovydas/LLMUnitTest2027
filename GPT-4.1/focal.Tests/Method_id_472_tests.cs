using Xunit;

namespace focal.Tests
{
    public class Method_id_472Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GenerateCoordinatesReadsCoordinatesCorrectly() {
    var instance = new Method_id_472();
    int row = 2;
    var input = new Queue<string>(new[] { "1 2", "3 4" });
    var originalIn = Console.In;
    Console.SetIn(new System.IO.StringReader(string.Join("\n", input)));
    try {
        var result = instance.GenerateCoordinates(row);
        Assert.Equal(1, result[0,0]);
        Assert.Equal(2, result[0,1]);
        Assert.Equal(3, result[1,0]);
        Assert.Equal(4, result[1,1]);
    } finally {
        Console.SetIn(originalIn);
    }
}
[Fact] public void GenerateCoordinatesReturnsEmptyArrayWhenZeroRow() {
    var instance = new Method_id_472();
    int row = 0;
    var originalIn = Console.In;
    Console.SetIn(new System.IO.StringReader(""));
    try {
        var result = instance.GenerateCoordinates(row);
        Assert.Equal(0, result.GetLength(0));
        Assert.Equal(2, result.GetLength(1));
    } finally {
        Console.SetIn(originalIn);
    }
}
[Fact] public void GenerateCoordinatesThrowsWhenInputFormatIsInvalid() {
    var instance = new Method_id_472();
    int row = 1;
    var originalIn = Console.In;
    Console.SetIn(new System.IO.StringReader("invalid"));
    try {
        Assert.Throws<IndexOutOfRangeException>(() => instance.GenerateCoordinates(row));
    } finally {
        Console.SetIn(originalIn);
    }
}
[Fact] public void GenerateCoordinatesThrowsWhenInputIsNotInteger() {
    var instance = new Method_id_472();
    int row = 1;
    var originalIn = Console.In;
    Console.SetIn(new System.IO.StringReader("a b"));
    try {
        Assert.Throws<FormatException>(() => instance.GenerateCoordinates(row));
    } finally {
        Console.SetIn(originalIn);
    }
}

    }
}
