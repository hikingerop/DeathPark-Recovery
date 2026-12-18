namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002DC")]
public abstract class KeyedHashAlgorithm : HashAlgorithm
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C46")]
	protected Byte[] KeyValue; //Field offset: 0x28

	[Token(Token = "0x17000275")]
	public override Byte[] Key
	{
		[Address(RVA = "0x117161C", Offset = "0x117161C", Length = "0x78")]
		[Token(Token = "0x6001804")]
		 get { } //Length: 120
		[Address(RVA = "0x1171694", Offset = "0x1171694", Length = "0xF8")]
		[Token(Token = "0x6001805")]
		 set { } //Length: 248
	}

	[Address(RVA = "0x1170BF8", Offset = "0x1170BF8", Length = "0x8")]
	[Token(Token = "0x6001802")]
	protected KeyedHashAlgorithm() { }

	[Address(RVA = "0x1170BA0", Offset = "0x1170BA0", Length = "0x48")]
	[Token(Token = "0x6001803")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x117161C", Offset = "0x117161C", Length = "0x78")]
	[Token(Token = "0x6001804")]
	public override Byte[] get_Key() { }

	[Address(RVA = "0x1171694", Offset = "0x1171694", Length = "0xF8")]
	[Token(Token = "0x6001805")]
	public override void set_Key(Byte[] value) { }

}

