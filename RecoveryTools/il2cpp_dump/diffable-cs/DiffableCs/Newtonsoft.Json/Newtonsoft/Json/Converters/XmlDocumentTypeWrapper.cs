namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x200010C")]
internal class XmlDocumentTypeWrapper : XmlNodeWrapper, IXmlDocumentType, IXmlNode
{
	[FieldOffset(Offset = "0x28")]
	[Nullable(1)]
	[Token(Token = "0x40003A9")]
	private readonly XmlDocumentType _documentType; //Field offset: 0x28

	[Token(Token = "0x17000162")]
	public override string InternalSubset
	{
		[Address(RVA = "0x1391A18", Offset = "0x1391A18", Length = "0x18")]
		[Token(Token = "0x6000865")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000163")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1391A30", Offset = "0x1391A30", Length = "0x40")]
		[Token(Token = "0x6000866")]
		 get { } //Length: 64
	}

	[Nullable(1)]
	[Token(Token = "0x1700015F")]
	public override string Name
	{
		[Address(RVA = "0x13919CC", Offset = "0x13919CC", Length = "0x1C")]
		[NullableContext(1)]
		[Token(Token = "0x6000862")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000161")]
	public override string Public
	{
		[Address(RVA = "0x1391A00", Offset = "0x1391A00", Length = "0x18")]
		[Token(Token = "0x6000864")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000160")]
	public override string System
	{
		[Address(RVA = "0x13919E8", Offset = "0x13919E8", Length = "0x18")]
		[Token(Token = "0x6000863")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1391458", Offset = "0x1391458", Length = "0x2C")]
	[NullableContext(1)]
	[Token(Token = "0x6000861")]
	public XmlDocumentTypeWrapper(XmlDocumentType documentType) { }

	[Address(RVA = "0x1391A18", Offset = "0x1391A18", Length = "0x18")]
	[Token(Token = "0x6000865")]
	public override string get_InternalSubset() { }

	[Address(RVA = "0x1391A30", Offset = "0x1391A30", Length = "0x40")]
	[Token(Token = "0x6000866")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x13919CC", Offset = "0x13919CC", Length = "0x1C")]
	[NullableContext(1)]
	[Token(Token = "0x6000862")]
	public override string get_Name() { }

	[Address(RVA = "0x1391A00", Offset = "0x1391A00", Length = "0x18")]
	[Token(Token = "0x6000864")]
	public override string get_Public() { }

	[Address(RVA = "0x13919E8", Offset = "0x13919E8", Length = "0x18")]
	[Token(Token = "0x6000863")]
	public override string get_System() { }

}

