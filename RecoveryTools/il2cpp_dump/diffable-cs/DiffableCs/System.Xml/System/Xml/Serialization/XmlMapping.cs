namespace System.Xml.Serialization;

[Token(Token = "0x2000114")]
public abstract class XmlMapping
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000636")]
	private ObjectMap map; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000637")]
	private ArrayList relatedMaps; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000638")]
	private SerializationFormat format; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000639")]
	private SerializationSource source; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400063A")]
	internal string _elementName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400063B")]
	internal string _namespace; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400063C")]
	private string key; //Field offset: 0x40

	[Token(Token = "0x17000344")]
	public string ElementName
	{
		[Address(RVA = "0x166B4D8", Offset = "0x166B4D8", Length = "0x8")]
		[Token(Token = "0x6000C83")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000348")]
	internal SerializationFormat Format
	{
		[Address(RVA = "0x166B510", Offset = "0x166B510", Length = "0x8")]
		[Token(Token = "0x6000C8A")]
		internal get { } //Length: 8
		[Address(RVA = "0x166B518", Offset = "0x166B518", Length = "0x8")]
		[Token(Token = "0x6000C8B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000345")]
	public string Namespace
	{
		[Address(RVA = "0x166B4E0", Offset = "0x166B4E0", Length = "0x8")]
		[Token(Token = "0x6000C84")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000346")]
	internal ObjectMap ObjectMap
	{
		[Address(RVA = "0x166B4F0", Offset = "0x166B4F0", Length = "0x8")]
		[Token(Token = "0x6000C86")]
		internal get { } //Length: 8
		[Address(RVA = "0x166B4F8", Offset = "0x166B4F8", Length = "0x8")]
		[Token(Token = "0x6000C87")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000347")]
	internal ArrayList RelatedMaps
	{
		[Address(RVA = "0x166B500", Offset = "0x166B500", Length = "0x8")]
		[Token(Token = "0x6000C88")]
		internal get { } //Length: 8
		[Address(RVA = "0x166B508", Offset = "0x166B508", Length = "0x8")]
		[Token(Token = "0x6000C89")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000349")]
	internal SerializationSource Source
	{
		[Address(RVA = "0x166B520", Offset = "0x166B520", Length = "0x8")]
		[Token(Token = "0x6000C8C")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x166B4AC", Offset = "0x166B4AC", Length = "0x2C")]
	[Token(Token = "0x6000C82")]
	internal XmlMapping(string elementName, string ns) { }

	[Address(RVA = "0x166B4D8", Offset = "0x166B4D8", Length = "0x8")]
	[Token(Token = "0x6000C83")]
	public string get_ElementName() { }

	[Address(RVA = "0x166B510", Offset = "0x166B510", Length = "0x8")]
	[Token(Token = "0x6000C8A")]
	internal SerializationFormat get_Format() { }

	[Address(RVA = "0x166B4E0", Offset = "0x166B4E0", Length = "0x8")]
	[Token(Token = "0x6000C84")]
	public string get_Namespace() { }

	[Address(RVA = "0x166B4F0", Offset = "0x166B4F0", Length = "0x8")]
	[Token(Token = "0x6000C86")]
	internal ObjectMap get_ObjectMap() { }

	[Address(RVA = "0x166B500", Offset = "0x166B500", Length = "0x8")]
	[Token(Token = "0x6000C88")]
	internal ArrayList get_RelatedMaps() { }

	[Address(RVA = "0x166B520", Offset = "0x166B520", Length = "0x8")]
	[Token(Token = "0x6000C8C")]
	internal SerializationSource get_Source() { }

	[Address(RVA = "0x166B518", Offset = "0x166B518", Length = "0x8")]
	[Token(Token = "0x6000C8B")]
	internal void set_Format(SerializationFormat value) { }

	[Address(RVA = "0x166B4F8", Offset = "0x166B4F8", Length = "0x8")]
	[Token(Token = "0x6000C87")]
	internal void set_ObjectMap(ObjectMap value) { }

	[Address(RVA = "0x166B508", Offset = "0x166B508", Length = "0x8")]
	[Token(Token = "0x6000C89")]
	internal void set_RelatedMaps(ArrayList value) { }

	[Address(RVA = "0x166B4E8", Offset = "0x166B4E8", Length = "0x8")]
	[Token(Token = "0x6000C85")]
	public void SetKey(string key) { }

}

