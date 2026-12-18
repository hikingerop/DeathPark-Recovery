namespace System.Xml.Schema;

[Token(Token = "0x20001D8")]
internal abstract class SchemaDeclBase
{
	[Token(Token = "0x20001D9")]
	public enum Use
	{
		Default = 0,
		Required = 1,
		Implied = 2,
		Fixed = 3,
		RequiredFixed = 4,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008DD")]
	protected XmlQualifiedName name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008DE")]
	protected string prefix; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008DF")]
	protected bool isDeclaredInExternal; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40008E0")]
	protected Use presence; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008E1")]
	protected XmlSchemaType schemaType; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008E2")]
	protected XmlSchemaDatatype datatype; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008E3")]
	protected string defaultValueRaw; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008E4")]
	protected object defaultValueTyped; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40008E5")]
	protected long maxLength; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40008E6")]
	protected long minLength; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40008E7")]
	protected List<String> values; //Field offset: 0x58

	[Token(Token = "0x170004F5")]
	internal XmlSchemaDatatype Datatype
	{
		[Address(RVA = "0x158DD90", Offset = "0x158DD90", Length = "0x8")]
		[Token(Token = "0x600128F")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DD98", Offset = "0x158DD98", Length = "0x8")]
		[Token(Token = "0x6001290")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F7")]
	internal string DefaultValueRaw
	{
		[Address(RVA = "0x158DE50", Offset = "0x158DE50", Length = "0x24")]
		[Token(Token = "0x6001294")]
		internal get { } //Length: 36
		[Address(RVA = "0x158DE74", Offset = "0x158DE74", Length = "0x8")]
		[Token(Token = "0x6001295")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F8")]
	internal object DefaultValueTyped
	{
		[Address(RVA = "0x158DE7C", Offset = "0x158DE7C", Length = "0x8")]
		[Token(Token = "0x6001296")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DE84", Offset = "0x158DE84", Length = "0x8")]
		[Token(Token = "0x6001297")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F0")]
	internal bool IsDeclaredInExternal
	{
		[Address(RVA = "0x158DD40", Offset = "0x158DD40", Length = "0x8")]
		[Token(Token = "0x6001285")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DD48", Offset = "0x158DD48", Length = "0x8")]
		[Token(Token = "0x6001286")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F2")]
	internal long MaxLength
	{
		[Address(RVA = "0x158DD60", Offset = "0x158DD60", Length = "0x8")]
		[Token(Token = "0x6001289")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DD68", Offset = "0x158DD68", Length = "0x8")]
		[Token(Token = "0x600128A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F3")]
	internal long MinLength
	{
		[Address(RVA = "0x158DD70", Offset = "0x158DD70", Length = "0x8")]
		[Token(Token = "0x600128B")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DD78", Offset = "0x158DD78", Length = "0x8")]
		[Token(Token = "0x600128C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004EE")]
	internal XmlQualifiedName Name
	{
		[Address(RVA = "0x158DD04", Offset = "0x158DD04", Length = "0x8")]
		[Token(Token = "0x6001281")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DD0C", Offset = "0x158DD0C", Length = "0x8")]
		[Token(Token = "0x6001282")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004EF")]
	internal string Prefix
	{
		[Address(RVA = "0x158DD14", Offset = "0x158DD14", Length = "0x24")]
		[Token(Token = "0x6001283")]
		internal get { } //Length: 36
		[Address(RVA = "0x158DD38", Offset = "0x158DD38", Length = "0x8")]
		[Token(Token = "0x6001284")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F1")]
	internal Use Presence
	{
		[Address(RVA = "0x158DD50", Offset = "0x158DD50", Length = "0x8")]
		[Token(Token = "0x6001287")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DD58", Offset = "0x158DD58", Length = "0x8")]
		[Token(Token = "0x6001288")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F4")]
	internal XmlSchemaType SchemaType
	{
		[Address(RVA = "0x158DD80", Offset = "0x158DD80", Length = "0x8")]
		[Token(Token = "0x600128D")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DD88", Offset = "0x158DD88", Length = "0x8")]
		[Token(Token = "0x600128E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F6")]
	internal List<String> Values
	{
		[Address(RVA = "0x158DE40", Offset = "0x158DE40", Length = "0x8")]
		[Token(Token = "0x6001292")]
		internal get { } //Length: 8
		[Address(RVA = "0x158DE48", Offset = "0x158DE48", Length = "0x8")]
		[Token(Token = "0x6001293")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x158DC14", Offset = "0x158DC14", Length = "0x88")]
	[Token(Token = "0x600127F")]
	protected SchemaDeclBase(XmlQualifiedName name, string prefix) { }

	[Address(RVA = "0x158DC9C", Offset = "0x158DC9C", Length = "0x68")]
	[Token(Token = "0x6001280")]
	protected SchemaDeclBase() { }

	[Address(RVA = "0x158DDA0", Offset = "0x158DDA0", Length = "0xA0")]
	[Token(Token = "0x6001291")]
	internal void AddValue(string value) { }

	[Address(RVA = "0x158DE8C", Offset = "0x158DE8C", Length = "0xB8")]
	[Token(Token = "0x6001298")]
	internal bool CheckEnumeration(object pVal) { }

	[Address(RVA = "0x158DF44", Offset = "0x158DF44", Length = "0x48")]
	[Token(Token = "0x6001299")]
	internal bool CheckValue(object pVal) { }

	[Address(RVA = "0x158DD90", Offset = "0x158DD90", Length = "0x8")]
	[Token(Token = "0x600128F")]
	internal XmlSchemaDatatype get_Datatype() { }

	[Address(RVA = "0x158DE50", Offset = "0x158DE50", Length = "0x24")]
	[Token(Token = "0x6001294")]
	internal string get_DefaultValueRaw() { }

	[Address(RVA = "0x158DE7C", Offset = "0x158DE7C", Length = "0x8")]
	[Token(Token = "0x6001296")]
	internal object get_DefaultValueTyped() { }

	[Address(RVA = "0x158DD40", Offset = "0x158DD40", Length = "0x8")]
	[Token(Token = "0x6001285")]
	internal bool get_IsDeclaredInExternal() { }

	[Address(RVA = "0x158DD60", Offset = "0x158DD60", Length = "0x8")]
	[Token(Token = "0x6001289")]
	internal long get_MaxLength() { }

	[Address(RVA = "0x158DD70", Offset = "0x158DD70", Length = "0x8")]
	[Token(Token = "0x600128B")]
	internal long get_MinLength() { }

	[Address(RVA = "0x158DD04", Offset = "0x158DD04", Length = "0x8")]
	[Token(Token = "0x6001281")]
	internal XmlQualifiedName get_Name() { }

	[Address(RVA = "0x158DD14", Offset = "0x158DD14", Length = "0x24")]
	[Token(Token = "0x6001283")]
	internal string get_Prefix() { }

	[Address(RVA = "0x158DD50", Offset = "0x158DD50", Length = "0x8")]
	[Token(Token = "0x6001287")]
	internal Use get_Presence() { }

	[Address(RVA = "0x158DD80", Offset = "0x158DD80", Length = "0x8")]
	[Token(Token = "0x600128D")]
	internal XmlSchemaType get_SchemaType() { }

	[Address(RVA = "0x158DE40", Offset = "0x158DE40", Length = "0x8")]
	[Token(Token = "0x6001292")]
	internal List<String> get_Values() { }

	[Address(RVA = "0x158DD98", Offset = "0x158DD98", Length = "0x8")]
	[Token(Token = "0x6001290")]
	internal void set_Datatype(XmlSchemaDatatype value) { }

	[Address(RVA = "0x158DE74", Offset = "0x158DE74", Length = "0x8")]
	[Token(Token = "0x6001295")]
	internal void set_DefaultValueRaw(string value) { }

	[Address(RVA = "0x158DE84", Offset = "0x158DE84", Length = "0x8")]
	[Token(Token = "0x6001297")]
	internal void set_DefaultValueTyped(object value) { }

	[Address(RVA = "0x158DD48", Offset = "0x158DD48", Length = "0x8")]
	[Token(Token = "0x6001286")]
	internal void set_IsDeclaredInExternal(bool value) { }

	[Address(RVA = "0x158DD68", Offset = "0x158DD68", Length = "0x8")]
	[Token(Token = "0x600128A")]
	internal void set_MaxLength(long value) { }

	[Address(RVA = "0x158DD78", Offset = "0x158DD78", Length = "0x8")]
	[Token(Token = "0x600128C")]
	internal void set_MinLength(long value) { }

	[Address(RVA = "0x158DD0C", Offset = "0x158DD0C", Length = "0x8")]
	[Token(Token = "0x6001282")]
	internal void set_Name(XmlQualifiedName value) { }

	[Address(RVA = "0x158DD38", Offset = "0x158DD38", Length = "0x8")]
	[Token(Token = "0x6001284")]
	internal void set_Prefix(string value) { }

	[Address(RVA = "0x158DD58", Offset = "0x158DD58", Length = "0x8")]
	[Token(Token = "0x6001288")]
	internal void set_Presence(Use value) { }

	[Address(RVA = "0x158DD88", Offset = "0x158DD88", Length = "0x8")]
	[Token(Token = "0x600128E")]
	internal void set_SchemaType(XmlSchemaType value) { }

	[Address(RVA = "0x158DE48", Offset = "0x158DE48", Length = "0x8")]
	[Token(Token = "0x6001293")]
	internal void set_Values(List<String> value) { }

}

