using Elin_AutoExplore;
using Xunit;

public class IgnoreNamesTests
{
    [Theory]
    [InlineData("moss grass", "mossgrass")]
    [InlineData("  Moss grass ", "Mossgrass")]
    [InlineData("a vine", "vine")]
    [InlineData("A copper ore", "copperore")]
    [InlineData("an ore", "ore")]
    [InlineData("the thing", "thing")]
    [InlineData("ancient book", "ancientbook")]
    [InlineData("a", "a")]
    [InlineData("soil block covered with vines  (soil)", "soilblockcoveredwithvines(soil)")]
    public void Key_DropsLeadingArticleAndWhitespace(string input, string expected)
        => Assert.Equal(expected, IgnoreNames.Key(input));

    [Fact]
    public void Parse_MatchesRegardlessOfCaseAndSpacing()
    {
        var names = IgnoreNames.Parse(",wreck, moss grass,,a vine,soil block(soil)");
        Assert.Equal(4, names.Count);
        Assert.True(names.ContainsKey(IgnoreNames.Key("Moss Grass")));
        Assert.True(names.ContainsKey(IgnoreNames.Key("mossgrass")));
        Assert.True(names.ContainsKey(IgnoreNames.Key("VINE")));
        Assert.True(names.ContainsKey(IgnoreNames.Key("soil block (soil)")));
        Assert.Equal("a vine", names[IgnoreNames.Key("vine")]);
    }
}
