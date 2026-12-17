using Xunit;

namespace focal.Tests
{
    public class Method_id_491Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestInvertedRangeReturnsDefaultType() { var sut = new Method_id_491(); var widths = new int[0]; var result = sut.TypeOfVehicle(1, 0, widths); Assert.Equal(3, result); }
[Fact] void TestWidthsAtLeastDefaultKeepDefaultType() { var sut = new Method_id_491(); var widths = new[] { 3, 4, 5, 6 }; var result = sut.TypeOfVehicle(0, 3, widths); Assert.Equal(3, result); }
[Fact] void TestNarrowestWidthDeterminesVehicleType() { var sut = new Method_id_491(); var widths = new[] { 5, 2, 4, 1 }; var result = sut.TypeOfVehicle(0, 3, widths); Assert.Equal(1, result); }
[Fact] void TestOnlyEntryToExitRangeIsConsidered() { var sut = new Method_id_491(); var widths = new[] { 0, 5, 1, 7, 0 }; var result = sut.TypeOfVehicle(1, 3, widths); Assert.Equal(1, result); }
[Fact] void TestSingleNegativeWidthIsReturned() { var sut = new Method_id_491(); var widths = new[] { -2 }; var result = sut.TypeOfVehicle(0, 0, widths); Assert.Equal(-2, result); }

    }
}
