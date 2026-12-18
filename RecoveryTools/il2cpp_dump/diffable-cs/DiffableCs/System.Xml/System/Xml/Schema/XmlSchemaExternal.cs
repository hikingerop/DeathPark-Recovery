namespace System.Xml.Schema;

[Token(Token = "0x2000213")]
public abstract class XmlSchemaExternal : XmlSchemaObject
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B64")]
	private string location; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B65")]
	private Uri baseUri; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B66")]
	private XmlSchema schema; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B67")]
	private string id; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B68")]
	private XmlAttribute[] moreAttributes; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B69")]
	private Compositor compositor; //Field offset: 0x60

	[Token(Token = "0x170005EA")]
	[XmlIgnore]
	internal Uri BaseUri
	{
		[Address(RVA = "0x15BA74C", Offset = "0x15BA74C", Length = "0x8")]
		[Token(Token = "0x6001572")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BA754", Offset = "0x15BA754", Length = "0x8")]
		[Token(Token = "0x6001573")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005EC")]
	internal Compositor Compositor
	{
		[Address(RVA = "0x15BA774", Offset = "0x15BA774", Length = "0x8")]
		[Token(Token = "0x6001577")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BA77C", Offset = "0x15BA77C", Length = "0x8")]
		[Token(Token = "0x6001578")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005E9")]
	[XmlAttribute("id", DataType = "ID")]
	public string Id
	{
		[Address(RVA = "0x15BA73C", Offset = "0x15BA73C", Length = "0x8")]
		[Token(Token = "0x6001570")]
		 get { } //Length: 8
		[Address(RVA = "0x15BA744", Offset = "0x15BA744", Length = "0x8")]
		[Token(Token = "0x6001571")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005EB")]
	[XmlIgnore]
	internal virtual string IdAttribute
	{
		[Address(RVA = "0x15BA75C", Offset = "0x15BA75C", Length = "0x8")]
		[Token(Token = "0x6001574")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BA764", Offset = "0x15BA764", Length = "0x8")]
		[Token(Token = "0x6001575")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005E8")]
	[XmlIgnore]
	public XmlSchema Schema
	{
		[Address(RVA = "0x15BA72C", Offset = "0x15BA72C", Length = "0x8")]
		[Token(Token = "0x600156E")]
		 get { } //Length: 8
		[Address(RVA = "0x15BA734", Offset = "0x15BA734", Length = "0x8")]
		[Token(Token = "0x600156F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005E7")]
	[XmlAttribute("schemaLocation", DataType = "anyURI")]
	public string SchemaLocation
	{
		[Address(RVA = "0x15BA71C", Offset = "0x15BA71C", Length = "0x8")]
		[Token(Token = "0x600156C")]
		 get { } //Length: 8
		[Address(RVA = "0x15BA724", Offset = "0x15BA724", Length = "0x8")]
		[Token(Token = "0x600156D")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15BA784", Offset = "0x15BA784", Length = "0x8")]
	[Token(Token = "0x6001579")]
	protected XmlSchemaExternal() { }

	[Address(RVA = "0x15BA74C", Offset = "0x15BA74C", Length = "0x8")]
	[Token(Token = "0x6001572")]
	internal Uri get_BaseUri() { }

	[Address(RVA = "0x15BA774", Offset = "0x15BA774", Length = "0x8")]
	[Token(Token = "0x6001577")]
	internal Compositor get_Compositor() { }

	[Address(RVA = "0x15BA73C", Offset = "0x15BA73C", Length = "0x8")]
	[Token(Token = "0x6001570")]
	public string get_Id() { }

	[Address(RVA = "0x15BA75C", Offset = "0x15BA75C", Length = "0x8")]
	[Token(Token = "0x6001574")]
	internal virtual string get_IdAttribute() { }

	[Address(RVA = "0x15BA72C", Offset = "0x15BA72C", Length = "0x8")]
	[Token(Token = "0x600156E")]
	public XmlSchema get_Schema() { }

	[Address(RVA = "0x15BA71C", Offset = "0x15BA71C", Length = "0x8")]
	[Token(Token = "0x600156C")]
	public string get_SchemaLocation() { }

	[Address(RVA = "0x15BA754", Offset = "0x15BA754", Length = "0x8")]
	[Token(Token = "0x6001573")]
	internal void set_BaseUri(Uri value) { }

	[Address(RVA = "0x15BA77C", Offset = "0x15BA77C", Length = "0x8")]
	[Token(Token = "0x6001578")]
	internal void set_Compositor(Compositor value) { }

	[Address(RVA = "0x15BA744", Offset = "0x15BA744", Length = "0x8")]
	[Token(Token = "0x6001571")]
	public void set_Id(string value) { }

	[Address(RVA = "0x15BA764", Offset = "0x15BA764", Length = "0x8")]
	[Token(Token = "0x6001575")]
	internal virtual void set_IdAttribute(string value) { }

	[Address(RVA = "0x15BA734", Offset = "0x15BA734", Length = "0x8")]
	[Token(Token = "0x600156F")]
	public void set_Schema(XmlSchema value) { }

	[Address(RVA = "0x15BA724", Offset = "0x15BA724", Length = "0x8")]
	[Token(Token = "0x600156D")]
	public void set_SchemaLocation(string value) { }

	[Address(RVA = "0x15BA76C", Offset = "0x15BA76C", Length = "0x8")]
	[Token(Token = "0x6001576")]
	internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

}

