namespace EuphoriaGames.DeathPark.Utils;

[Extension]
[Token(Token = "0x200030B")]
public static class Timestamp
{
	[Token(Token = "0x4000C9F")]
	public const string DateFormat = "yyyy-MM-dd"; //Field offset: 0x0
	[Token(Token = "0x4000CA0")]
	public const string IsoFormat = "yyyy-MM-ddTHH:mm:ss.fffZ"; //Field offset: 0x0
	[Token(Token = "0x4000CA1")]
	public const string LogFormat = "yyyy-MM-dd HH:mm:ss.fff"; //Field offset: 0x0

	[Address(RVA = "0xEAE50C", Offset = "0xEAE50C", Length = "0xAC")]
	[Token(Token = "0x60010A9")]
	public static string Now(string format = "yyyy-MM-ddTHH:mm:ss.fffZ") { }

	[Address(RVA = "0xEAE5B8", Offset = "0xEAE5B8", Length = "0x94")]
	[Token(Token = "0x60010AA")]
	public static DateTime ParseLocal(string timestamp) { }

	[Address(RVA = "0xEAE64C", Offset = "0xEAE64C", Length = "0x30")]
	[Token(Token = "0x60010AB")]
	public static DateTime ParseLocalOrDefault(string timestamp, DateTime defaultValue = null) { }

	[Address(RVA = "0xEAE720", Offset = "0xEAE720", Length = "0xB4")]
	[Extension]
	[Token(Token = "0x60010AD")]
	public static string ToTimestamp(DateTime localTime, string format = "yyyy-MM-ddTHH:mm:ss.fffZ") { }

	[Address(RVA = "0xEAE67C", Offset = "0xEAE67C", Length = "0xA4")]
	[Token(Token = "0x60010AC")]
	public static bool TryParseLocal(string timestamp, out DateTime result) { }

}

