namespace System.Xml.Schema;

[Token(Token = "0x2000230")]
public abstract class XmlSchemaObject
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B9E")]
	private int lineNum; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000B9F")]
	private int linePos; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BA0")]
	private string sourceUri; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000BA1")]
	private XmlSerializerNamespaces namespaces; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000BA2")]
	private XmlSchemaObject parent; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000BA3")]
	private bool isProcessing; //Field offset: 0x30

	[Token(Token = "0x17000619")]
	[XmlIgnore]
	internal override string IdAttribute
	{
		[Address(RVA = "0x15BB0BC", Offset = "0x15BB0BC", Length = "0x8")]
		[Token(Token = "0x60015F0")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BB0C4", Offset = "0x15BB0C4", Length = "0x4")]
		[Token(Token = "0x60015F1")]
		internal set { } //Length: 4
	}

	[Token(Token = "0x1700061B")]
	[XmlIgnore]
	internal bool IsProcessing
	{
		[Address(RVA = "0x15BB0DC", Offset = "0x15BB0DC", Length = "0x8")]
		[Token(Token = "0x60015F6")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BB0E4", Offset = "0x15BB0E4", Length = "0x8")]
		[Token(Token = "0x60015F7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000614")]
	[XmlIgnore]
	public int LineNumber
	{
		[Address(RVA = "0x15BB068", Offset = "0x15BB068", Length = "0x8")]
		[Token(Token = "0x60015E3")]
		 get { } //Length: 8
		[Address(RVA = "0x15BB070", Offset = "0x15BB070", Length = "0x8")]
		[Token(Token = "0x60015E4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000615")]
	[XmlIgnore]
	public int LinePosition
	{
		[Address(RVA = "0x15BB078", Offset = "0x15BB078", Length = "0x8")]
		[Token(Token = "0x60015E5")]
		 get { } //Length: 8
		[Address(RVA = "0x15BB080", Offset = "0x15BB080", Length = "0x8")]
		[Token(Token = "0x60015E6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700061A")]
	[XmlIgnore]
	internal override string NameAttribute
	{
		[Address(RVA = "0x15BB0D0", Offset = "0x15BB0D0", Length = "0x8")]
		[Token(Token = "0x60015F4")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BB0D8", Offset = "0x15BB0D8", Length = "0x4")]
		[Token(Token = "0x60015F5")]
		internal set { } //Length: 4
	}

	[Token(Token = "0x17000618")]
	[XmlNamespaceDeclarations]
	public XmlSerializerNamespaces Namespaces
	{
		[Address(RVA = "0x15B3FD8", Offset = "0x15B3FD8", Length = "0x64")]
		[Token(Token = "0x60015EB")]
		 get { } //Length: 100
		[Address(RVA = "0x15BB0A8", Offset = "0x15BB0A8", Length = "0x8")]
		[Token(Token = "0x60015EC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000617")]
	[XmlIgnore]
	public XmlSchemaObject Parent
	{
		[Address(RVA = "0x15BB098", Offset = "0x15BB098", Length = "0x8")]
		[Token(Token = "0x60015E9")]
		 get { } //Length: 8
		[Address(RVA = "0x15BB0A0", Offset = "0x15BB0A0", Length = "0x8")]
		[Token(Token = "0x60015EA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000616")]
	[XmlIgnore]
	public string SourceUri
	{
		[Address(RVA = "0x15BB088", Offset = "0x15BB088", Length = "0x8")]
		[Token(Token = "0x60015E7")]
		 get { } //Length: 8
		[Address(RVA = "0x15BB090", Offset = "0x15BB090", Length = "0x8")]
		[Token(Token = "0x60015E8")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15B3784", Offset = "0x15B3784", Length = "0x8")]
	[Token(Token = "0x60015F9")]
	protected XmlSchemaObject() { }

	[Address(RVA = "0x15BB0CC", Offset = "0x15BB0CC", Length = "0x4")]
	[Token(Token = "0x60015F3")]
	internal override void AddAnnotation(XmlSchemaAnnotation annotation) { }

	[Address(RVA = "0x15BB0EC", Offset = "0x15BB0EC", Length = "0x80")]
	[Token(Token = "0x60015F8")]
	internal override XmlSchemaObject Clone() { }

	[Address(RVA = "0x15BB0BC", Offset = "0x15BB0BC", Length = "0x8")]
	[Token(Token = "0x60015F0")]
	internal override string get_IdAttribute() { }

	[Address(RVA = "0x15BB0DC", Offset = "0x15BB0DC", Length = "0x8")]
	[Token(Token = "0x60015F6")]
	internal bool get_IsProcessing() { }

	[Address(RVA = "0x15BB068", Offset = "0x15BB068", Length = "0x8")]
	[Token(Token = "0x60015E3")]
	public int get_LineNumber() { }

	[Address(RVA = "0x15BB078", Offset = "0x15BB078", Length = "0x8")]
	[Token(Token = "0x60015E5")]
	public int get_LinePosition() { }

	[Address(RVA = "0x15BB0D0", Offset = "0x15BB0D0", Length = "0x8")]
	[Token(Token = "0x60015F4")]
	internal override string get_NameAttribute() { }

	[Address(RVA = "0x15B3FD8", Offset = "0x15B3FD8", Length = "0x64")]
	[Token(Token = "0x60015EB")]
	public XmlSerializerNamespaces get_Namespaces() { }

	[Address(RVA = "0x15BB098", Offset = "0x15BB098", Length = "0x8")]
	[Token(Token = "0x60015E9")]
	public XmlSchemaObject get_Parent() { }

	[Address(RVA = "0x15BB088", Offset = "0x15BB088", Length = "0x8")]
	[Token(Token = "0x60015E7")]
	public string get_SourceUri() { }

	[Address(RVA = "0x15BB0B0", Offset = "0x15BB0B0", Length = "0x4")]
	[Token(Token = "0x60015ED")]
	internal override void OnAdd(XmlSchemaObjectCollection container, object item) { }

	[Address(RVA = "0x15BB0B8", Offset = "0x15BB0B8", Length = "0x4")]
	[Token(Token = "0x60015EF")]
	internal override void OnClear(XmlSchemaObjectCollection container) { }

	[Address(RVA = "0x15BB0B4", Offset = "0x15BB0B4", Length = "0x4")]
	[Token(Token = "0x60015EE")]
	internal override void OnRemove(XmlSchemaObjectCollection container, object item) { }

	[Address(RVA = "0x15BB0C4", Offset = "0x15BB0C4", Length = "0x4")]
	[Token(Token = "0x60015F1")]
	internal override void set_IdAttribute(string value) { }

	[Address(RVA = "0x15BB0E4", Offset = "0x15BB0E4", Length = "0x8")]
	[Token(Token = "0x60015F7")]
	internal void set_IsProcessing(bool value) { }

	[Address(RVA = "0x15BB070", Offset = "0x15BB070", Length = "0x8")]
	[Token(Token = "0x60015E4")]
	public void set_LineNumber(int value) { }

	[Address(RVA = "0x15BB080", Offset = "0x15BB080", Length = "0x8")]
	[Token(Token = "0x60015E6")]
	public void set_LinePosition(int value) { }

	[Address(RVA = "0x15BB0D8", Offset = "0x15BB0D8", Length = "0x4")]
	[Token(Token = "0x60015F5")]
	internal override void set_NameAttribute(string value) { }

	[Address(RVA = "0x15BB0A8", Offset = "0x15BB0A8", Length = "0x8")]
	[Token(Token = "0x60015EC")]
	public void set_Namespaces(XmlSerializerNamespaces value) { }

	[Address(RVA = "0x15BB0A0", Offset = "0x15BB0A0", Length = "0x8")]
	[Token(Token = "0x60015EA")]
	public void set_Parent(XmlSchemaObject value) { }

	[Address(RVA = "0x15BB090", Offset = "0x15BB090", Length = "0x8")]
	[Token(Token = "0x60015E8")]
	public void set_SourceUri(string value) { }

	[Address(RVA = "0x15BB0C8", Offset = "0x15BB0C8", Length = "0x4")]
	[Token(Token = "0x60015F2")]
	internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

}

