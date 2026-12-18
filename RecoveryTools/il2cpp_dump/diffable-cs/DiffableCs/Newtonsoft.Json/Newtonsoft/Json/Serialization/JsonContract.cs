namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000B9")]
public abstract class JsonContract
{
	[CompilerGenerated]
	[Token(Token = "0x20000BA")]
	private sealed class <>c__DisplayClass57_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40002B6")]
		public MethodInfo callbackMethodInfo; //Field offset: 0x10

		[Address(RVA = "0x1356B20", Offset = "0x1356B20", Length = "0x8")]
		[Token(Token = "0x60004A7")]
		public <>c__DisplayClass57_0() { }

		[Address(RVA = "0x1356BD4", Offset = "0x1356BD4", Length = "0xF4")]
		[Token(Token = "0x60004A8")]
		internal void <CreateSerializationCallback>b__0(object o, StreamingContext context) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000BB")]
	private sealed class <>c__DisplayClass58_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40002B7")]
		public MethodInfo callbackMethodInfo; //Field offset: 0x10

		[Address(RVA = "0x1356BCC", Offset = "0x1356BCC", Length = "0x8")]
		[Token(Token = "0x60004A9")]
		public <>c__DisplayClass58_0() { }

		[Address(RVA = "0x1356CC8", Offset = "0x1356CC8", Length = "0x128")]
		[Token(Token = "0x60004AA")]
		internal void <CreateSerializationErrorCallback>b__0(object o, StreamingContext context, ErrorContext econtext) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A1")]
	internal bool IsNullable; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40002A2")]
	internal bool IsConvertable; //Field offset: 0x11
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x40002A3")]
	internal bool IsEnum; //Field offset: 0x12
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002A4")]
	internal Type NonNullableUnderlyingType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002A5")]
	internal ReadType InternalReadType; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002A6")]
	internal JsonContractType ContractType; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002A7")]
	internal bool IsReadOnlyOrFixedSize; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x40002A8")]
	internal bool IsSealed; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x40002A9")]
	internal bool IsInstantiable; //Field offset: 0x2A
	[FieldOffset(Offset = "0x30")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002AA")]
	private List<SerializationCallback> _onDeserializedCallbacks; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002AB")]
	private List<SerializationCallback> _onDeserializingCallbacks; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002AC")]
	private List<SerializationCallback> _onSerializedCallbacks; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002AD")]
	private List<SerializationCallback> _onSerializingCallbacks; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002AE")]
	private List<SerializationErrorCallback> _onErrorCallbacks; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002AF")]
	private Type _createdType; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002B0")]
	private readonly Type <UnderlyingType>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002B1")]
	private Nullable<Boolean> <IsReference>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Nullable(2)]
	[Token(Token = "0x40002B2")]
	private JsonConverter <Converter>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Nullable(2)]
	[Token(Token = "0x40002B3")]
	private JsonConverter <InternalConverter>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40002B4")]
	private Func<Object> <DefaultCreator>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40002B5")]
	private bool <DefaultCreatorNonPublic>k__BackingField; //Field offset: 0x88

	[Nullable(2)]
	[Token(Token = "0x170000B1")]
	public JsonConverter Converter
	{
		[Address(RVA = "0x1355EB0", Offset = "0x1355EB0", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000492")]
		 get { } //Length: 8
		[Address(RVA = "0x1355EB8", Offset = "0x1355EB8", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000493")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000AF")]
	public Type CreatedType
	{
		[Address(RVA = "0x1355E98", Offset = "0x1355E98", Length = "0x8")]
		[Token(Token = "0x600048E")]
		 get { } //Length: 8
		[Address(RVA = "0x13550B4", Offset = "0x13550B4", Length = "0xA8")]
		[Token(Token = "0x600048F")]
		 set { } //Length: 168
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x170000B8")]
	public Func<Object> DefaultCreator
	{
		[Address(RVA = "0x1356128", Offset = "0x1356128", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600049B")]
		 get { } //Length: 8
		[Address(RVA = "0x1356130", Offset = "0x1356130", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600049C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000B9")]
	public bool DefaultCreatorNonPublic
	{
		[Address(RVA = "0x1356138", Offset = "0x1356138", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600049D")]
		 get { } //Length: 8
		[Address(RVA = "0x1356140", Offset = "0x1356140", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600049E")]
		 set { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x170000B2")]
	public internal JsonConverter InternalConverter
	{
		[Address(RVA = "0x1355EC0", Offset = "0x1355EC0", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000494")]
		 get { } //Length: 8
		[Address(RVA = "0x1355EC8", Offset = "0x1355EC8", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000495")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000B0")]
	public Nullable<Boolean> IsReference
	{
		[Address(RVA = "0x1355EA0", Offset = "0x1355EA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000490")]
		 get { } //Length: 8
		[Address(RVA = "0x1355EA8", Offset = "0x1355EA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000491")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000B3")]
	public IList<SerializationCallback> OnDeserializedCallbacks
	{
		[Address(RVA = "0x1355ED0", Offset = "0x1355ED0", Length = "0x78")]
		[Token(Token = "0x6000496")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000B4")]
	public IList<SerializationCallback> OnDeserializingCallbacks
	{
		[Address(RVA = "0x1355F48", Offset = "0x1355F48", Length = "0x78")]
		[Token(Token = "0x6000497")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000B7")]
	public IList<SerializationErrorCallback> OnErrorCallbacks
	{
		[Address(RVA = "0x13560B0", Offset = "0x13560B0", Length = "0x78")]
		[Token(Token = "0x600049A")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000B5")]
	public IList<SerializationCallback> OnSerializedCallbacks
	{
		[Address(RVA = "0x1355FC0", Offset = "0x1355FC0", Length = "0x78")]
		[Token(Token = "0x6000498")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000B6")]
	public IList<SerializationCallback> OnSerializingCallbacks
	{
		[Address(RVA = "0x1356038", Offset = "0x1356038", Length = "0x78")]
		[Token(Token = "0x6000499")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000AE")]
	public Type UnderlyingType
	{
		[Address(RVA = "0x1355E90", Offset = "0x1355E90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600048D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13558E4", Offset = "0x13558E4", Length = "0x150")]
	[Token(Token = "0x600049F")]
	internal JsonContract(Type underlyingType) { }

	[Address(RVA = "0x1356A7C", Offset = "0x1356A7C", Length = "0xA4")]
	[Token(Token = "0x60004A5")]
	internal static SerializationCallback CreateSerializationCallback(MethodInfo callbackMethodInfo) { }

	[Address(RVA = "0x1356B28", Offset = "0x1356B28", Length = "0xA4")]
	[Token(Token = "0x60004A6")]
	internal static SerializationErrorCallback CreateSerializationErrorCallback(MethodInfo callbackMethodInfo) { }

	[Address(RVA = "0x1355EB0", Offset = "0x1355EB0", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000492")]
	public JsonConverter get_Converter() { }

	[Address(RVA = "0x1355E98", Offset = "0x1355E98", Length = "0x8")]
	[Token(Token = "0x600048E")]
	public Type get_CreatedType() { }

	[Address(RVA = "0x1356128", Offset = "0x1356128", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600049B")]
	public Func<Object> get_DefaultCreator() { }

	[Address(RVA = "0x1356138", Offset = "0x1356138", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600049D")]
	public bool get_DefaultCreatorNonPublic() { }

	[Address(RVA = "0x1355EC0", Offset = "0x1355EC0", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000494")]
	public JsonConverter get_InternalConverter() { }

	[Address(RVA = "0x1355EA0", Offset = "0x1355EA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000490")]
	public Nullable<Boolean> get_IsReference() { }

	[Address(RVA = "0x1355ED0", Offset = "0x1355ED0", Length = "0x78")]
	[Token(Token = "0x6000496")]
	public IList<SerializationCallback> get_OnDeserializedCallbacks() { }

	[Address(RVA = "0x1355F48", Offset = "0x1355F48", Length = "0x78")]
	[Token(Token = "0x6000497")]
	public IList<SerializationCallback> get_OnDeserializingCallbacks() { }

	[Address(RVA = "0x13560B0", Offset = "0x13560B0", Length = "0x78")]
	[Token(Token = "0x600049A")]
	public IList<SerializationErrorCallback> get_OnErrorCallbacks() { }

	[Address(RVA = "0x1355FC0", Offset = "0x1355FC0", Length = "0x78")]
	[Token(Token = "0x6000498")]
	public IList<SerializationCallback> get_OnSerializedCallbacks() { }

	[Address(RVA = "0x1356038", Offset = "0x1356038", Length = "0x78")]
	[Token(Token = "0x6000499")]
	public IList<SerializationCallback> get_OnSerializingCallbacks() { }

	[Address(RVA = "0x1355E90", Offset = "0x1355E90", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600048D")]
	public Type get_UnderlyingType() { }

	[Address(RVA = "0x13566C4", Offset = "0x13566C4", Length = "0x1D4")]
	[Token(Token = "0x60004A3")]
	internal void InvokeOnDeserialized(object o, StreamingContext context) { }

	[Address(RVA = "0x13564F0", Offset = "0x13564F0", Length = "0x1D4")]
	[Token(Token = "0x60004A2")]
	internal void InvokeOnDeserializing(object o, StreamingContext context) { }

	[Address(RVA = "0x1356898", Offset = "0x1356898", Length = "0x1E4")]
	[Token(Token = "0x60004A4")]
	internal void InvokeOnError(object o, StreamingContext context, ErrorContext errorContext) { }

	[Address(RVA = "0x135631C", Offset = "0x135631C", Length = "0x1D4")]
	[Token(Token = "0x60004A1")]
	internal void InvokeOnSerialized(object o, StreamingContext context) { }

	[Address(RVA = "0x1356148", Offset = "0x1356148", Length = "0x1D4")]
	[Token(Token = "0x60004A0")]
	internal void InvokeOnSerializing(object o, StreamingContext context) { }

	[Address(RVA = "0x1355EB8", Offset = "0x1355EB8", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000493")]
	public void set_Converter(JsonConverter value) { }

	[Address(RVA = "0x13550B4", Offset = "0x13550B4", Length = "0xA8")]
	[Token(Token = "0x600048F")]
	public void set_CreatedType(Type value) { }

	[Address(RVA = "0x1356130", Offset = "0x1356130", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600049C")]
	public void set_DefaultCreator(Func<Object> value) { }

	[Address(RVA = "0x1356140", Offset = "0x1356140", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600049E")]
	public void set_DefaultCreatorNonPublic(bool value) { }

	[Address(RVA = "0x1355EC8", Offset = "0x1355EC8", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000495")]
	internal void set_InternalConverter(JsonConverter value) { }

	[Address(RVA = "0x1355EA8", Offset = "0x1355EA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000491")]
	public void set_IsReference(Nullable<Boolean> value) { }

}

