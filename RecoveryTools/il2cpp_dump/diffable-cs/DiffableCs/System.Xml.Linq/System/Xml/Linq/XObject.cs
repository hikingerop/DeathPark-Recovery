namespace System.Xml.Linq;

[Token(Token = "0x200001F")]
public abstract class XObject : IXmlLineInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000050")]
	internal XContainer parent; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000051")]
	internal object annotations; //Field offset: 0x18

	[Token(Token = "0x17000024")]
	public string BaseUri
	{
		[Address(RVA = "0x15475B4", Offset = "0x15475B4", Length = "0x80")]
		[Token(Token = "0x60000BF")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000029")]
	internal bool HasBaseUri
	{
		[Address(RVA = "0x1547560", Offset = "0x1547560", Length = "0x54")]
		[Token(Token = "0x60000C8")]
		internal get { } //Length: 84
	}

	[Token(Token = "0x17000025")]
	public abstract XmlNodeType NodeType
	{
		[Token(Token = "0x60000C0")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000026")]
	public XElement Parent
	{
		[Address(RVA = "0x154AF84", Offset = "0x154AF84", Length = "0x7C")]
		[Token(Token = "0x60000C1")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000027")]
	private override int System.Xml.IXmlLineInfo.LineNumber
	{
		[Address(RVA = "0x154B194", Offset = "0x154B194", Length = "0x54")]
		[Token(Token = "0x60000C6")]
		private get { } //Length: 84
	}

	[Token(Token = "0x17000028")]
	private override int System.Xml.IXmlLineInfo.LinePosition
	{
		[Address(RVA = "0x154B1E8", Offset = "0x154B1E8", Length = "0x54")]
		[Token(Token = "0x60000C7")]
		private get { } //Length: 84
	}

	[Address(RVA = "0x1543354", Offset = "0x1543354", Length = "0x8")]
	[Token(Token = "0x60000BE")]
	internal XObject() { }

	[Address(RVA = "0x1549360", Offset = "0x1549360", Length = "0x214")]
	[Token(Token = "0x60000C2")]
	public void AddAnnotation(object annotation) { }

	[Address(RVA = "0xF60700", Offset = "0xF60700", Length = "0x108")]
	[Token(Token = "0x60000C4")]
	public T Annotation() { }

	[Address(RVA = "0x154B000", Offset = "0x154B000", Length = "0x140")]
	[Token(Token = "0x60000C3")]
	private object AnnotationForSealedType(Type type) { }

	[Address(RVA = "0x15475B4", Offset = "0x15475B4", Length = "0x80")]
	[Token(Token = "0x60000BF")]
	public string get_BaseUri() { }

	[Address(RVA = "0x1547560", Offset = "0x1547560", Length = "0x54")]
	[Token(Token = "0x60000C8")]
	internal bool get_HasBaseUri() { }

	[Token(Token = "0x60000C0")]
	public abstract XmlNodeType get_NodeType() { }

	[Address(RVA = "0x154AF84", Offset = "0x154AF84", Length = "0x7C")]
	[Token(Token = "0x60000C1")]
	public XElement get_Parent() { }

	[Address(RVA = "0x154AAE4", Offset = "0x154AAE4", Length = "0xD4")]
	[Token(Token = "0x60000CE")]
	internal SaveOptions GetSaveOptionsFromAnnotations() { }

	[Address(RVA = "0x1545798", Offset = "0x1545798", Length = "0xAC")]
	[Token(Token = "0x60000C9")]
	internal bool NotifyChanged(object sender, XObjectChangeEventArgs e) { }

	[Address(RVA = "0x15456EC", Offset = "0x15456EC", Length = "0xAC")]
	[Token(Token = "0x60000CA")]
	internal bool NotifyChanging(object sender, XObjectChangeEventArgs e) { }

	[Address(RVA = "0x1547414", Offset = "0x1547414", Length = "0x6C")]
	[Token(Token = "0x60000CB")]
	internal void SetBaseUri(string baseUri) { }

	[Address(RVA = "0x1547480", Offset = "0x1547480", Length = "0x70")]
	[Token(Token = "0x60000CC")]
	internal void SetLineInfo(int lineNumber, int linePosition) { }

	[Address(RVA = "0x1544B50", Offset = "0x1544B50", Length = "0x70")]
	[Token(Token = "0x60000CD")]
	internal bool SkipNotify() { }

	[Address(RVA = "0x154B194", Offset = "0x154B194", Length = "0x54")]
	[Token(Token = "0x60000C6")]
	private override int System.Xml.IXmlLineInfo.get_LineNumber() { }

	[Address(RVA = "0x154B1E8", Offset = "0x154B1E8", Length = "0x54")]
	[Token(Token = "0x60000C7")]
	private override int System.Xml.IXmlLineInfo.get_LinePosition() { }

	[Address(RVA = "0x154B140", Offset = "0x154B140", Length = "0x54")]
	[Token(Token = "0x60000C5")]
	private override bool System.Xml.IXmlLineInfo.HasLineInfo() { }

}

