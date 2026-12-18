namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000013")]
internal static class CoreLogger
{

	[Address(RVA = "0x199B540", Offset = "0x199B540", Length = "0x120")]
	[Token(Token = "0x600000F")]
	public static void LogError(object message) { }

	[Address(RVA = "0x199B660", Offset = "0x199B660", Length = "0x124")]
	[Token(Token = "0x6000010")]
	public static void LogException(Exception exception) { }

	[Address(RVA = "0x199B420", Offset = "0x199B420", Length = "0x120")]
	[Token(Token = "0x600000E")]
	public static void LogWarning(object message) { }

}

