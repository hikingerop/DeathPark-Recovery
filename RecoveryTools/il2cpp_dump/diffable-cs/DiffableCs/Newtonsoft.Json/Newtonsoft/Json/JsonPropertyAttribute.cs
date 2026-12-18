namespace Newtonsoft.Json;

[AttributeUsage(2432, AllowMultiple = False)]
[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000023")]
public sealed class JsonPropertyAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004C")]
	internal Nullable<NullValueHandling> _nullValueHandling; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004D")]
	internal Nullable<DefaultValueHandling> _defaultValueHandling; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400004E")]
	internal Nullable<ReferenceLoopHandling> _referenceLoopHandling; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400004F")]
	internal Nullable<ObjectCreationHandling> _objectCreationHandling; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000050")]
	internal Nullable<TypeNameHandling> _typeNameHandling; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000051")]
	internal Nullable<Boolean> _isReference; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000052")]
	internal Nullable<Int32> _order; //Field offset: 0x3C
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000053")]
	internal Nullable<Required> _required; //Field offset: 0x44
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000054")]
	internal Nullable<Boolean> _itemIsReference; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000055")]
	internal Nullable<ReferenceLoopHandling> _itemReferenceLoopHandling; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000056")]
	internal Nullable<TypeNameHandling> _itemTypeNameHandling; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000057")]
	private Type <ItemConverterType>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000058")]
	private Object[] <ItemConverterParameters>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000059")]
	private Type <NamingStrategyType>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400005A")]
	private Object[] <NamingStrategyParameters>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400005B")]
	private string <PropertyName>k__BackingField; //Field offset: 0x80

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x17000011")]
	public Object[] ItemConverterParameters
	{
		[Address(RVA = "0x131D4C0", Offset = "0x131D4C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000043")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public Type ItemConverterType
	{
		[Address(RVA = "0x131D4B8", Offset = "0x131D4B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000042")]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x17000013")]
	public Object[] NamingStrategyParameters
	{
		[Address(RVA = "0x131D4D0", Offset = "0x131D4D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000045")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public Type NamingStrategyType
	{
		[Address(RVA = "0x131D4C8", Offset = "0x131D4C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000044")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public string PropertyName
	{
		[Address(RVA = "0x131D4D8", Offset = "0x131D4D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000046")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x131D4C0", Offset = "0x131D4C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000043")]
	public Object[] get_ItemConverterParameters() { }

	[Address(RVA = "0x131D4B8", Offset = "0x131D4B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000042")]
	public Type get_ItemConverterType() { }

	[Address(RVA = "0x131D4D0", Offset = "0x131D4D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000045")]
	public Object[] get_NamingStrategyParameters() { }

	[Address(RVA = "0x131D4C8", Offset = "0x131D4C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000044")]
	public Type get_NamingStrategyType() { }

	[Address(RVA = "0x131D4D8", Offset = "0x131D4D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000046")]
	public string get_PropertyName() { }

}

