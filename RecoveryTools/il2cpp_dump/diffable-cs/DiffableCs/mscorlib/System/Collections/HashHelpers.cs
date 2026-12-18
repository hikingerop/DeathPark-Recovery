namespace System.Collections;

[Token(Token = "0x2000574")]
internal static class HashHelpers
{
	[Token(Token = "0x4001705")]
	public static readonly Int32[] primes; //Field offset: 0x0
	[Token(Token = "0x4001706")]
	private static ConditionalWeakTable<Object, SerializationInfo> s_serializationInfoTable; //Field offset: 0x8

	[Token(Token = "0x17000609")]
	internal static ConditionalWeakTable<Object, SerializationInfo> SerializationInfoTable
	{
		[Address(RVA = "0x12453C4", Offset = "0x12453C4", Length = "0xD8")]
		[Token(Token = "0x600285F")]
		internal get { } //Length: 216
	}

	[Address(RVA = "0x124549C", Offset = "0x124549C", Length = "0x94")]
	[Token(Token = "0x6002860")]
	private static HashHelpers() { }

	[Address(RVA = "0x1245340", Offset = "0x1245340", Length = "0x84")]
	[Token(Token = "0x600285E")]
	public static int ExpandPrime(int oldSize) { }

	[Address(RVA = "0x12453C4", Offset = "0x12453C4", Length = "0xD8")]
	[Token(Token = "0x600285F")]
	internal static ConditionalWeakTable<Object, SerializationInfo> get_SerializationInfoTable() { }

	[Address(RVA = "0x12451BC", Offset = "0x12451BC", Length = "0x184")]
	[Token(Token = "0x600285D")]
	public static int GetPrime(int min) { }

	[Address(RVA = "0x1245118", Offset = "0x1245118", Length = "0xA4")]
	[Token(Token = "0x600285C")]
	public static bool IsPrime(int candidate) { }

}

