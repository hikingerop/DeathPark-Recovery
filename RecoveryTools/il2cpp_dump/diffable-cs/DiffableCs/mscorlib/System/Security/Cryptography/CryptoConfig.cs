namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002FF")]
public class CryptoConfig
{
	[Token(Token = "0x4000CA9")]
	private static readonly object lockObject; //Field offset: 0x0
	[Token(Token = "0x4000CAA")]
	private static Dictionary<String, Type> algorithms; //Field offset: 0x8

	[MonoLimitation("nothing is FIPS certified so it never make sense to restrict to this (empty) subset")]
	[Token(Token = "0x17000293")]
	public static bool AllowOnlyFipsAlgorithms
	{
		[Address(RVA = "0x117B108", Offset = "0x117B108", Length = "0x8")]
		[Token(Token = "0x60018F9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11810D0", Offset = "0x11810D0", Length = "0x70")]
	[Token(Token = "0x60018FA")]
	private static CryptoConfig() { }

	[Address(RVA = "0x117CCA0", Offset = "0x117CCA0", Length = "0x58")]
	[Token(Token = "0x60018F4")]
	public static object CreateFromName(string name) { }

	[Address(RVA = "0x117E374", Offset = "0x117E374", Length = "0x1EDC")]
	[Token(Token = "0x60018F5")]
	public static object CreateFromName(string name, Object[] args) { }

	[Address(RVA = "0x1180F74", Offset = "0x1180F74", Length = "0x15C")]
	[Token(Token = "0x60018F8")]
	private static Byte[] EncodeLongNumber(long x) { }

	[Address(RVA = "0x1180B74", Offset = "0x1180B74", Length = "0x400")]
	[Token(Token = "0x60018F7")]
	public static Byte[] EncodeOID(string str) { }

	[Address(RVA = "0x117B108", Offset = "0x117B108", Length = "0x8")]
	[Token(Token = "0x60018F9")]
	public static bool get_AllowOnlyFipsAlgorithms() { }

	[Address(RVA = "0x11803A0", Offset = "0x11803A0", Length = "0x7D4")]
	[Token(Token = "0x60018F6")]
	public static string MapNameToOID(string name) { }

}

