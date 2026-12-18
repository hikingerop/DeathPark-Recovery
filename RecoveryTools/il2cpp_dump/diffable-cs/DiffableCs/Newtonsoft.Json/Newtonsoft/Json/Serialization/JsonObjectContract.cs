namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000C1")]
public class JsonObjectContract : JsonContainerContract
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40002CD")]
	private MemberSerialization <MemberSerialization>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40002CE")]
	private Nullable<MissingMemberHandling> <MissingMemberHandling>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40002CF")]
	private Nullable<Required> <ItemRequired>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40002D0")]
	private Nullable<NullValueHandling> <ItemNullValueHandling>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD8")]
	[Nullable(1)]
	[Token(Token = "0x40002D1")]
	private readonly JsonPropertyCollection <Properties>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40002D2")]
	private ExtensionDataSetter <ExtensionDataSetter>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40002D3")]
	private ExtensionDataGetter <ExtensionDataGetter>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x40002D4")]
	private Func<String, String> <ExtensionDataNameResolver>k__BackingField; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40002D5")]
	internal bool ExtensionDataIsJToken; //Field offset: 0xF8
	[FieldOffset(Offset = "0xF9")]
	[Token(Token = "0x40002D6")]
	private Nullable<Boolean> _hasRequiredOrDefaultValueProperties; //Field offset: 0xF9
	[FieldOffset(Offset = "0x100")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002D7")]
	private ObjectConstructor<Object> _overrideCreator; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002D8")]
	private ObjectConstructor<Object> _parameterizedCreator; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40002D9")]
	private JsonPropertyCollection _creatorParameters; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40002DA")]
	private Type _extensionDataValueType; //Field offset: 0x118

	[Nullable(1)]
	[Token(Token = "0x170000CB")]
	public JsonPropertyCollection CreatorParameters
	{
		[Address(RVA = "0x1358AD0", Offset = "0x1358AD0", Length = "0x68")]
		[NullableContext(1)]
		[Token(Token = "0x60004D8")]
		 get { } //Length: 104
	}

	[Token(Token = "0x170000CF")]
	public ExtensionDataGetter ExtensionDataGetter
	{
		[Address(RVA = "0x1358B68", Offset = "0x1358B68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004DF")]
		 get { } //Length: 8
		[Address(RVA = "0x1358B70", Offset = "0x1358B70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004E0")]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x170000D1")]
	public Func<String, String> ExtensionDataNameResolver
	{
		[Address(RVA = "0x1358C38", Offset = "0x1358C38", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004E2")]
		 get { } //Length: 8
		[Address(RVA = "0x1358C40", Offset = "0x1358C40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004E3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000CE")]
	public ExtensionDataSetter ExtensionDataSetter
	{
		[Address(RVA = "0x1358B58", Offset = "0x1358B58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004DD")]
		 get { } //Length: 8
		[Address(RVA = "0x1358B60", Offset = "0x1358B60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004DE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000D0")]
	public Type ExtensionDataValueType
	{
		[Address(RVA = "0x1358B78", Offset = "0x1358B78", Length = "0xC0")]
		[Token(Token = "0x60004E1")]
		 set { } //Length: 192
	}

	[Token(Token = "0x170000D2")]
	internal bool HasRequiredOrDefaultValueProperties
	{
		[Address(RVA = "0x1358C48", Offset = "0x1358C48", Length = "0x5DC")]
		[Token(Token = "0x60004E4")]
		internal get { } //Length: 1500
	}

	[Token(Token = "0x170000C9")]
	public Nullable<NullValueHandling> ItemNullValueHandling
	{
		[Address(RVA = "0x1358AB8", Offset = "0x1358AB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004D5")]
		 get { } //Length: 8
		[Address(RVA = "0x1358AC0", Offset = "0x1358AC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004D6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C8")]
	public Nullable<Required> ItemRequired
	{
		[Address(RVA = "0x1358AA8", Offset = "0x1358AA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004D3")]
		 get { } //Length: 8
		[Address(RVA = "0x1358AB0", Offset = "0x1358AB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004D4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C6")]
	public MemberSerialization MemberSerialization
	{
		[Address(RVA = "0x1358A88", Offset = "0x1358A88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004CF")]
		 get { } //Length: 8
		[Address(RVA = "0x1358A90", Offset = "0x1358A90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004D0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C7")]
	public Nullable<MissingMemberHandling> MissingMemberHandling
	{
		[Address(RVA = "0x1358A98", Offset = "0x1358A98", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004D1")]
		 get { } //Length: 8
		[Address(RVA = "0x1358AA0", Offset = "0x1358AA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004D2")]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000CC")]
	public ObjectConstructor<Object> OverrideCreator
	{
		[Address(RVA = "0x1358B38", Offset = "0x1358B38", Length = "0x8")]
		[Token(Token = "0x60004D9")]
		 get { } //Length: 8
		[Address(RVA = "0x1358B40", Offset = "0x1358B40", Length = "0x8")]
		[Token(Token = "0x60004DA")]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000CD")]
	internal ObjectConstructor<Object> ParameterizedCreator
	{
		[Address(RVA = "0x1358B48", Offset = "0x1358B48", Length = "0x8")]
		[Token(Token = "0x60004DB")]
		internal get { } //Length: 8
		[Address(RVA = "0x1358B50", Offset = "0x1358B50", Length = "0x8")]
		[Token(Token = "0x60004DC")]
		internal set { } //Length: 8
	}

	[Nullable(1)]
	[Token(Token = "0x170000CA")]
	public JsonPropertyCollection Properties
	{
		[Address(RVA = "0x1358AC8", Offset = "0x1358AC8", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x60004D7")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13592E4", Offset = "0x13592E4", Length = "0x7C")]
	[NullableContext(1)]
	[Token(Token = "0x60004E5")]
	public JsonObjectContract(Type underlyingType) { }

	[Address(RVA = "0x1358AD0", Offset = "0x1358AD0", Length = "0x68")]
	[NullableContext(1)]
	[Token(Token = "0x60004D8")]
	public JsonPropertyCollection get_CreatorParameters() { }

	[Address(RVA = "0x1358B68", Offset = "0x1358B68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004DF")]
	public ExtensionDataGetter get_ExtensionDataGetter() { }

	[Address(RVA = "0x1358C38", Offset = "0x1358C38", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004E2")]
	public Func<String, String> get_ExtensionDataNameResolver() { }

	[Address(RVA = "0x1358B58", Offset = "0x1358B58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004DD")]
	public ExtensionDataSetter get_ExtensionDataSetter() { }

	[Address(RVA = "0x1358C48", Offset = "0x1358C48", Length = "0x5DC")]
	[Token(Token = "0x60004E4")]
	internal bool get_HasRequiredOrDefaultValueProperties() { }

	[Address(RVA = "0x1358AB8", Offset = "0x1358AB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004D5")]
	public Nullable<NullValueHandling> get_ItemNullValueHandling() { }

	[Address(RVA = "0x1358AA8", Offset = "0x1358AA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004D3")]
	public Nullable<Required> get_ItemRequired() { }

	[Address(RVA = "0x1358A88", Offset = "0x1358A88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004CF")]
	public MemberSerialization get_MemberSerialization() { }

	[Address(RVA = "0x1358A98", Offset = "0x1358A98", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004D1")]
	public Nullable<MissingMemberHandling> get_MissingMemberHandling() { }

	[Address(RVA = "0x1358B38", Offset = "0x1358B38", Length = "0x8")]
	[Token(Token = "0x60004D9")]
	public ObjectConstructor<Object> get_OverrideCreator() { }

	[Address(RVA = "0x1358B48", Offset = "0x1358B48", Length = "0x8")]
	[Token(Token = "0x60004DB")]
	internal ObjectConstructor<Object> get_ParameterizedCreator() { }

	[Address(RVA = "0x1358AC8", Offset = "0x1358AC8", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(1)]
	[Token(Token = "0x60004D7")]
	public JsonPropertyCollection get_Properties() { }

	[Address(RVA = "0x1359360", Offset = "0x1359360", Length = "0x104")]
	[NullableContext(1)]
	[Token(Token = "0x60004E6")]
	internal object GetUninitializedObject() { }

	[Address(RVA = "0x1358B70", Offset = "0x1358B70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004E0")]
	public void set_ExtensionDataGetter(ExtensionDataGetter value) { }

	[Address(RVA = "0x1358C40", Offset = "0x1358C40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004E3")]
	public void set_ExtensionDataNameResolver(Func<String, String> value) { }

	[Address(RVA = "0x1358B60", Offset = "0x1358B60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004DE")]
	public void set_ExtensionDataSetter(ExtensionDataSetter value) { }

	[Address(RVA = "0x1358B78", Offset = "0x1358B78", Length = "0xC0")]
	[Token(Token = "0x60004E1")]
	public void set_ExtensionDataValueType(Type value) { }

	[Address(RVA = "0x1358AC0", Offset = "0x1358AC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004D6")]
	public void set_ItemNullValueHandling(Nullable<NullValueHandling> value) { }

	[Address(RVA = "0x1358AB0", Offset = "0x1358AB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004D4")]
	public void set_ItemRequired(Nullable<Required> value) { }

	[Address(RVA = "0x1358A90", Offset = "0x1358A90", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004D0")]
	public void set_MemberSerialization(MemberSerialization value) { }

	[Address(RVA = "0x1358AA0", Offset = "0x1358AA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004D2")]
	public void set_MissingMemberHandling(Nullable<MissingMemberHandling> value) { }

	[Address(RVA = "0x1358B40", Offset = "0x1358B40", Length = "0x8")]
	[Token(Token = "0x60004DA")]
	public void set_OverrideCreator(ObjectConstructor<Object> value) { }

	[Address(RVA = "0x1358B50", Offset = "0x1358B50", Length = "0x8")]
	[Token(Token = "0x60004DC")]
	internal void set_ParameterizedCreator(ObjectConstructor<Object> value) { }

}

