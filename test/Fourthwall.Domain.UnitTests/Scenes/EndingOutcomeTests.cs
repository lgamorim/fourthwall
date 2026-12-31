using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class EndingOutcomeTests
{
    [Theory]
    [InlineData(EndingOutcomeKind.Death)]
    [InlineData(EndingOutcomeKind.Victory)]
    public void Should_HaveNoLabel_When_OutcomeIsDeathOrVictory(EndingOutcomeKind kind)
    {
        var outcome = new EndingOutcome(kind, null);

        Assert.Equal(kind, outcome.Kind);
        Assert.Null(outcome.Label);
    }

    [Fact]
    public void Should_KeepLabel_When_OutcomeIsOther()
    {
        var outcome = new EndingOutcome(EndingOutcomeKind.Other, "Lost at sea");

        Assert.Equal(EndingOutcomeKind.Other, outcome.Kind);
        Assert.Equal("Lost at sea", outcome.Label);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void Should_ThrowMissingOutcomeLabelException_When_OtherHasNoLabel(string? label)
    {
        Assert.Throws<MissingOutcomeLabelException>(() => new EndingOutcome(EndingOutcomeKind.Other, label));
    }

    [Theory]
    [InlineData(EndingOutcomeKind.Death, "Drowned")]
    [InlineData(EndingOutcomeKind.Victory, "Crowned")]
    [InlineData(EndingOutcomeKind.Death, "")]
    public void Should_ThrowUnexpectedOutcomeLabelException_When_DeathOrVictoryHasALabel(
        EndingOutcomeKind kind,
        string label)
    {
        Assert.Throws<UnexpectedOutcomeLabelException>(() => new EndingOutcome(kind, label));
    }

    [Fact]
    public void Should_ThrowArgumentOutOfRangeException_When_KindIsNotDefined()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new EndingOutcome((EndingOutcomeKind)99, null));
    }

    [Fact]
    public void Should_BeEqual_When_KindAndLabelAreEqual()
    {
        var first = new EndingOutcome(EndingOutcomeKind.Other, "Lost at sea");
        var second = new EndingOutcome(EndingOutcomeKind.Other, "Lost at sea");

        Assert.Equal(first, second);
    }

    [Fact]
    public void Should_NotBeEqual_When_KindsDiffer()
    {
        var death = new EndingOutcome(EndingOutcomeKind.Death, null);
        var victory = new EndingOutcome(EndingOutcomeKind.Victory, null);

        Assert.NotEqual(death, victory);
    }
}
