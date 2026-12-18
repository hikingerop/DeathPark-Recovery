namespace System.Xml.Serialization;

[Token(Token = "0x2000101")]
internal class TypeData
{
	[Token(Token = "0x4000600")]
	private static String[] keywords; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005F4")]
	private Type type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005F5")]
	private string elementName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005F6")]
	private SchemaTypes sType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005F7")]
	private Type listItemType; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005F8")]
	private string typeName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005F9")]
	private string fullTypeName; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005FA")]
	private TypeData listItemTypeData; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005FB")]
	private TypeData mappedType; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40005FC")]
	private XmlSchemaPatternFacet facet; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40005FD")]
	private MethodInfo typeConvertor; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40005FE")]
	private bool hasPublicConstructor; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x40005FF")]
	private bool nullableOverride; //Field offset: 0x61

	[Token(Token = "0x17000306")]
	public string FullTypeName
	{
		[Address(RVA = "0x1662278", Offset = "0x1662278", Length = "0x8")]
		[Token(Token = "0x6000C0E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700030F")]
	public bool HasPublicConstructor
	{
		[Address(RVA = "0x1662F08", Offset = "0x1662F08", Length = "0x8")]
		[Token(Token = "0x6000C18")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000309")]
	public bool IsComplexType
	{
		[Address(RVA = "0x1662288", Offset = "0x1662288", Length = "0x28")]
		[Token(Token = "0x6000C11")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000308")]
	public bool IsListType
	{
		[Address(RVA = "0x1661768", Offset = "0x1661768", Length = "0x10")]
		[Token(Token = "0x6000C10")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700030B")]
	public bool IsNullable
	{
		[Address(RVA = "0x1662334", Offset = "0x1662334", Length = "0x108")]
		[Token(Token = "0x6000C13")]
		 get { } //Length: 264
		[Address(RVA = "0x166243C", Offset = "0x166243C", Length = "0x8")]
		[Token(Token = "0x6000C14")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700030A")]
	public bool IsValueType
	{
		[Address(RVA = "0x16622C0", Offset = "0x16622C0", Length = "0x74")]
		[Token(Token = "0x6000C12")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700030E")]
	public bool IsXsdType
	{
		[Address(RVA = "0x16622B0", Offset = "0x16622B0", Length = "0x10")]
		[Token(Token = "0x6000C17")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700030D")]
	public Type ListItemType
	{
		[Address(RVA = "0x1662444", Offset = "0x1662444", Length = "0x6C4")]
		[Token(Token = "0x6000C16")]
		 get { } //Length: 1732
	}

	[Token(Token = "0x1700030C")]
	public TypeData ListItemTypeData
	{
		[Address(RVA = "0x1661F40", Offset = "0x1661F40", Length = "0xAC")]
		[Token(Token = "0x6000C15")]
		 get { } //Length: 172
	}

	[Token(Token = "0x17000307")]
	public SchemaTypes SchemaType
	{
		[Address(RVA = "0x1662280", Offset = "0x1662280", Length = "0x8")]
		[Token(Token = "0x6000C0F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000305")]
	public Type Type
	{
		[Address(RVA = "0x1662270", Offset = "0x1662270", Length = "0x8")]
		[Token(Token = "0x6000C0D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000303")]
	public string TypeName
	{
		[Address(RVA = "0x1662260", Offset = "0x1662260", Length = "0x8")]
		[Token(Token = "0x6000C0B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000304")]
	public string XmlType
	{
		[Address(RVA = "0x1662268", Offset = "0x1662268", Length = "0x8")]
		[Token(Token = "0x6000C0C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1662F10", Offset = "0x1662F10", Length = "0xBB4")]
	[Token(Token = "0x6000C1C")]
	private static TypeData() { }

	[Address(RVA = "0x1661BA4", Offset = "0x1661BA4", Length = "0xC")]
	[Token(Token = "0x6000C07")]
	public TypeData(Type type, string elementName, bool isPrimitive) { }

	[Address(RVA = "0x1661BB0", Offset = "0x1661BB0", Length = "0x390")]
	[Token(Token = "0x6000C08")]
	public TypeData(Type type, string elementName, bool isPrimitive, TypeData mappedType, XmlSchemaPatternFacet facet) { }

	[Address(RVA = "0x1662190", Offset = "0x1662190", Length = "0xD0")]
	[Token(Token = "0x6000C0A")]
	internal void ConvertForAssignment(ref object value) { }

	[Address(RVA = "0x1662DF4", Offset = "0x1662DF4", Length = "0x114")]
	[Token(Token = "0x6000C1A")]
	private static InvalidOperationException CreateMissingAddMethodException(Type type, string inheritFrom, Type argumentType) { }

	[Address(RVA = "0x1662278", Offset = "0x1662278", Length = "0x8")]
	[Token(Token = "0x6000C0E")]
	public string get_FullTypeName() { }

	[Address(RVA = "0x1662F08", Offset = "0x1662F08", Length = "0x8")]
	[Token(Token = "0x6000C18")]
	public bool get_HasPublicConstructor() { }

	[Address(RVA = "0x1662288", Offset = "0x1662288", Length = "0x28")]
	[Token(Token = "0x6000C11")]
	public bool get_IsComplexType() { }

	[Address(RVA = "0x1661768", Offset = "0x1661768", Length = "0x10")]
	[Token(Token = "0x6000C10")]
	public bool get_IsListType() { }

	[Address(RVA = "0x1662334", Offset = "0x1662334", Length = "0x108")]
	[Token(Token = "0x6000C13")]
	public bool get_IsNullable() { }

	[Address(RVA = "0x16622C0", Offset = "0x16622C0", Length = "0x74")]
	[Token(Token = "0x6000C12")]
	public bool get_IsValueType() { }

	[Address(RVA = "0x16622B0", Offset = "0x16622B0", Length = "0x10")]
	[Token(Token = "0x6000C17")]
	public bool get_IsXsdType() { }

	[Address(RVA = "0x1662444", Offset = "0x1662444", Length = "0x6C4")]
	[Token(Token = "0x6000C16")]
	public Type get_ListItemType() { }

	[Address(RVA = "0x1661F40", Offset = "0x1661F40", Length = "0xAC")]
	[Token(Token = "0x6000C15")]
	public TypeData get_ListItemTypeData() { }

	[Address(RVA = "0x1662280", Offset = "0x1662280", Length = "0x8")]
	[Token(Token = "0x6000C0F")]
	public SchemaTypes get_SchemaType() { }

	[Address(RVA = "0x1662270", Offset = "0x1662270", Length = "0x8")]
	[Token(Token = "0x6000C0D")]
	public Type get_Type() { }

	[Address(RVA = "0x1662260", Offset = "0x1662260", Length = "0x8")]
	[Token(Token = "0x6000C0B")]
	public string get_TypeName() { }

	[Address(RVA = "0x1662268", Offset = "0x1662268", Length = "0x8")]
	[Token(Token = "0x6000C0C")]
	public string get_XmlType() { }

	[Address(RVA = "0x1662B08", Offset = "0x1662B08", Length = "0x1E8")]
	[Token(Token = "0x6000C1B")]
	internal static Type GetGenericListItemType(Type type) { }

	[Address(RVA = "0x1662CF0", Offset = "0x1662CF0", Length = "0x104")]
	[Token(Token = "0x6000C19")]
	public static PropertyInfo GetIndexerProperty(Type collectionType) { }

	[Address(RVA = "0x16620F0", Offset = "0x16620F0", Length = "0xA0")]
	[Token(Token = "0x6000C09")]
	private void LookupTypeConvertor() { }

	[Address(RVA = "0x166243C", Offset = "0x166243C", Length = "0x8")]
	[Token(Token = "0x6000C14")]
	public void set_IsNullable(bool value) { }

}

