namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000B2")]
public class JsonArrayContract : JsonContainerContract
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000284")]
	private readonly Type <CollectionItemType>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000285")]
	private readonly bool <IsMultidimensionalArray>k__BackingField; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000286")]
	private readonly Type _genericCollectionDefinitionType; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000287")]
	private Type _genericWrapperType; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000288")]
	private ObjectConstructor<Object> _genericWrapperCreator; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000289")]
	private Func<Object> _genericTemporaryCollectionCreator; //Field offset: 0xE8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x400028A")]
	private readonly bool <IsArray>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF1")]
	[Token(Token = "0x400028B")]
	private readonly bool <ShouldCreateWrapper>k__BackingField; //Field offset: 0xF1
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF2")]
	[Token(Token = "0x400028C")]
	private bool <CanDeserialize>k__BackingField; //Field offset: 0xF2
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x400028D")]
	private readonly ConstructorInfo _parameterizedConstructor; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400028E")]
	private ObjectConstructor<Object> _parameterizedCreator; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400028F")]
	private ObjectConstructor<Object> _overrideCreator; //Field offset: 0x108
	[CompilerGenerated]
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000290")]
	private bool <HasParameterizedCreator>k__BackingField; //Field offset: 0x110

	[Token(Token = "0x170000A3")]
	internal bool CanDeserialize
	{
		[Address(RVA = "0x1354100", Offset = "0x1354100", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600046D")]
		internal get { } //Length: 8
		[Address(RVA = "0x1354108", Offset = "0x1354108", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600046E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700009F")]
	public Type CollectionItemType
	{
		[Address(RVA = "0x13540E0", Offset = "0x13540E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000469")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000A6")]
	public bool HasParameterizedCreator
	{
		[Address(RVA = "0x13541E8", Offset = "0x13541E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000472")]
		 get { } //Length: 8
		[Address(RVA = "0x13541F0", Offset = "0x13541F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000473")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000A7")]
	internal bool HasParameterizedCreatorInternal
	{
		[Address(RVA = "0x13541F8", Offset = "0x13541F8", Length = "0x80")]
		[Token(Token = "0x6000474")]
		internal get { } //Length: 128
	}

	[Token(Token = "0x170000A1")]
	internal bool IsArray
	{
		[Address(RVA = "0x13540F0", Offset = "0x13540F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600046B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000A0")]
	public bool IsMultidimensionalArray
	{
		[Address(RVA = "0x13540E8", Offset = "0x13540E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600046A")]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000A5")]
	public ObjectConstructor<Object> OverrideCreator
	{
		[Address(RVA = "0x13541D0", Offset = "0x13541D0", Length = "0x8")]
		[Token(Token = "0x6000470")]
		 get { } //Length: 8
		[Address(RVA = "0x13541D8", Offset = "0x13541D8", Length = "0x10")]
		[Token(Token = "0x6000471")]
		 set { } //Length: 16
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000A4")]
	internal ObjectConstructor<Object> ParameterizedCreator
	{
		[Address(RVA = "0x1354110", Offset = "0x1354110", Length = "0xC0")]
		[Token(Token = "0x600046F")]
		internal get { } //Length: 192
	}

	[Token(Token = "0x170000A2")]
	internal bool ShouldCreateWrapper
	{
		[Address(RVA = "0x13540F8", Offset = "0x13540F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600046C")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1354278", Offset = "0x1354278", Length = "0xD3C")]
	[NullableContext(1)]
	[Token(Token = "0x6000475")]
	public JsonArrayContract(Type underlyingType) { }

	[Address(RVA = "0x1355624", Offset = "0x1355624", Length = "0x234")]
	[NullableContext(1)]
	[Token(Token = "0x6000477")]
	internal IList CreateTemporaryCollection() { }

	[Address(RVA = "0x1355268", Offset = "0x1355268", Length = "0x3BC")]
	[NullableContext(1)]
	[Token(Token = "0x6000476")]
	internal IWrappedCollection CreateWrapper(object list) { }

	[Address(RVA = "0x1354100", Offset = "0x1354100", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600046D")]
	internal bool get_CanDeserialize() { }

	[Address(RVA = "0x13540E0", Offset = "0x13540E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000469")]
	public Type get_CollectionItemType() { }

	[Address(RVA = "0x13541E8", Offset = "0x13541E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000472")]
	public bool get_HasParameterizedCreator() { }

	[Address(RVA = "0x13541F8", Offset = "0x13541F8", Length = "0x80")]
	[Token(Token = "0x6000474")]
	internal bool get_HasParameterizedCreatorInternal() { }

	[Address(RVA = "0x13540F0", Offset = "0x13540F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600046B")]
	internal bool get_IsArray() { }

	[Address(RVA = "0x13540E8", Offset = "0x13540E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600046A")]
	public bool get_IsMultidimensionalArray() { }

	[Address(RVA = "0x13541D0", Offset = "0x13541D0", Length = "0x8")]
	[Token(Token = "0x6000470")]
	public ObjectConstructor<Object> get_OverrideCreator() { }

	[Address(RVA = "0x1354110", Offset = "0x1354110", Length = "0xC0")]
	[Token(Token = "0x600046F")]
	internal ObjectConstructor<Object> get_ParameterizedCreator() { }

	[Address(RVA = "0x13540F8", Offset = "0x13540F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600046C")]
	internal bool get_ShouldCreateWrapper() { }

	[Address(RVA = "0x1354108", Offset = "0x1354108", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600046E")]
	private void set_CanDeserialize(bool value) { }

	[Address(RVA = "0x13541F0", Offset = "0x13541F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000473")]
	public void set_HasParameterizedCreator(bool value) { }

	[Address(RVA = "0x13541D8", Offset = "0x13541D8", Length = "0x10")]
	[Token(Token = "0x6000471")]
	public void set_OverrideCreator(ObjectConstructor<Object> value) { }

	[Address(RVA = "0x135515C", Offset = "0x135515C", Length = "0x10C")]
	[NullableContext(1)]
	[Token(Token = "0x6000478")]
	private void StoreFSharpListCreatorIfNecessary(Type underlyingType) { }

}

