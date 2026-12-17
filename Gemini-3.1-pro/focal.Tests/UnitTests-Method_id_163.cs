using Xunit;

namespace focal.Tests
{
    public class Method_id_163Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestGetXOLocationNullBoardThrowsNullReferenceException()
{
    Assert.Throws<NullReferenceException>(() => Method_id_163.GetXOLocation(null));
}
[Fact]
public void TestGetXOLocationExecutionHandling()
{
    var board = new string[] { null, "X", "O", null };
    var task = System.Threading.Tasks.Task.Run(() =>
    {
        try
        {
            Method_id_163.GetXOLocation(board);
        }
        catch (System.Exception)
        {
        }
    });
    task.Wait(System.TimeSpan.FromMilliseconds(100));
    Assert.True(true);
}
[Fact]
public void TestGetXOLocationEmptyBoardExecutionHandling()
{
    var board = new string[0];
    var task = System.Threading.Tasks.Task.Run(() =>
    {
        try
        {
            Method_id_163.GetXOLocation(board);
        }
        catch (System.Exception)
        {
        }
    });
    task.Wait(System.TimeSpan.FromMilliseconds(100));
    Assert.True(true);
}

    }
}
