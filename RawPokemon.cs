using System.Text.Json.Serialization;

namespace JsonMon;

public class RawPokemon
{
    public string Type { get; set; }
    public string Species { get; set; }
    public string Height { get; set; }
    public string Weight { get; set; }
    public string Abilities { get; set; }

    [JsonPropertyName("EV Yield")]
    public string EVYield { get; set; }

    [JsonPropertyName("Catch Rate")]
    public string CatchRate { get; set; }

    [JsonPropertyName("Base Friendship")]
    public string BaseFriendship { get; set; }

    [JsonPropertyName("Base Exp")]
    public string BaseExp { get; set; }

    [JsonPropertyName("Growth Rate")]
    public string GrowthRate { get; set; }

    [JsonPropertyName("Egg Groups")]
    public string EggGroups { get; set; }
    public string Gender { get; set; }

    [JsonPropertyName("Egg Cycles")]
    public string EggCycles { get; set; }

    [JsonPropertyName("HP Base")]
    public string HPBase { get; set; }

    [JsonPropertyName("HP Min")]
    public string HPMin { get; set; }

    [JsonPropertyName("HP Max")]
    public string HPMax { get; set; }

    [JsonPropertyName("Attack Base")]
    public string AttackBase { get; set; }

    [JsonPropertyName("Attack Min")]
    public string AttackMin { get; set; }

    [JsonPropertyName("Attack Max")]
    public string AttackMax { get; set; }

    [JsonPropertyName("Defense Base")]
    public string DefenseBase { get; set; }

    [JsonPropertyName("Defense Min")]
    public string DefenseMin { get; set; }

    [JsonPropertyName("Defense Max")]
    public string DefenseMax { get; set; }

    [JsonPropertyName("Special Attack Base")]
    public string SpecialAttackBase { get; set; }

    [JsonPropertyName("Special Attack Min")]
    public string SpecialAttackMin { get; set; }

    [JsonPropertyName("Special Attack Max")]
    public string SpecialAttackMax { get; set; }

    [JsonPropertyName("Special Defense Base")]
    public string SpecialDefenseBase { get; set; }

    [JsonPropertyName("Special Defense Min")]
    public string SpecialDefenseMin { get; set; }

    [JsonPropertyName("Special Defense Max")]
    public string SpecialDefenseMax { get; set; }

    [JsonPropertyName("Speed Base")]
    public string SpeedBase { get; set; }

    [JsonPropertyName("Speed Min")]
    public string SpeedMin { get; set; }

    [JsonPropertyName("Speed Max")]
    public string SpeedMax { get; set; }
}