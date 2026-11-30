using RepoLens.Application;

namespace RepoLens.Tests;

public class RepoRefParserTests
{
    [Theory]
    [InlineData("https://github.com/rockyet12/Burguer-GIU", "rockyet12", "Burguer-GIU")]
    [InlineData("http://github.com/rockyet12/Gunter-Bar", "rockyet12", "Gunter-Bar")]
    [InlineData("github.com/rockyet12/Gunter-Bar", "rockyet12", "Gunter-Bar")]
    [InlineData("https://github.com/rockyet12/Burguer-GIU.git", "rockyet12", "Burguer-GIU")]
    [InlineData("https://github.com/rockyet12/Burguer-GIU/tree/main/src", "rockyet12", "Burguer-GIU")]
    [InlineData("https://www.github.com/rockyet12/Burguer-GIU", "rockyet12", "Burguer-GIU")]
    [InlineData("git@github.com:rockyet12/Burguer-GIU.git", "rockyet12", "Burguer-GIU")]
    [InlineData("rockyet12/Burguer-GIU", "rockyet12", "Burguer-GIU")]
    [InlineData("  rockyet12/Burguer-GIU  ", "rockyet12", "Burguer-GIU")]
    public void Parses_supported_reference_shapes(string input, string owner, string name)
    {
        var ok = RepoRefParser.TryParse(input, out var reference);

        Assert.True(ok);
        Assert.Equal(owner, reference.Owner);
        Assert.Equal(name, reference.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("not a repo")]
    [InlineData("https://gitlab.com/user/repo")]
    [InlineData("rockyet12/")]
    [InlineData("/repo")]
    public void Rejects_invalid_input(string? input)
    {
        var ok = RepoRefParser.TryParse(input, out _);

        Assert.False(ok);
    }
}
