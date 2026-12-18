namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000113")]
internal class XDeclarationWrapper : XObjectWrapper, IXmlDeclaration, IXmlNode
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Nullable(1)]
	[Token(Token = "0x40003AD")]
	private readonly XDeclaration <Declaration>k__BackingField; //Field offset: 0x18

	[Nullable(1)]
	[Token(Token = "0x1700017E")]
	internal XDeclaration Declaration
	{
		[Address(RVA = "0x13925A0", Offset = "0x13925A0", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x6000894")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000181")]
	public override string Encoding
	{
		[Address(RVA = "0x1392618", Offset = "0x1392618", Length = "0x18")]
		[Token(Token = "0x6000898")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700017F")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x13925F8", Offset = "0x13925F8", Length = "0x8")]
		[Token(Token = "0x6000896")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000182")]
	public override string Standalone
	{
		[Address(RVA = "0x1392630", Offset = "0x1392630", Length = "0x18")]
		[Token(Token = "0x6000899")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000180")]
	public override string Version
	{
		[Address(RVA = "0x1392600", Offset = "0x1392600", Length = "0x18")]
		[Token(Token = "0x6000897")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x13925A8", Offset = "0x13925A8", Length = "0x28")]
	[NullableContext(1)]
	[Token(Token = "0x6000895")]
	public XDeclarationWrapper(XDeclaration declaration) { }

	[Address(RVA = "0x13925A0", Offset = "0x13925A0", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(1)]
	[Token(Token = "0x6000894")]
	internal XDeclaration get_Declaration() { }

	[Address(RVA = "0x1392618", Offset = "0x1392618", Length = "0x18")]
	[Token(Token = "0x6000898")]
	public override string get_Encoding() { }

	[Address(RVA = "0x13925F8", Offset = "0x13925F8", Length = "0x8")]
	[Token(Token = "0x6000896")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1392630", Offset = "0x1392630", Length = "0x18")]
	[Token(Token = "0x6000899")]
	public override string get_Standalone() { }

	[Address(RVA = "0x1392600", Offset = "0x1392600", Length = "0x18")]
	[Token(Token = "0x6000897")]
	public override string get_Version() { }

}

