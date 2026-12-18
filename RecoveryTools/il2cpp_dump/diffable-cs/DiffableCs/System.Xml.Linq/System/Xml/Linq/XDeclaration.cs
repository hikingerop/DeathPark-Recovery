namespace System.Xml.Linq;

[Token(Token = "0x200000C")]
public class XDeclaration
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000013")]
	private string _version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000014")]
	private string _encoding; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000015")]
	private string _standalone; //Field offset: 0x20

	[Token(Token = "0x1700000B")]
	public string Encoding
	{
		[Address(RVA = "0x154786C", Offset = "0x154786C", Length = "0x8")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public string Standalone
	{
		[Address(RVA = "0x1547874", Offset = "0x1547874", Length = "0x8")]
		[Token(Token = "0x6000040")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public string Version
	{
		[Address(RVA = "0x154787C", Offset = "0x154787C", Length = "0x8")]
		[Token(Token = "0x6000041")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15477B0", Offset = "0x15477B0", Length = "0x3C")]
	[Token(Token = "0x600003D")]
	public XDeclaration(string version, string encoding, string standalone) { }

	[Address(RVA = "0x15477EC", Offset = "0x15477EC", Length = "0x80")]
	[Token(Token = "0x600003E")]
	public XDeclaration(XDeclaration other) { }

	[Address(RVA = "0x154786C", Offset = "0x154786C", Length = "0x8")]
	[Token(Token = "0x600003F")]
	public string get_Encoding() { }

	[Address(RVA = "0x1547874", Offset = "0x1547874", Length = "0x8")]
	[Token(Token = "0x6000040")]
	public string get_Standalone() { }

	[Address(RVA = "0x154787C", Offset = "0x154787C", Length = "0x8")]
	[Token(Token = "0x6000041")]
	public string get_Version() { }

	[Address(RVA = "0x1547884", Offset = "0x1547884", Length = "0x16C")]
	[Token(Token = "0x6000042")]
	public virtual string ToString() { }

}

