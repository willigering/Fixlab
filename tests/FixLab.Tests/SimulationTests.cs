using Xunit;

namespace FixLab.Tests;

public class SimulationTests
{
    [Fact]
    public void Alle_Tickets_und_Ursachen_sind_loesbar() => Assert.Empty(Pruefungen.Alle());
}
