namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E9")]
public struct RSAParameters
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C76")]
	public Byte[] Exponent; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000C77")]
	public Byte[] Modulus; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C78")]
	public Byte[] P; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C79")]
	public Byte[] Q; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C7A")]
	public Byte[] DP; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C7B")]
	public Byte[] DQ; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C7C")]
	public Byte[] InverseQ; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C7D")]
	public Byte[] D; //Field offset: 0x38

}

