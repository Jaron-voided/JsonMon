// See https://aka.ms/new-console-template for more information

using System.Text.Json;
using JsonMon;

var rawDex = ParseMap.ParseJson();

var pokeDex = ParseMap.MapAllPokemon(rawDex);

foreach (var (name, pokemon) in pokeDex)
{
    Console.WriteLine($"{name} - {pokemon.Type}");
}
