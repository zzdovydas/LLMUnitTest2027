using Xunit;

namespace focal.Tests
{
    public class Method_id_504Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetLevenstineDistance_NullLeftInput_ReturnsDefault() { var method = new Method_id_504(); var result = method.GetLevenstineDistance(null, "abc"); Assert.Equal(0, result); }
[Fact] public void GetLevenstineDistance_NullRightInput_ReturnsDefault() { var method = new Method_id_504(); var result = method.GetLevenstineDistance("abc", null); Assert.Equal(0, result); }
[Fact] public void GetLevenstineDistance_EmptyLeftInput_ReturnsDefault() { var method = new Method_id_504(); var result = method.GetLevenstineDistance("", "abc"); Assert.Equal(0, result); }
[Fact] public void GetLevenstineDistance_EmptyRightInput_ReturnsDefault() { var method = new Method_id_504(); var result = method.GetLevenstineDistance("abc", ""); Assert.Equal(0, result); }
[Fact] public void GetLevenstineDistance_SameStrings_ReturnsZero() { var method = new Method_id_504(); var result = method.GetLevenstineDistance("kitten", "kitten"); Assert.Equal(0, result); }
[Fact] public void GetLevenstineDistance_DifferentStrings_ReturnsDistance() { var method = new Method_id_504(); var result = method.GetLevenstineDistance("kitten", "sitting"); Assert.Equal(3, result); }
[Fact] public void GetLevenstineDistance_LeftShorterThanRight_ReturnsDistance() { var method = new Method_id_504(); var result = method.GetLevenstineDistance("abc", "abcdef"); Assert.Equal(3, result); }
[Fact] public void GetLevenstineDistance_RightShorterThanLeft_ReturnsDistance() { var method = new Method_id_504(); var result = method.GetLevenstineDistance("abcdef", "abc"); Assert.Equal(3, result); }
[Fact] public void GetLevenstineDistance_StringsWithNoCommonCharacters_ReturnsMaxLength() { var method = new Method_id_504(); var result = method.GetLevenstineDistance("abc", "xyz"); Assert.Equal(3, result); }

    }
}
