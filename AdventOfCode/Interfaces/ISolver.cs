namespace AdventOfCode.Interfaces;

public interface ISolver<T1, T2>
{
    public T1 Part1(params string[] input);
    public T2 Part2(params string[] input);

	abstract void Visualize(params string[] input);

	abstract string? AdditionalInfo { get; }
}

