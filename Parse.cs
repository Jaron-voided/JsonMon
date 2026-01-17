using System.Text.Json;

namespace JsonMon;

public static class ParseMap
{
    public static Dictionary<string, RawPokemon> ParseJson()
    {
        var filePath = "./pokemonDB_dataset.json";
        var json = File.ReadAllText(filePath);
        var rawPokemon = JsonSerializer.Deserialize<Dictionary<string, RawPokemon>>(json);
        
        return rawPokemon;
    }

    public static Stats MapStats(string baseStat, string minStat, string maxStat)
    {
        int baseNum = int.Parse(baseStat);
        int minNum = int.Parse(minStat);
        int maxNum = int.Parse(maxStat);
        
        return new Stats
        {
            Base = baseNum,
            Min = minNum,
            Max = maxNum
        };
    }

    public static Pokemon MapPokemon(string name, RawPokemon pokemon)
    {
        int baseExp = int.TryParse(pokemon.BaseExp, out var exp) ? exp : 0;
        
        return new Pokemon
        {
            Name = name,
            Type = pokemon.Type,
            Species = pokemon.Species,
            Height = pokemon.Height,
            Weight = pokemon.Weight,
            Abilities = pokemon.Abilities,
            EVYield = pokemon.EVYield,
            CatchRate = pokemon.CatchRate,
            BaseFriendship = pokemon.BaseFriendship,
            BaseExp = baseExp,
            GrowthRate = pokemon.GrowthRate,
            EggGroups = pokemon.EggGroups,
            Gender = pokemon.Gender,
            EggCycles = pokemon.EggCycles,

            HP = MapStats(pokemon.HPBase, pokemon.HPMin, pokemon.HPMax),
            Attack = MapStats(pokemon.AttackBase, pokemon.AttackMin, pokemon.AttackMax),
            Defense = MapStats(pokemon.DefenseBase, pokemon.DefenseMin, pokemon.DefenseMax),
            SpecialAttack = MapStats(pokemon.SpecialAttackBase, pokemon.SpecialAttackMin, pokemon.SpecialAttackMax),
            SpecialDefense = MapStats(pokemon.SpecialDefenseBase, pokemon.SpecialDefenseMin, pokemon.SpecialDefenseMax),
            Speed = MapStats(pokemon.SpeedBase, pokemon.SpeedMin, pokemon.SpeedMax)
        };
    }

    public static Dictionary<string, Pokemon> MapAllPokemon(Dictionary<string, RawPokemon> rawPokemon)
    {
        var result = new Dictionary<string, Pokemon>(rawPokemon.Count);

        foreach (var (name, raw) in rawPokemon)
        {
            result[name] = MapPokemon(name, raw);
        }

        return result;
    }
}