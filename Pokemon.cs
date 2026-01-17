using System.ComponentModel;
using System.Text.Json.Serialization;

namespace JsonMon;

public class Pokemon
{
	public required string Name { get; init; }
    public required string Type { get; init; }
    public required string Species { get; init; }
    public required string Height { get; init; }
    public required string Weight { get; init; }
    public required string Abilities { get; init; }

    public required string EVYield { get; init; }

    public required string CatchRate { get; init; }

    public required string BaseFriendship { get; init; }

    public required int BaseExp { get; init; }

    public required string GrowthRate { get; init; }

    public required string EggGroups { get; init; }
    public required string Gender { get; init; }

    public required string EggCycles { get; init; }

    public required Stats HP { get; init; }

    public required Stats Attack { get; init; }

    public required Stats Defense { get; init; }

    public required Stats SpecialAttack { get; init; }

    public required Stats SpecialDefense { get; init; }

    public required Stats Speed { get; init; }
}

public class Stats
{
 public required int Base { get; init; }
 public required int Min { get; init; }
 public required int Max { get; init; }

 
}
