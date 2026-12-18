namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x200010B")]
internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
{
	[FieldOffset(Offset = "0x28")]
	[Nullable(1)]
	[Token(Token = "0x40003A8")]
	private readonly XmlDeclaration _declaration; //Field offset: 0x28

	[Token(Token = "0x1700015D")]
	public override string Encoding
	{
		[Address(RVA = "0x139199C", Offset = "0x139199C", Length = "0x18")]
		[Token(Token = "0x600085F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700015E")]
	public override string Standalone
	{
		[Address(RVA = "0x13919B4", Offset = "0x13919B4", Length = "0x18")]
		[Token(Token = "0x6000860")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700015C")]
	public override string Version
	{
		[Address(RVA = "0x1391984", Offset = "0x1391984", Length = "0x18")]
		[Token(Token = "0x600085E")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1391384", Offset = "0x1391384", Length = "0x2C")]
	[NullableContext(1)]
	[Token(Token = "0x600085D")]
	public XmlDeclarationWrapper(XmlDeclaration declaration) { }

	[Address(RVA = "0x139199C", Offset = "0x139199C", Length = "0x18")]
	[Token(Token = "0x600085F")]
	public override string get_Encoding() { }

	[Address(RVA = "0x13919B4", Offset = "0x13919B4", Length = "0x18")]
	[Token(Token = "0x6000860")]
	public override string get_Standalone() { }

	[Address(RVA = "0x1391984", Offset = "0x1391984", Length = "0x18")]
	[Token(Token = "0x600085E")]
	public override string get_Version() { }

}

