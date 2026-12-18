namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000114")]
internal class XDocumentTypeWrapper : XObjectWrapper, IXmlDocumentType, IXmlNode
{
	[FieldOffset(Offset = "0x18")]
	[Nullable(1)]
	[Token(Token = "0x40003AE")]
	private readonly XDocumentType _documentType; //Field offset: 0x18

	[Token(Token = "0x17000186")]
	public override string InternalSubset
	{
		[Address(RVA = "0x13926B8", Offset = "0x13926B8", Length = "0x18")]
		[Token(Token = "0x600089E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000187")]
	public virtual string LocalName
	{
		[Address(RVA = "0x13926D0", Offset = "0x13926D0", Length = "0x40")]
		[Token(Token = "0x600089F")]
		 get { } //Length: 64
	}

	[Nullable(1)]
	[Token(Token = "0x17000183")]
	public override string Name
	{
		[Address(RVA = "0x1392670", Offset = "0x1392670", Length = "0x18")]
		[NullableContext(1)]
		[Token(Token = "0x600089B")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000185")]
	public override string Public
	{
		[Address(RVA = "0x13926A0", Offset = "0x13926A0", Length = "0x18")]
		[Token(Token = "0x600089D")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000184")]
	public override string System
	{
		[Address(RVA = "0x1392688", Offset = "0x1392688", Length = "0x18")]
		[Token(Token = "0x600089C")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1392648", Offset = "0x1392648", Length = "0x28")]
	[NullableContext(1)]
	[Token(Token = "0x600089A")]
	public XDocumentTypeWrapper(XDocumentType documentType) { }

	[Address(RVA = "0x13926B8", Offset = "0x13926B8", Length = "0x18")]
	[Token(Token = "0x600089E")]
	public override string get_InternalSubset() { }

	[Address(RVA = "0x13926D0", Offset = "0x13926D0", Length = "0x40")]
	[Token(Token = "0x600089F")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1392670", Offset = "0x1392670", Length = "0x18")]
	[NullableContext(1)]
	[Token(Token = "0x600089B")]
	public override string get_Name() { }

	[Address(RVA = "0x13926A0", Offset = "0x13926A0", Length = "0x18")]
	[Token(Token = "0x600089D")]
	public override string get_Public() { }

	[Address(RVA = "0x1392688", Offset = "0x1392688", Length = "0x18")]
	[Token(Token = "0x600089C")]
	public override string get_System() { }

}

