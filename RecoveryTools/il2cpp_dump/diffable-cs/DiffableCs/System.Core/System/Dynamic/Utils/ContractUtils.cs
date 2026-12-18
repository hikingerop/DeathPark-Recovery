namespace System.Dynamic.Utils;

[Token(Token = "0x200027D")]
internal static class ContractUtils
{

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x17000286")]
	public static Exception Unreachable
	{
		[Address(RVA = "0x141D570", Offset = "0x141D570", Length = "0x6C")]
		[Token(Token = "0x6000C68")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x141D570", Offset = "0x141D570", Length = "0x6C")]
	[Token(Token = "0x6000C68")]
	public static Exception get_Unreachable() { }

	[Address(RVA = "0x141D634", Offset = "0x141D634", Length = "0x88")]
	[Token(Token = "0x6000C6D")]
	private static string GetParamName(string paramName, int index) { }

	[Address(RVA = "0x141D00C", Offset = "0x141D00C", Length = "0x34")]
	[Token(Token = "0x6000C69")]
	public static void Requires(bool precondition, string paramName) { }

	[Address(RVA = "0xF09BA4", Offset = "0xF09BA4", Length = "0x130")]
	[Token(Token = "0x6000C6E")]
	public static void RequiresArrayRange(IList<T> array, int offset, int count, string offsetName, string countName) { }

	[Address(RVA = "0x141AE6C", Offset = "0x141AE6C", Length = "0x4C")]
	[Token(Token = "0x6000C6A")]
	public static void RequiresNotNull(object value, string paramName) { }

	[Address(RVA = "0x141D5DC", Offset = "0x141D5DC", Length = "0x58")]
	[Token(Token = "0x6000C6B")]
	public static void RequiresNotNull(object value, string paramName, int index) { }

	[Address(RVA = "0xF09CD4", Offset = "0xF09CD4", Length = "0x23C")]
	[Token(Token = "0x6000C6C")]
	public static void RequiresNotNullItems(IList<T> array, string arrayName) { }

}

