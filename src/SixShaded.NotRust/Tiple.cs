using System.Collections.Generic;
using System.Collections;
using System;

#nullable disable
namespace SixShaded.NotRust;

public interface ITiple<out Ta, out Tb>
{
    Ta A { get; }
    Tb B { get; }
}

public record Tiple<Ta, Tb>(Ta a, Tb b) : ITiple<Ta, Tb>
{
    public static implicit operator Tiple<Ta, Tb>(ValueTuple<Ta, Tb> tup) => new(tup.Item1, tup.Item2);
    public static implicit operator ValueTuple<Ta, Tb>(Tiple<Ta, Tb> tup) => new(tup.A, tup.B);
    public override string ToString() => $"({A}, {B})";
    public Ta A { get; } = a;
    public Tb B { get; } = b;
}

public static class TipleExtensions
{
    public static Tiple<Ta, Tb> Concrete<Ta, Tb>(this ITiple<Ta, Tb> tup) => tup is Tiple<Ta, Tb> o ? o : new(tup.A, tup.B);
    public static ITiple<Ta, Tb> Tiple<Ta, Tb>(this ITiple<Ta, Tb> tiple) => tiple;
    public static ITiple<Tb, Ta> Swapped<Ta, Tb>(this ITiple<Ta, Tb> tiple) => new Tiple<Tb, Ta>(tiple.B, tiple.A);
    public static ITiple<Ta, Tb> Tiple<Ta, Tb>(this ValueTuple<Ta, Tb> tup) => new Tiple<Ta, Tb>(tup.Item1, tup.Item2);
    public static IEnumerable<ITiple<Ta, Tb>> Tipled<Ta, Tb>(this IEnumerable<Tiple<Ta, Tb>> tiples) => tiples.Map(x => (ITiple<Ta, Tb>)x);
    public static IEnumerable<ITiple<Ta, Tb>> Tipled<Ta, Tb>(this IEnumerable<ITiple<Ta, Tb>> tiples) => tiples;
    public static IEnumerable<ITiple<Ta, Tb>> Tipled<Ta, Tb>(this IEnumerable<ValueTuple<Ta, Tb>> tuples) => tuples.Map(tup => new Tiple<Ta, Tb>(tup.Item1, tup.Item2)).Tipled();
    public static KeyValuePair<K, T> ToKeyValuePair<K, T>(this ITiple<K, T> tiple) => new(tiple.A, tiple.B);
    public static ITiple<K, T> Tiple<K, T>(this KeyValuePair<K, T> pair) => new Tiple<K, T>(pair.Key, pair.Value);
}