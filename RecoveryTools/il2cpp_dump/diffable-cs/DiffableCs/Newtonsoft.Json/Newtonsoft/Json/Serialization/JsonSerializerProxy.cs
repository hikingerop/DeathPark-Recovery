namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000CD")]
internal class JsonSerializerProxy : JsonSerializer
{
	[FieldOffset(Offset = "0xE0")]
	[Nullable(2)]
	[Token(Token = "0x4000317")]
	private readonly JsonSerializerInternalReader _serializerReader; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Nullable(2)]
	[Token(Token = "0x4000318")]
	private readonly JsonSerializerInternalWriter _serializerWriter; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000319")]
	internal readonly JsonSerializer _serializer; //Field offset: 0xF0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000002")]
	public virtual event EventHandler<ErrorEventArgs> Error
	{
		[Address(RVA = "0x136DB78", Offset = "0x136DB78", Length = "0x1C")]
		[Token(Token = "0x6000596")]
		 add { } //Length: 28
		[Address(RVA = "0x136DB94", Offset = "0x136DB94", Length = "0x1C")]
		[Token(Token = "0x6000597")]
		 remove { } //Length: 28
	}

	[Token(Token = "0x17000104")]
	public virtual bool CheckAdditionalContent
	{
		[Address(RVA = "0x136DE74", Offset = "0x136DE74", Length = "0x20")]
		[Token(Token = "0x60005AF")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000100")]
	public virtual ConstructorHandling ConstructorHandling
	{
		[Address(RVA = "0x136DDD8", Offset = "0x136DDD8", Length = "0x20")]
		[Token(Token = "0x60005AA")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000102")]
	public virtual StreamingContext Context
	{
		[Address(RVA = "0x136DE14", Offset = "0x136DE14", Length = "0x20")]
		[Token(Token = "0x60005AC")]
		 get { } //Length: 32
		[Address(RVA = "0x136DE34", Offset = "0x136DE34", Length = "0x20")]
		[Token(Token = "0x60005AD")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170000F7")]
	public virtual IContractResolver ContractResolver
	{
		[Address(RVA = "0x136DC60", Offset = "0x136DC60", Length = "0x20")]
		[Token(Token = "0x600059E")]
		 get { } //Length: 32
		[Address(RVA = "0x136DC80", Offset = "0x136DC80", Length = "0x20")]
		[Token(Token = "0x600059F")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170000F5")]
	public virtual JsonConverterCollection Converters
	{
		[Address(RVA = "0x136DC20", Offset = "0x136DC20", Length = "0x20")]
		[Token(Token = "0x600059C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000F6")]
	public virtual DefaultValueHandling DefaultValueHandling
	{
		[Address(RVA = "0x136DC40", Offset = "0x136DC40", Length = "0x20")]
		[Token(Token = "0x600059D")]
		 set { } //Length: 32
	}

	[Nullable(2)]
	[Token(Token = "0x170000F4")]
	public virtual IEqualityComparer EqualityComparer
	{
		[Address(RVA = "0x136DC04", Offset = "0x136DC04", Length = "0x1C")]
		[NullableContext(2)]
		[Token(Token = "0x600059B")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000103")]
	public virtual Nullable<Int32> MaxDepth
	{
		[Address(RVA = "0x136DE54", Offset = "0x136DE54", Length = "0x20")]
		[Token(Token = "0x60005AE")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000FE")]
	public virtual MetadataPropertyHandling MetadataPropertyHandling
	{
		[Address(RVA = "0x136DD7C", Offset = "0x136DD7C", Length = "0x20")]
		[Token(Token = "0x60005A7")]
		 get { } //Length: 32
		[Address(RVA = "0x136DD9C", Offset = "0x136DD9C", Length = "0x20")]
		[Token(Token = "0x60005A8")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170000F8")]
	public virtual MissingMemberHandling MissingMemberHandling
	{
		[Address(RVA = "0x136DCA0", Offset = "0x136DCA0", Length = "0x20")]
		[Token(Token = "0x60005A0")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170000F9")]
	public virtual NullValueHandling NullValueHandling
	{
		[Address(RVA = "0x136DCC0", Offset = "0x136DCC0", Length = "0x20")]
		[Token(Token = "0x60005A1")]
		 get { } //Length: 32
		[Address(RVA = "0x136DCE0", Offset = "0x136DCE0", Length = "0x20")]
		[Token(Token = "0x60005A2")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170000FA")]
	public virtual ObjectCreationHandling ObjectCreationHandling
	{
		[Address(RVA = "0x136DD00", Offset = "0x136DD00", Length = "0x20")]
		[Token(Token = "0x60005A3")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170000FC")]
	public virtual PreserveReferencesHandling PreserveReferencesHandling
	{
		[Address(RVA = "0x136DD40", Offset = "0x136DD40", Length = "0x20")]
		[Token(Token = "0x60005A5")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170000FB")]
	public virtual ReferenceLoopHandling ReferenceLoopHandling
	{
		[Address(RVA = "0x136DD20", Offset = "0x136DD20", Length = "0x20")]
		[Token(Token = "0x60005A4")]
		 set { } //Length: 32
	}

	[Nullable(2)]
	[Token(Token = "0x170000F2")]
	public virtual IReferenceResolver ReferenceResolver
	{
		[Address(RVA = "0x136DBB0", Offset = "0x136DBB0", Length = "0x1C")]
		[NullableContext(2)]
		[Token(Token = "0x6000598")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000101")]
	public virtual ISerializationBinder SerializationBinder
	{
		[Address(RVA = "0x136DDF8", Offset = "0x136DDF8", Length = "0x1C")]
		[Token(Token = "0x60005AB")]
		 set { } //Length: 28
	}

	[Nullable(2)]
	[Token(Token = "0x170000F3")]
	public virtual ITraceWriter TraceWriter
	{
		[Address(RVA = "0x136DBCC", Offset = "0x136DBCC", Length = "0x1C")]
		[NullableContext(2)]
		[Token(Token = "0x6000599")]
		 get { } //Length: 28
		[Address(RVA = "0x136DBE8", Offset = "0x136DBE8", Length = "0x1C")]
		[NullableContext(2)]
		[Token(Token = "0x600059A")]
		 set { } //Length: 28
	}

	[Token(Token = "0x170000FF")]
	public virtual TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
	{
		[Address(RVA = "0x136DDBC", Offset = "0x136DDBC", Length = "0x1C")]
		[Token(Token = "0x60005A9")]
		 set { } //Length: 28
	}

	[Token(Token = "0x170000FD")]
	public virtual TypeNameHandling TypeNameHandling
	{
		[Address(RVA = "0x136DD60", Offset = "0x136DD60", Length = "0x1C")]
		[Token(Token = "0x60005A6")]
		 set { } //Length: 28
	}

	[Address(RVA = "0x136DF2C", Offset = "0x136DF2C", Length = "0x7C")]
	[Token(Token = "0x60005B2")]
	public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter) { }

	[Address(RVA = "0x136DEB0", Offset = "0x136DEB0", Length = "0x7C")]
	[Token(Token = "0x60005B1")]
	public JsonSerializerProxy(JsonSerializerInternalReader serializerReader) { }

	[Address(RVA = "0x136DB78", Offset = "0x136DB78", Length = "0x1C")]
	[Token(Token = "0x6000596")]
	public virtual void add_Error(EventHandler<ErrorEventArgs> value) { }

	[Address(RVA = "0x136DFA8", Offset = "0x136DFA8", Length = "0x30")]
	[NullableContext(2)]
	[Token(Token = "0x60005B3")]
	internal virtual object DeserializeInternal(JsonReader reader, Type objectType) { }

	[Address(RVA = "0x136DE74", Offset = "0x136DE74", Length = "0x20")]
	[Token(Token = "0x60005AF")]
	public virtual bool get_CheckAdditionalContent() { }

	[Address(RVA = "0x136DE14", Offset = "0x136DE14", Length = "0x20")]
	[Token(Token = "0x60005AC")]
	public virtual StreamingContext get_Context() { }

	[Address(RVA = "0x136DC60", Offset = "0x136DC60", Length = "0x20")]
	[Token(Token = "0x600059E")]
	public virtual IContractResolver get_ContractResolver() { }

	[Address(RVA = "0x136DC20", Offset = "0x136DC20", Length = "0x20")]
	[Token(Token = "0x600059C")]
	public virtual JsonConverterCollection get_Converters() { }

	[Address(RVA = "0x136DE54", Offset = "0x136DE54", Length = "0x20")]
	[Token(Token = "0x60005AE")]
	public virtual Nullable<Int32> get_MaxDepth() { }

	[Address(RVA = "0x136DD7C", Offset = "0x136DD7C", Length = "0x20")]
	[Token(Token = "0x60005A7")]
	public virtual MetadataPropertyHandling get_MetadataPropertyHandling() { }

	[Address(RVA = "0x136DCC0", Offset = "0x136DCC0", Length = "0x20")]
	[Token(Token = "0x60005A1")]
	public virtual NullValueHandling get_NullValueHandling() { }

	[Address(RVA = "0x136DBCC", Offset = "0x136DBCC", Length = "0x1C")]
	[NullableContext(2)]
	[Token(Token = "0x6000599")]
	public virtual ITraceWriter get_TraceWriter() { }

	[Address(RVA = "0x136DE94", Offset = "0x136DE94", Length = "0x1C")]
	[Token(Token = "0x60005B0")]
	internal JsonSerializerInternalBase GetInternalSerializer() { }

	[Address(RVA = "0x136DFD8", Offset = "0x136DFD8", Length = "0x2C")]
	[Token(Token = "0x60005B4")]
	internal virtual void PopulateInternal(JsonReader reader, object target) { }

	[Address(RVA = "0x136DB94", Offset = "0x136DB94", Length = "0x1C")]
	[Token(Token = "0x6000597")]
	public virtual void remove_Error(EventHandler<ErrorEventArgs> value) { }

	[Address(RVA = "0x136E004", Offset = "0x136E004", Length = "0x2C")]
	[NullableContext(2)]
	[Token(Token = "0x60005B5")]
	internal virtual void SerializeInternal(JsonWriter jsonWriter, object value, Type rootType) { }

	[Address(RVA = "0x136DDD8", Offset = "0x136DDD8", Length = "0x20")]
	[Token(Token = "0x60005AA")]
	public virtual void set_ConstructorHandling(ConstructorHandling value) { }

	[Address(RVA = "0x136DE34", Offset = "0x136DE34", Length = "0x20")]
	[Token(Token = "0x60005AD")]
	public virtual void set_Context(StreamingContext value) { }

	[Address(RVA = "0x136DC80", Offset = "0x136DC80", Length = "0x20")]
	[Token(Token = "0x600059F")]
	public virtual void set_ContractResolver(IContractResolver value) { }

	[Address(RVA = "0x136DC40", Offset = "0x136DC40", Length = "0x20")]
	[Token(Token = "0x600059D")]
	public virtual void set_DefaultValueHandling(DefaultValueHandling value) { }

	[Address(RVA = "0x136DC04", Offset = "0x136DC04", Length = "0x1C")]
	[NullableContext(2)]
	[Token(Token = "0x600059B")]
	public virtual void set_EqualityComparer(IEqualityComparer value) { }

	[Address(RVA = "0x136DD9C", Offset = "0x136DD9C", Length = "0x20")]
	[Token(Token = "0x60005A8")]
	public virtual void set_MetadataPropertyHandling(MetadataPropertyHandling value) { }

	[Address(RVA = "0x136DCA0", Offset = "0x136DCA0", Length = "0x20")]
	[Token(Token = "0x60005A0")]
	public virtual void set_MissingMemberHandling(MissingMemberHandling value) { }

	[Address(RVA = "0x136DCE0", Offset = "0x136DCE0", Length = "0x20")]
	[Token(Token = "0x60005A2")]
	public virtual void set_NullValueHandling(NullValueHandling value) { }

	[Address(RVA = "0x136DD00", Offset = "0x136DD00", Length = "0x20")]
	[Token(Token = "0x60005A3")]
	public virtual void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	[Address(RVA = "0x136DD40", Offset = "0x136DD40", Length = "0x20")]
	[Token(Token = "0x60005A5")]
	public virtual void set_PreserveReferencesHandling(PreserveReferencesHandling value) { }

	[Address(RVA = "0x136DD20", Offset = "0x136DD20", Length = "0x20")]
	[Token(Token = "0x60005A4")]
	public virtual void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	[Address(RVA = "0x136DBB0", Offset = "0x136DBB0", Length = "0x1C")]
	[NullableContext(2)]
	[Token(Token = "0x6000598")]
	public virtual void set_ReferenceResolver(IReferenceResolver value) { }

	[Address(RVA = "0x136DDF8", Offset = "0x136DDF8", Length = "0x1C")]
	[Token(Token = "0x60005AB")]
	public virtual void set_SerializationBinder(ISerializationBinder value) { }

	[Address(RVA = "0x136DBE8", Offset = "0x136DBE8", Length = "0x1C")]
	[NullableContext(2)]
	[Token(Token = "0x600059A")]
	public virtual void set_TraceWriter(ITraceWriter value) { }

	[Address(RVA = "0x136DDBC", Offset = "0x136DDBC", Length = "0x1C")]
	[Token(Token = "0x60005A9")]
	public virtual void set_TypeNameAssemblyFormatHandling(TypeNameAssemblyFormatHandling value) { }

	[Address(RVA = "0x136DD60", Offset = "0x136DD60", Length = "0x1C")]
	[Token(Token = "0x60005A6")]
	public virtual void set_TypeNameHandling(TypeNameHandling value) { }

}

