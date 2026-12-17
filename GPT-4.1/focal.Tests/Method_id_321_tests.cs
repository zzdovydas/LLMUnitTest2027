using Xunit;

namespace focal.Tests
{
    public class Method_id_321Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ClassicRungeKuttaMethod_XStartGreaterThanOrEqualToXEnd_ThrowsArgumentOutOfRangeException() {
    double xStart = 2;
    double xEnd = 1;
    double stepSize = 0.1;
    double yStart = 0;
    Func<double, double, double> function = (x, y) => x + y;
    Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function));
}

[Fact] public void ClassicRungeKuttaMethod_XStartEqualToXEnd_ThrowsArgumentOutOfRangeException() {
    double xStart = 1;
    double xEnd = 1;
    double stepSize = 0.1;
    double yStart = 0;
    Func<double, double, double> function = (x, y) => x + y;
    Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function));
}

[Fact] public void ClassicRungeKuttaMethod_StepSizeZero_ThrowsArgumentOutOfRangeException() {
    double xStart = 0;
    double xEnd = 2;
    double stepSize = 0;
    double yStart = 1;
    Func<double, double, double> function = (x, y) => x + y;
    Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function));
}

[Fact] public void ClassicRungeKuttaMethod_StepSizeNegative_ThrowsArgumentOutOfRangeException() {
    double xStart = 0;
    double xEnd = 2;
    double stepSize = -1;
    double yStart = 1;
    Func<double, double, double> function = (x, y) => x + y;
    Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function));
}

[Fact] public void ClassicRungeKuttaMethod_ValidInput_ReturnsExpectedPointsCount() {
    double xStart = 0;
    double xEnd = 1;
    double stepSize = 0.2;
    double yStart = 1;
    Func<double, double, double> function = (x, y) => x + y;
    var result = Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function);
    double actualSteps = Math.Ceiling((xEnd - xStart) / stepSize);
    Assert.Equal((int)actualSteps + 1, result.Count);
    Assert.Equal(xStart, result[0][0]);
    Assert.Equal(yStart, result[0][1]);
}

[Fact] public void ClassicRungeKuttaMethod_ValidInput_ValuesIncreaseByStepSize() {
    double xStart = 0;
    double xEnd = 0.6;
    double stepSize = 0.2;
    double yStart = 1;
    Func<double, double, double> function = (x, y) => 1;
    var result = Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function);
    for (int i = 1; i < result.Count; i++) {
        double previousX = result[i-1][0];
        double currentX = result[i][0];
        Assert.Equal(stepSize, currentX - previousX, 10);
    }
}

[Fact] public void ClassicRungeKuttaMethod_ValidInput_YieldsCorrectFirstAndLastPoint() {
    double xStart = 0;
    double xEnd = 0.5;
    double stepSize = 0.5;
    double yStart = 1;
    Func<double, double, double> function = (x, y) => x;
    var result = Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function);
    Assert.Equal(new double[] { xStart, yStart }, result[0]);
    Assert.True(result[result.Count - 1][0] >= xEnd);
}


    }
}
