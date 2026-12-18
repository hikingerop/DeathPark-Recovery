namespace System.Security.Cryptography.X509Certificates;

[MonoTODO("Some X500DistinguishedNameFlags options aren't supported, like DoNotUsePlusSign, DoNotUseQuotes and ForceUTF8Encoding")]
[Token(Token = "0x20000DC")]
public sealed class X500DistinguishedName : AsnEncodedData
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400043F")]
	private string name; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000440")]
	private Byte[] canonEncoding; //Field offset: 0x28

	[Token(Token = "0x170000CE")]
	public string Name
	{
		[Address(RVA = "0x170370C", Offset = "0x170370C", Length = "0x8")]
		[Token(Token = "0x60004E4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x170353C", Offset = "0x170353C", Length = "0xF8")]
	[Token(Token = "0x60004E3")]
	public X500DistinguishedName(Byte[] encodedDistinguishedName) { }

	[Address(RVA = "0x1703AFC", Offset = "0x1703AFC", Length = "0x1C8")]
	[Token(Token = "0x60004EA")]
	internal static bool AreEqual(X500DistinguishedName name1, X500DistinguishedName name2) { }

	[Address(RVA = "0x170392C", Offset = "0x170392C", Length = "0x1D0")]
	[Token(Token = "0x60004E9")]
	private static string Canonize(string s) { }

	[Address(RVA = "0x1703714", Offset = "0x1703714", Length = "0x144")]
	[Token(Token = "0x60004E5")]
	public string Decode(X500DistinguishedNameFlags flag) { }

	[Address(RVA = "0x1703634", Offset = "0x1703634", Length = "0xD8")]
	[Token(Token = "0x60004E8")]
	private void DecodeRawData() { }

	[Address(RVA = "0x17038D0", Offset = "0x17038D0", Length = "0x5C")]
	[Token(Token = "0x60004E6")]
	public virtual string Format(bool multiLine) { }

	[Address(RVA = "0x170370C", Offset = "0x170370C", Length = "0x8")]
	[Token(Token = "0x60004E4")]
	public string get_Name() { }

	[Address(RVA = "0x1703858", Offset = "0x1703858", Length = "0x78")]
	[Token(Token = "0x60004E7")]
	private static string GetSeparator(X500DistinguishedNameFlags flag) { }

}

