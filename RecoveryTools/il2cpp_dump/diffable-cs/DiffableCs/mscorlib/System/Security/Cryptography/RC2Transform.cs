namespace System.Security.Cryptography;

[Token(Token = "0x2000303")]
internal class RC2Transform : SymmetricTransform
{
	[Token(Token = "0x4000CCB")]
	private static readonly Byte[] pitable; //Field offset: 0x0
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000CC5")]
	private ushort R0; //Field offset: 0x58
	[FieldOffset(Offset = "0x5A")]
	[Token(Token = "0x4000CC6")]
	private ushort R1; //Field offset: 0x5A
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000CC7")]
	private ushort R2; //Field offset: 0x5C
	[FieldOffset(Offset = "0x5E")]
	[Token(Token = "0x4000CC8")]
	private ushort R3; //Field offset: 0x5E
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000CC9")]
	private UInt16[] K; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000CCA")]
	private int j; //Field offset: 0x68

	[Address(RVA = "0x118496C", Offset = "0x118496C", Length = "0x94")]
	[Token(Token = "0x600191B")]
	private static RC2Transform() { }

	[Address(RVA = "0x1183B1C", Offset = "0x1183B1C", Length = "0x528")]
	[Token(Token = "0x6001919")]
	public RC2Transform(RC2 rc2Algo, bool encryption, Byte[] key, Byte[] iv) { }

	[Address(RVA = "0x1184044", Offset = "0x1184044", Length = "0x928")]
	[Token(Token = "0x600191A")]
	protected virtual void ECB(Byte[] input, Byte[] output) { }

}

