namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000010")]
internal class SignerInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002E")]
	private int <Version>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002F")]
	private string <IssuerSerialNumber>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000030")]
	private Byte[] <EncryptedDigest>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000020")]
	private Byte[] EncryptedDigest
	{
		[Address(RVA = "0x18A3F84", Offset = "0x18A3F84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	private string IssuerSerialNumber
	{
		[Address(RVA = "0x18A3F7C", Offset = "0x18A3F7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008A")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public private int Version
	{
		[Address(RVA = "0x18A3F6C", Offset = "0x18A3F6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000088")]
		 get { } //Length: 8
		[Address(RVA = "0x18A3F74", Offset = "0x18A3F74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000089")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x18A3D90", Offset = "0x18A3D90", Length = "0x1DC")]
	[Token(Token = "0x600008C")]
	public SignerInfo(Asn1Node n) { }

	[Address(RVA = "0x18A3F6C", Offset = "0x18A3F6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000088")]
	public int get_Version() { }

	[Address(RVA = "0x18A3F84", Offset = "0x18A3F84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008B")]
	private void set_EncryptedDigest(Byte[] value) { }

	[Address(RVA = "0x18A3F7C", Offset = "0x18A3F7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008A")]
	private void set_IssuerSerialNumber(string value) { }

	[Address(RVA = "0x18A3F74", Offset = "0x18A3F74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000089")]
	private void set_Version(int value) { }

}

