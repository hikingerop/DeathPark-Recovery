namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000BC")]
public class JsonDictionaryContract : JsonContainerContract
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x40002B8")]
	private Func<String, String> <DictionaryKeyResolver>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40002B9")]
	private readonly Type <DictionaryKeyType>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40002BA")]
	private readonly Type <DictionaryValueType>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40002BB")]
	private JsonContract <KeyContract>k__BackingField; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40002BC")]
	private readonly Type _genericCollectionDefinitionType; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40002BD")]
	private Type _genericWrapperType; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002BE")]
	private ObjectConstructor<Object> _genericWrapperCreator; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002BF")]
	private Func<Object> _genericTemporaryDictionaryCreator; //Field offset: 0xF8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40002C0")]
	private readonly bool <ShouldCreateWrapper>k__BackingField; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40002C1")]
	private readonly ConstructorInfo _parameterizedConstructor; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002C2")]
	private ObjectConstructor<Object> _overrideCreator; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002C3")]
	private ObjectConstructor<Object> _parameterizedCreator; //Field offset: 0x118
	[CompilerGenerated]
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x40002C4")]
	private bool <HasParameterizedCreator>k__BackingField; //Field offset: 0x120

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x170000BA")]
	public Func<String, String> DictionaryKeyResolver
	{
		[Address(RVA = "0x1356DF0", Offset = "0x1356DF0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004AB")]
		 get { } //Length: 8
		[Address(RVA = "0x1356DF8", Offset = "0x1356DF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004AC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000BB")]
	public Type DictionaryKeyType
	{
		[Address(RVA = "0x1356E00", Offset = "0x1356E00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004AD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000BC")]
	public Type DictionaryValueType
	{
		[Address(RVA = "0x1356E08", Offset = "0x1356E08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004AE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C1")]
	public bool HasParameterizedCreator
	{
		[Address(RVA = "0x1356EF8", Offset = "0x1356EF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004B5")]
		 get { } //Length: 8
		[Address(RVA = "0x1356F00", Offset = "0x1356F00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004B6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C2")]
	internal bool HasParameterizedCreatorInternal
	{
		[Address(RVA = "0x1356F08", Offset = "0x1356F08", Length = "0x80")]
		[Token(Token = "0x60004B7")]
		internal get { } //Length: 128
	}

	[Token(Token = "0x170000BD")]
	internal JsonContract KeyContract
	{
		[Address(RVA = "0x1356E10", Offset = "0x1356E10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004AF")]
		internal get { } //Length: 8
		[Address(RVA = "0x1356E18", Offset = "0x1356E18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004B0")]
		internal set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000C0")]
	public ObjectConstructor<Object> OverrideCreator
	{
		[Address(RVA = "0x1356EE8", Offset = "0x1356EE8", Length = "0x8")]
		[Token(Token = "0x60004B3")]
		 get { } //Length: 8
		[Address(RVA = "0x1356EF0", Offset = "0x1356EF0", Length = "0x8")]
		[Token(Token = "0x60004B4")]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000BF")]
	internal ObjectConstructor<Object> ParameterizedCreator
	{
		[Address(RVA = "0x1356E28", Offset = "0x1356E28", Length = "0xC0")]
		[Token(Token = "0x60004B2")]
		internal get { } //Length: 192
	}

	[Token(Token = "0x170000BE")]
	internal bool ShouldCreateWrapper
	{
		[Address(RVA = "0x1356E20", Offset = "0x1356E20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004B1")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1356F88", Offset = "0x1356F88", Length = "0x9AC")]
	[NullableContext(1)]
	[Token(Token = "0x60004B8")]
	public JsonDictionaryContract(Type underlyingType) { }

	[Address(RVA = "0x1357BB0", Offset = "0x1357BB0", Length = "0x260")]
	[NullableContext(1)]
	[Token(Token = "0x60004BA")]
	internal IDictionary CreateTemporaryDictionary() { }

	[Address(RVA = "0x1357934", Offset = "0x1357934", Length = "0x27C")]
	[NullableContext(1)]
	[Token(Token = "0x60004B9")]
	internal IWrappedDictionary CreateWrapper(object dictionary) { }

	[Address(RVA = "0x1356DF0", Offset = "0x1356DF0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004AB")]
	public Func<String, String> get_DictionaryKeyResolver() { }

	[Address(RVA = "0x1356E00", Offset = "0x1356E00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004AD")]
	public Type get_DictionaryKeyType() { }

	[Address(RVA = "0x1356E08", Offset = "0x1356E08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004AE")]
	public Type get_DictionaryValueType() { }

	[Address(RVA = "0x1356EF8", Offset = "0x1356EF8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004B5")]
	public bool get_HasParameterizedCreator() { }

	[Address(RVA = "0x1356F08", Offset = "0x1356F08", Length = "0x80")]
	[Token(Token = "0x60004B7")]
	internal bool get_HasParameterizedCreatorInternal() { }

	[Address(RVA = "0x1356E10", Offset = "0x1356E10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004AF")]
	internal JsonContract get_KeyContract() { }

	[Address(RVA = "0x1356EE8", Offset = "0x1356EE8", Length = "0x8")]
	[Token(Token = "0x60004B3")]
	public ObjectConstructor<Object> get_OverrideCreator() { }

	[Address(RVA = "0x1356E28", Offset = "0x1356E28", Length = "0xC0")]
	[Token(Token = "0x60004B2")]
	internal ObjectConstructor<Object> get_ParameterizedCreator() { }

	[Address(RVA = "0x1356E20", Offset = "0x1356E20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004B1")]
	internal bool get_ShouldCreateWrapper() { }

	[Address(RVA = "0x1356DF8", Offset = "0x1356DF8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004AC")]
	public void set_DictionaryKeyResolver(Func<String, String> value) { }

	[Address(RVA = "0x1356F00", Offset = "0x1356F00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004B6")]
	public void set_HasParameterizedCreator(bool value) { }

	[Address(RVA = "0x1356E18", Offset = "0x1356E18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004B0")]
	internal void set_KeyContract(JsonContract value) { }

	[Address(RVA = "0x1356EF0", Offset = "0x1356EF0", Length = "0x8")]
	[Token(Token = "0x60004B4")]
	public void set_OverrideCreator(ObjectConstructor<Object> value) { }

}

