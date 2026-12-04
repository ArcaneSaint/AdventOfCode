namespace AdventOfCode.Helpers;

internal static class StringExtensions
{
	internal static int ToInt(this string str)
	{
		return int.Parse(str);
	}
	internal static long ToLong(this string str)
	{
		return long.Parse(str);
	}

	//internal static string PadRight(this string str, int targetLength, char placeholder = ' ')
	//{
	//	var paddingLength = str.Length - targetLength;
	//	if (paddingLength <= 0)
	//	{
	//		return str;
	//	}
	//	return str + Enumerable.Range(0, paddingLength).Select(_ => placeholder).ToArray();
	//}
	//internal static string PadLeft(this string str, int targetLength, char placeholder = ' ')
	//{
	//	var paddingLength = str.Length - targetLength;
	//	if (paddingLength <= 0)
	//	{
	//		return str;
	//	}
	//	return Enumerable.Range(0, paddingLength).Select(_ => placeholder).ToArray() + str;
	//}
	//internal static char[] PadRight(this char[] str, int targetLength, char placeholder = ' ')
	//{
	//	var paddingLength = str.Length - targetLength;
	//	if (paddingLength <= 0)
	//	{
	//		return str;
	//	}
	//	return [.. str, .. Enumerable.Range(0, paddingLength).Select(_ => placeholder).ToArray()];
	//}
	//internal static char[] PadLeft(this char[] str, int targetLength, char placeholder = ' ')
	//{
	//	var paddingLength = str.Length - targetLength;
	//	if (paddingLength <= 0)
	//	{
	//		return str;
	//	}
	//	return [.. Enumerable.Range(0, paddingLength).Select(_ => placeholder).ToArray(), .. str];
	//}
	internal static string? AsNullIfWhiteSpace(this string str) => string.IsNullOrWhiteSpace(str) ? null : str;

	internal static ushort ToUInt16(this string str) { return ushort.Parse(str); }
}

