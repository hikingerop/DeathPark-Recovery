namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000C3")]
public class JsonProperty
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002DD")]
	internal Nullable<Required> _required; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002DE")]
	internal bool _hasExplicitDefaultValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002DF")]
	private object _defaultValue; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002E0")]
	private bool _hasGeneratedDefaultValue; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002E1")]
	private string _propertyName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002E2")]
	internal bool _skipPropertyNameEscape; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002E3")]
	private Type _propertyType; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002E4")]
	private JsonContract <PropertyContract>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002E5")]
	private Type <DeclaringType>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002E6")]
	private Nullable<Int32> <Order>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002E7")]
	private string <UnderlyingName>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002E8")]
	private IValueProvider <ValueProvider>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40002E9")]
	private IAttributeProvider <AttributeProvider>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40002EA")]
	private JsonConverter <Converter>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40002EB")]
	private bool <Ignored>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x81")]
	[Token(Token = "0x40002EC")]
	private bool <Readable>k__BackingField; //Field offset: 0x81
	[CompilerGenerated]
	[FieldOffset(Offset = "0x82")]
	[Token(Token = "0x40002ED")]
	private bool <Writable>k__BackingField; //Field offset: 0x82
	[CompilerGenerated]
	[FieldOffset(Offset = "0x83")]
	[Token(Token = "0x40002EE")]
	private bool <HasMemberAttribute>k__BackingField; //Field offset: 0x83
	[CompilerGenerated]
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40002EF")]
	private Nullable<Boolean> <IsReference>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40002F0")]
	private Nullable<NullValueHandling> <NullValueHandling>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40002F1")]
	private Nullable<DefaultValueHandling> <DefaultValueHandling>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40002F2")]
	private Nullable<ReferenceLoopHandling> <ReferenceLoopHandling>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40002F3")]
	private Nullable<ObjectCreationHandling> <ObjectCreationHandling>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40002F4")]
	private Nullable<TypeNameHandling> <TypeNameHandling>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002F5")]
	private Predicate<Object> <ShouldSerialize>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002F6")]
	private Predicate<Object> <ShouldDeserialize>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002F7")]
	private Predicate<Object> <GetIsSpecified>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	[Token(Token = "0x40002F8")]
	private Action<Object, Object> <SetIsSpecified>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40002F9")]
	private JsonConverter <ItemConverter>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40002FA")]
	private Nullable<Boolean> <ItemIsReference>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x40002FB")]
	private Nullable<TypeNameHandling> <ItemTypeNameHandling>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x40002FC")]
	private Nullable<ReferenceLoopHandling> <ItemReferenceLoopHandling>k__BackingField; //Field offset: 0xE4

	[Token(Token = "0x170000DA")]
	public IAttributeProvider AttributeProvider
	{
		[Address(RVA = "0x1359960", Offset = "0x1359960", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004F7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000DC")]
	public JsonConverter Converter
	{
		[Address(RVA = "0x13599C4", Offset = "0x13599C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004FA")]
		 get { } //Length: 8
		[Address(RVA = "0x13599CC", Offset = "0x13599CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004FB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000D6")]
	public Type DeclaringType
	{
		[Address(RVA = "0x1359920", Offset = "0x1359920", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004EF")]
		 get { } //Length: 8
		[Address(RVA = "0x1359928", Offset = "0x1359928", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004F0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E1")]
	public object DefaultValue
	{
		[Address(RVA = "0x1359A14", Offset = "0x1359A14", Length = "0x18")]
		[Token(Token = "0x6000504")]
		 get { } //Length: 24
		[Address(RVA = "0x1359A2C", Offset = "0x1359A2C", Length = "0x10")]
		[Token(Token = "0x6000505")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170000E5")]
	public Nullable<DefaultValueHandling> DefaultValueHandling
	{
		[Address(RVA = "0x1359B14", Offset = "0x1359B14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600050C")]
		 get { } //Length: 8
		[Address(RVA = "0x1359B1C", Offset = "0x1359B1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600050D")]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000EB")]
	public Predicate<Object> GetIsSpecified
	{
		[Address(RVA = "0x1359B6C", Offset = "0x1359B6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000517")]
		 get { } //Length: 8
		[Address(RVA = "0x1359B74", Offset = "0x1359B74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000518")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E0")]
	public bool HasMemberAttribute
	{
		[Address(RVA = "0x1359A04", Offset = "0x1359A04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000502")]
		 get { } //Length: 8
		[Address(RVA = "0x1359A0C", Offset = "0x1359A0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000503")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000DD")]
	public bool Ignored
	{
		[Address(RVA = "0x13599D4", Offset = "0x13599D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004FC")]
		 get { } //Length: 8
		[Address(RVA = "0x13599DC", Offset = "0x13599DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004FD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E3")]
	public Nullable<Boolean> IsReference
	{
		[Address(RVA = "0x1359AF4", Offset = "0x1359AF4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000508")]
		 get { } //Length: 8
		[Address(RVA = "0x1359AFC", Offset = "0x1359AFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000509")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000ED")]
	public JsonConverter ItemConverter
	{
		[Address(RVA = "0x1359BB0", Offset = "0x1359BB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600051C")]
		 get { } //Length: 8
		[Address(RVA = "0x1359BB8", Offset = "0x1359BB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600051D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000EE")]
	public Nullable<Boolean> ItemIsReference
	{
		[Address(RVA = "0x1359BC0", Offset = "0x1359BC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600051E")]
		 get { } //Length: 8
		[Address(RVA = "0x1359BC8", Offset = "0x1359BC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600051F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000F0")]
	public Nullable<ReferenceLoopHandling> ItemReferenceLoopHandling
	{
		[Address(RVA = "0x1359BE0", Offset = "0x1359BE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000522")]
		 get { } //Length: 8
		[Address(RVA = "0x1359BE8", Offset = "0x1359BE8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000523")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000EF")]
	public Nullable<TypeNameHandling> ItemTypeNameHandling
	{
		[Address(RVA = "0x1359BD0", Offset = "0x1359BD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000520")]
		 get { } //Length: 8
		[Address(RVA = "0x1359BD8", Offset = "0x1359BD8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000521")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E4")]
	public Nullable<NullValueHandling> NullValueHandling
	{
		[Address(RVA = "0x1359B04", Offset = "0x1359B04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600050A")]
		 get { } //Length: 8
		[Address(RVA = "0x1359B0C", Offset = "0x1359B0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600050B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E7")]
	public Nullable<ObjectCreationHandling> ObjectCreationHandling
	{
		[Address(RVA = "0x1359B34", Offset = "0x1359B34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000510")]
		 get { } //Length: 8
		[Address(RVA = "0x1359B3C", Offset = "0x1359B3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000511")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000D7")]
	public Nullable<Int32> Order
	{
		[Address(RVA = "0x1359930", Offset = "0x1359930", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004F1")]
		 get { } //Length: 8
		[Address(RVA = "0x1359938", Offset = "0x1359938", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004F2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000D4")]
	internal JsonContract PropertyContract
	{
		[Address(RVA = "0x1359884", Offset = "0x1359884", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004EB")]
		internal get { } //Length: 8
		[Address(RVA = "0x135988C", Offset = "0x135988C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004EC")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000D5")]
	public string PropertyName
	{
		[Address(RVA = "0x1359894", Offset = "0x1359894", Length = "0x8")]
		[Token(Token = "0x60004ED")]
		 get { } //Length: 8
		[Address(RVA = "0x135989C", Offset = "0x135989C", Length = "0x84")]
		[Token(Token = "0x60004EE")]
		 set { } //Length: 132
	}

	[Token(Token = "0x170000DB")]
	public Type PropertyType
	{
		[Address(RVA = "0x1359968", Offset = "0x1359968", Length = "0x8")]
		[Token(Token = "0x60004F8")]
		 get { } //Length: 8
		[Address(RVA = "0x1359970", Offset = "0x1359970", Length = "0x54")]
		[Token(Token = "0x60004F9")]
		 set { } //Length: 84
	}

	[Token(Token = "0x170000DE")]
	public bool Readable
	{
		[Address(RVA = "0x13599E4", Offset = "0x13599E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004FE")]
		 get { } //Length: 8
		[Address(RVA = "0x13599EC", Offset = "0x13599EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004FF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E6")]
	public Nullable<ReferenceLoopHandling> ReferenceLoopHandling
	{
		[Address(RVA = "0x1359B24", Offset = "0x1359B24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600050E")]
		 get { } //Length: 8
		[Address(RVA = "0x1359B2C", Offset = "0x1359B2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600050F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E2")]
	public Required Required
	{
		[Address(RVA = "0x1359224", Offset = "0x1359224", Length = "0xC0")]
		[Token(Token = "0x6000507")]
		 get { } //Length: 192
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	[Token(Token = "0x170000EC")]
	public Action<Object, Object> SetIsSpecified
	{
		[Address(RVA = "0x1359B7C", Offset = "0x1359B7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000519")]
		 get { } //Length: 8
		[Address(RVA = "0x1359B84", Offset = "0x1359B84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600051A")]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000EA")]
	public Predicate<Object> ShouldDeserialize
	{
		[Address(RVA = "0x1359B64", Offset = "0x1359B64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000516")]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000E9")]
	public Predicate<Object> ShouldSerialize
	{
		[Address(RVA = "0x1359B54", Offset = "0x1359B54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000514")]
		 get { } //Length: 8
		[Address(RVA = "0x1359B5C", Offset = "0x1359B5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000515")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E8")]
	public Nullable<TypeNameHandling> TypeNameHandling
	{
		[Address(RVA = "0x1359B44", Offset = "0x1359B44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000512")]
		 get { } //Length: 8
		[Address(RVA = "0x1359B4C", Offset = "0x1359B4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000513")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000D8")]
	public string UnderlyingName
	{
		[Address(RVA = "0x1359940", Offset = "0x1359940", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004F3")]
		 get { } //Length: 8
		[Address(RVA = "0x1359948", Offset = "0x1359948", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004F4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000D9")]
	public IValueProvider ValueProvider
	{
		[Address(RVA = "0x1359950", Offset = "0x1359950", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004F5")]
		 get { } //Length: 8
		[Address(RVA = "0x1359958", Offset = "0x1359958", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004F6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000DF")]
	public bool Writable
	{
		[Address(RVA = "0x13599F4", Offset = "0x13599F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000500")]
		 get { } //Length: 8
		[Address(RVA = "0x13599FC", Offset = "0x13599FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000501")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1359C48", Offset = "0x1359C48", Length = "0x8")]
	[Token(Token = "0x6000525")]
	public JsonProperty() { }

	[Address(RVA = "0x13599C4", Offset = "0x13599C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004FA")]
	public JsonConverter get_Converter() { }

	[Address(RVA = "0x1359920", Offset = "0x1359920", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004EF")]
	public Type get_DeclaringType() { }

	[Address(RVA = "0x1359A14", Offset = "0x1359A14", Length = "0x18")]
	[Token(Token = "0x6000504")]
	public object get_DefaultValue() { }

	[Address(RVA = "0x1359B14", Offset = "0x1359B14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600050C")]
	public Nullable<DefaultValueHandling> get_DefaultValueHandling() { }

	[Address(RVA = "0x1359B6C", Offset = "0x1359B6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000517")]
	public Predicate<Object> get_GetIsSpecified() { }

	[Address(RVA = "0x1359A04", Offset = "0x1359A04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000502")]
	public bool get_HasMemberAttribute() { }

	[Address(RVA = "0x13599D4", Offset = "0x13599D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004FC")]
	public bool get_Ignored() { }

	[Address(RVA = "0x1359AF4", Offset = "0x1359AF4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000508")]
	public Nullable<Boolean> get_IsReference() { }

	[Address(RVA = "0x1359BB0", Offset = "0x1359BB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600051C")]
	public JsonConverter get_ItemConverter() { }

	[Address(RVA = "0x1359BC0", Offset = "0x1359BC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600051E")]
	public Nullable<Boolean> get_ItemIsReference() { }

	[Address(RVA = "0x1359BE0", Offset = "0x1359BE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000522")]
	public Nullable<ReferenceLoopHandling> get_ItemReferenceLoopHandling() { }

	[Address(RVA = "0x1359BD0", Offset = "0x1359BD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000520")]
	public Nullable<TypeNameHandling> get_ItemTypeNameHandling() { }

	[Address(RVA = "0x1359B04", Offset = "0x1359B04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600050A")]
	public Nullable<NullValueHandling> get_NullValueHandling() { }

	[Address(RVA = "0x1359B34", Offset = "0x1359B34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000510")]
	public Nullable<ObjectCreationHandling> get_ObjectCreationHandling() { }

	[Address(RVA = "0x1359930", Offset = "0x1359930", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004F1")]
	public Nullable<Int32> get_Order() { }

	[Address(RVA = "0x1359884", Offset = "0x1359884", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004EB")]
	internal JsonContract get_PropertyContract() { }

	[Address(RVA = "0x1359894", Offset = "0x1359894", Length = "0x8")]
	[Token(Token = "0x60004ED")]
	public string get_PropertyName() { }

	[Address(RVA = "0x1359968", Offset = "0x1359968", Length = "0x8")]
	[Token(Token = "0x60004F8")]
	public Type get_PropertyType() { }

	[Address(RVA = "0x13599E4", Offset = "0x13599E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004FE")]
	public bool get_Readable() { }

	[Address(RVA = "0x1359B24", Offset = "0x1359B24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600050E")]
	public Nullable<ReferenceLoopHandling> get_ReferenceLoopHandling() { }

	[Address(RVA = "0x1359224", Offset = "0x1359224", Length = "0xC0")]
	[Token(Token = "0x6000507")]
	public Required get_Required() { }

	[Address(RVA = "0x1359B7C", Offset = "0x1359B7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000519")]
	public Action<Object, Object> get_SetIsSpecified() { }

	[Address(RVA = "0x1359B64", Offset = "0x1359B64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000516")]
	public Predicate<Object> get_ShouldDeserialize() { }

	[Address(RVA = "0x1359B54", Offset = "0x1359B54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000514")]
	public Predicate<Object> get_ShouldSerialize() { }

	[Address(RVA = "0x1359B44", Offset = "0x1359B44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000512")]
	public Nullable<TypeNameHandling> get_TypeNameHandling() { }

	[Address(RVA = "0x1359940", Offset = "0x1359940", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004F3")]
	public string get_UnderlyingName() { }

	[Address(RVA = "0x1359950", Offset = "0x1359950", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004F5")]
	public IValueProvider get_ValueProvider() { }

	[Address(RVA = "0x13599F4", Offset = "0x13599F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000500")]
	public bool get_Writable() { }

	[Address(RVA = "0x1359A3C", Offset = "0x1359A3C", Length = "0xB8")]
	[Token(Token = "0x6000506")]
	internal object GetResolvedDefaultValue() { }

	[Address(RVA = "0x1359960", Offset = "0x1359960", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004F7")]
	public void set_AttributeProvider(IAttributeProvider value) { }

	[Address(RVA = "0x13599CC", Offset = "0x13599CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004FB")]
	public void set_Converter(JsonConverter value) { }

	[Address(RVA = "0x1359928", Offset = "0x1359928", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004F0")]
	public void set_DeclaringType(Type value) { }

	[Address(RVA = "0x1359A2C", Offset = "0x1359A2C", Length = "0x10")]
	[Token(Token = "0x6000505")]
	public void set_DefaultValue(object value) { }

	[Address(RVA = "0x1359B1C", Offset = "0x1359B1C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600050D")]
	public void set_DefaultValueHandling(Nullable<DefaultValueHandling> value) { }

	[Address(RVA = "0x1359B74", Offset = "0x1359B74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000518")]
	public void set_GetIsSpecified(Predicate<Object> value) { }

	[Address(RVA = "0x1359A0C", Offset = "0x1359A0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000503")]
	public void set_HasMemberAttribute(bool value) { }

	[Address(RVA = "0x13599DC", Offset = "0x13599DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004FD")]
	public void set_Ignored(bool value) { }

	[Address(RVA = "0x1359AFC", Offset = "0x1359AFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000509")]
	public void set_IsReference(Nullable<Boolean> value) { }

	[Address(RVA = "0x1359BB8", Offset = "0x1359BB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600051D")]
	public void set_ItemConverter(JsonConverter value) { }

	[Address(RVA = "0x1359BC8", Offset = "0x1359BC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600051F")]
	public void set_ItemIsReference(Nullable<Boolean> value) { }

	[Address(RVA = "0x1359BE8", Offset = "0x1359BE8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000523")]
	public void set_ItemReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	[Address(RVA = "0x1359BD8", Offset = "0x1359BD8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000521")]
	public void set_ItemTypeNameHandling(Nullable<TypeNameHandling> value) { }

	[Address(RVA = "0x1359B0C", Offset = "0x1359B0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600050B")]
	public void set_NullValueHandling(Nullable<NullValueHandling> value) { }

	[Address(RVA = "0x1359B3C", Offset = "0x1359B3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000511")]
	public void set_ObjectCreationHandling(Nullable<ObjectCreationHandling> value) { }

	[Address(RVA = "0x1359938", Offset = "0x1359938", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004F2")]
	public void set_Order(Nullable<Int32> value) { }

	[Address(RVA = "0x135988C", Offset = "0x135988C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004EC")]
	internal void set_PropertyContract(JsonContract value) { }

	[Address(RVA = "0x135989C", Offset = "0x135989C", Length = "0x84")]
	[Token(Token = "0x60004EE")]
	public void set_PropertyName(string value) { }

	[Address(RVA = "0x1359970", Offset = "0x1359970", Length = "0x54")]
	[Token(Token = "0x60004F9")]
	public void set_PropertyType(Type value) { }

	[Address(RVA = "0x13599EC", Offset = "0x13599EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004FF")]
	public void set_Readable(bool value) { }

	[Address(RVA = "0x1359B2C", Offset = "0x1359B2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600050F")]
	public void set_ReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	[Address(RVA = "0x1359B84", Offset = "0x1359B84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600051A")]
	public void set_SetIsSpecified(Action<Object, Object> value) { }

	[Address(RVA = "0x1359B5C", Offset = "0x1359B5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000515")]
	public void set_ShouldSerialize(Predicate<Object> value) { }

	[Address(RVA = "0x1359B4C", Offset = "0x1359B4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000513")]
	public void set_TypeNameHandling(Nullable<TypeNameHandling> value) { }

	[Address(RVA = "0x1359948", Offset = "0x1359948", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004F4")]
	public void set_UnderlyingName(string value) { }

	[Address(RVA = "0x1359958", Offset = "0x1359958", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004F6")]
	public void set_ValueProvider(IValueProvider value) { }

	[Address(RVA = "0x13599FC", Offset = "0x13599FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000501")]
	public void set_Writable(bool value) { }

	[Address(RVA = "0x1359B8C", Offset = "0x1359B8C", Length = "0x24")]
	[NullableContext(1)]
	[Token(Token = "0x600051B")]
	public virtual string ToString() { }

	[Address(RVA = "0x1359BF0", Offset = "0x1359BF0", Length = "0x58")]
	[NullableContext(1)]
	[Token(Token = "0x6000524")]
	internal void WritePropertyName(JsonWriter writer) { }

}

