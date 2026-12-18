namespace System.Data;

[Token(Token = "0x200008D")]
internal sealed class SimpleType : ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002B9")]
	private string _baseType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002BA")]
	private SimpleType _baseSimpleType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002BB")]
	private XmlQualifiedName _xmlBaseType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002BC")]
	private string _name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002BD")]
	private int _length; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40002BE")]
	private int _minLength; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002BF")]
	private int _maxLength; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002C0")]
	private string _pattern; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002C1")]
	private string _ns; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002C2")]
	private string _maxExclusive; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002C3")]
	private string _maxInclusive; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002C4")]
	private string _minExclusive; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002C5")]
	private string _minInclusive; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40002C6")]
	internal string _enumeration; //Field offset: 0x70

	[Token(Token = "0x17000110")]
	internal SimpleType BaseSimpleType
	{
		[Address(RVA = "0x14A214C", Offset = "0x14A214C", Length = "0x8")]
		[Token(Token = "0x600071D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700010A")]
	internal string BaseType
	{
		[Address(RVA = "0x14A2114", Offset = "0x14A2114", Length = "0x8")]
		[Token(Token = "0x6000716")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700010E")]
	internal int Length
	{
		[Address(RVA = "0x14A2134", Offset = "0x14A2134", Length = "0x8")]
		[Token(Token = "0x600071A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700010F")]
	internal int MaxLength
	{
		[Address(RVA = "0x14A213C", Offset = "0x14A213C", Length = "0x8")]
		[Token(Token = "0x600071B")]
		internal get { } //Length: 8
		[Address(RVA = "0x14A2144", Offset = "0x14A2144", Length = "0x8")]
		[Token(Token = "0x600071C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700010C")]
	internal string Name
	{
		[Address(RVA = "0x14A2124", Offset = "0x14A2124", Length = "0x8")]
		[Token(Token = "0x6000718")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700010D")]
	internal string Namespace
	{
		[Address(RVA = "0x14A212C", Offset = "0x14A212C", Length = "0x8")]
		[Token(Token = "0x6000719")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000111")]
	public string SimpleTypeQualifiedName
	{
		[Address(RVA = "0x14A2154", Offset = "0x14A2154", Length = "0x70")]
		[Token(Token = "0x600071E")]
		 get { } //Length: 112
	}

	[Token(Token = "0x1700010B")]
	internal XmlQualifiedName XmlBaseType
	{
		[Address(RVA = "0x14A211C", Offset = "0x14A211C", Length = "0x8")]
		[Token(Token = "0x6000717")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x14A145C", Offset = "0x14A145C", Length = "0x60")]
	[Token(Token = "0x6000711")]
	internal SimpleType(string baseType) { }

	[Address(RVA = "0x14A14BC", Offset = "0x14A14BC", Length = "0x10C")]
	[Token(Token = "0x6000712")]
	internal SimpleType(XmlSchemaSimpleType node) { }

	[Address(RVA = "0x14A2AA0", Offset = "0x14A2AA0", Length = "0x64")]
	[Token(Token = "0x6000726")]
	internal bool CanHaveMaxLength() { }

	[Address(RVA = "0x14A2B04", Offset = "0x14A2B04", Length = "0x40")]
	[Token(Token = "0x6000727")]
	internal void ConvertToAnnonymousSimpleType() { }

	[Address(RVA = "0x14A274C", Offset = "0x14A274C", Length = "0xA8")]
	[Token(Token = "0x6000722")]
	internal static SimpleType CreateByteArrayType(string encoding) { }

	[Address(RVA = "0x14A2694", Offset = "0x14A2694", Length = "0xB8")]
	[Token(Token = "0x6000721")]
	internal static SimpleType CreateEnumeratedType(string values) { }

	[Address(RVA = "0x14A27F4", Offset = "0x14A27F4", Length = "0xB8")]
	[Token(Token = "0x6000723")]
	internal static SimpleType CreateLimitedStringType(int length) { }

	[Address(RVA = "0x14A28AC", Offset = "0x14A28AC", Length = "0x100")]
	[Token(Token = "0x6000724")]
	internal static SimpleType CreateSimpleType(StorageType typeCode, Type type) { }

	[Address(RVA = "0x14A214C", Offset = "0x14A214C", Length = "0x8")]
	[Token(Token = "0x600071D")]
	internal SimpleType get_BaseSimpleType() { }

	[Address(RVA = "0x14A2114", Offset = "0x14A2114", Length = "0x8")]
	[Token(Token = "0x6000716")]
	internal string get_BaseType() { }

	[Address(RVA = "0x14A2134", Offset = "0x14A2134", Length = "0x8")]
	[Token(Token = "0x600071A")]
	internal int get_Length() { }

	[Address(RVA = "0x14A213C", Offset = "0x14A213C", Length = "0x8")]
	[Token(Token = "0x600071B")]
	internal int get_MaxLength() { }

	[Address(RVA = "0x14A2124", Offset = "0x14A2124", Length = "0x8")]
	[Token(Token = "0x6000718")]
	internal string get_Name() { }

	[Address(RVA = "0x14A212C", Offset = "0x14A212C", Length = "0x8")]
	[Token(Token = "0x6000719")]
	internal string get_Namespace() { }

	[Address(RVA = "0x14A2154", Offset = "0x14A2154", Length = "0x70")]
	[Token(Token = "0x600071E")]
	public string get_SimpleTypeQualifiedName() { }

	[Address(RVA = "0x14A211C", Offset = "0x14A211C", Length = "0x8")]
	[Token(Token = "0x6000717")]
	internal XmlQualifiedName get_XmlBaseType() { }

	[Address(RVA = "0x14A29AC", Offset = "0x14A29AC", Length = "0xF4")]
	[Token(Token = "0x6000725")]
	internal string HasConflictingDefinition(SimpleType otherSimpleType) { }

	[Address(RVA = "0x14A1F68", Offset = "0x14A1F68", Length = "0x130")]
	[Token(Token = "0x6000715")]
	internal bool IsPlainString() { }

	[Address(RVA = "0x14A15C8", Offset = "0x14A15C8", Length = "0x84C")]
	[Token(Token = "0x6000714")]
	internal void LoadTypeValues(XmlSchemaSimpleType node) { }

	[Address(RVA = "0x14A21C4", Offset = "0x14A21C4", Length = "0x7C")]
	[Token(Token = "0x600071F")]
	internal string QualifiedName(string name) { }

	[Address(RVA = "0x14A2144", Offset = "0x14A2144", Length = "0x8")]
	[Token(Token = "0x600071C")]
	internal void set_MaxLength(int value) { }

	[Address(RVA = "0x14A1E14", Offset = "0x14A1E14", Length = "0x38")]
	[Token(Token = "0x6000713")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x14A2240", Offset = "0x14A2240", Length = "0x454")]
	[Token(Token = "0x6000720")]
	internal XmlNode ToNode(XmlDocument dc, Hashtable prefixes, bool inRemoting) { }

}

