namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000029")]
public class JsonSerializer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400007F")]
	internal TypeNameHandling _typeNameHandling; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000080")]
	internal TypeNameAssemblyFormatHandling _typeNameAssemblyFormatHandling; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000081")]
	internal PreserveReferencesHandling _preserveReferencesHandling; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000082")]
	internal ReferenceLoopHandling _referenceLoopHandling; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000083")]
	internal MissingMemberHandling _missingMemberHandling; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000084")]
	internal ObjectCreationHandling _objectCreationHandling; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000085")]
	internal NullValueHandling _nullValueHandling; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000086")]
	internal DefaultValueHandling _defaultValueHandling; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000087")]
	internal ConstructorHandling _constructorHandling; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000088")]
	internal MetadataPropertyHandling _metadataPropertyHandling; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Nullable(2)]
	[Token(Token = "0x4000089")]
	internal JsonConverterCollection _converters; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400008A")]
	internal IContractResolver _contractResolver; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Nullable(2)]
	[Token(Token = "0x400008B")]
	internal ITraceWriter _traceWriter; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Nullable(2)]
	[Token(Token = "0x400008C")]
	internal IEqualityComparer _equalityComparer; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400008D")]
	internal ISerializationBinder _serializationBinder; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400008E")]
	internal StreamingContext _context; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Nullable(2)]
	[Token(Token = "0x400008F")]
	private IReferenceResolver _referenceResolver; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000090")]
	private Nullable<Formatting> _formatting; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000091")]
	private Nullable<DateFormatHandling> _dateFormatHandling; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000092")]
	private Nullable<DateTimeZoneHandling> _dateTimeZoneHandling; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000093")]
	private Nullable<DateParseHandling> _dateParseHandling; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000094")]
	private Nullable<FloatFormatHandling> _floatFormatHandling; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000095")]
	private Nullable<FloatParseHandling> _floatParseHandling; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000096")]
	private Nullable<StringEscapeHandling> _stringEscapeHandling; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000097")]
	private CultureInfo _culture; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000098")]
	private Nullable<Int32> _maxDepth; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000099")]
	private bool _maxDepthSet; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC1")]
	[Token(Token = "0x400009A")]
	private Nullable<Boolean> _checkAdditionalContent; //Field offset: 0xC1
	[FieldOffset(Offset = "0xC8")]
	[Nullable(2)]
	[Token(Token = "0x400009B")]
	private string _dateFormatString; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400009C")]
	private bool _dateFormatStringSet; //Field offset: 0xD0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400009D")]
	private EventHandler<ErrorEventArgs> Error; //Field offset: 0xD8

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000001")]
	public override event EventHandler<ErrorEventArgs> Error
	{
		[Address(RVA = "0x1321B64", Offset = "0x1321B64", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000098")]
		 add { } //Length: 176
		[Address(RVA = "0x1321C14", Offset = "0x1321C14", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000099")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000035")]
	public override bool CheckAdditionalContent
	{
		[Address(RVA = "0x1322290", Offset = "0x1322290", Length = "0xC0")]
		[Token(Token = "0x60000B1")]
		 get { } //Length: 192
	}

	[Token(Token = "0x1700002F")]
	public override ConstructorHandling ConstructorHandling
	{
		[Address(RVA = "0x13220A4", Offset = "0x13220A4", Length = "0x5C")]
		[Token(Token = "0x60000A8")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000033")]
	public override StreamingContext Context
	{
		[Address(RVA = "0x1322274", Offset = "0x1322274", Length = "0xC")]
		[Token(Token = "0x60000AE")]
		 get { } //Length: 12
		[Address(RVA = "0x1322280", Offset = "0x1322280", Length = "0x8")]
		[Token(Token = "0x60000AF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000032")]
	public override IContractResolver ContractResolver
	{
		[Address(RVA = "0x13221C4", Offset = "0x13221C4", Length = "0x8")]
		[Token(Token = "0x60000AC")]
		 get { } //Length: 8
		[Address(RVA = "0x13221CC", Offset = "0x13221CC", Length = "0xA8")]
		[Token(Token = "0x60000AD")]
		 set { } //Length: 168
	}

	[Token(Token = "0x17000031")]
	public override JsonConverterCollection Converters
	{
		[Address(RVA = "0x1322164", Offset = "0x1322164", Length = "0x60")]
		[Token(Token = "0x60000AB")]
		 get { } //Length: 96
	}

	[Token(Token = "0x1700002D")]
	public override DefaultValueHandling DefaultValueHandling
	{
		[Address(RVA = "0x1321FEC", Offset = "0x1321FEC", Length = "0x5C")]
		[Token(Token = "0x60000A6")]
		 set { } //Length: 92
	}

	[Nullable(2)]
	[Token(Token = "0x17000026")]
	public override IEqualityComparer EqualityComparer
	{
		[Address(RVA = "0x1321DB4", Offset = "0x1321DB4", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x600009E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000034")]
	public override Nullable<Int32> MaxDepth
	{
		[Address(RVA = "0x1322288", Offset = "0x1322288", Length = "0x8")]
		[Token(Token = "0x60000B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000030")]
	public override MetadataPropertyHandling MetadataPropertyHandling
	{
		[Address(RVA = "0x1322100", Offset = "0x1322100", Length = "0x8")]
		[Token(Token = "0x60000A9")]
		 get { } //Length: 8
		[Address(RVA = "0x1322108", Offset = "0x1322108", Length = "0x5C")]
		[Token(Token = "0x60000AA")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700002B")]
	public override MissingMemberHandling MissingMemberHandling
	{
		[Address(RVA = "0x1321F2C", Offset = "0x1321F2C", Length = "0x5C")]
		[Token(Token = "0x60000A3")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700002C")]
	public override NullValueHandling NullValueHandling
	{
		[Address(RVA = "0x1321F88", Offset = "0x1321F88", Length = "0x8")]
		[Token(Token = "0x60000A4")]
		 get { } //Length: 8
		[Address(RVA = "0x1321F90", Offset = "0x1321F90", Length = "0x5C")]
		[Token(Token = "0x60000A5")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700002E")]
	public override ObjectCreationHandling ObjectCreationHandling
	{
		[Address(RVA = "0x1322048", Offset = "0x1322048", Length = "0x5C")]
		[Token(Token = "0x60000A7")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000029")]
	public override PreserveReferencesHandling PreserveReferencesHandling
	{
		[Address(RVA = "0x1321E74", Offset = "0x1321E74", Length = "0x5C")]
		[Token(Token = "0x60000A1")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700002A")]
	public override ReferenceLoopHandling ReferenceLoopHandling
	{
		[Address(RVA = "0x1321ED0", Offset = "0x1321ED0", Length = "0x5C")]
		[Token(Token = "0x60000A2")]
		 set { } //Length: 92
	}

	[Nullable(2)]
	[Token(Token = "0x17000023")]
	public override IReferenceResolver ReferenceResolver
	{
		[Address(RVA = "0x1321CC4", Offset = "0x1321CC4", Length = "0x70")]
		[NullableContext(2)]
		[Token(Token = "0x600009A")]
		 set { } //Length: 112
	}

	[Token(Token = "0x17000024")]
	public override ISerializationBinder SerializationBinder
	{
		[Address(RVA = "0x1321D34", Offset = "0x1321D34", Length = "0x70")]
		[Token(Token = "0x600009B")]
		 set { } //Length: 112
	}

	[Nullable(2)]
	[Token(Token = "0x17000025")]
	public override ITraceWriter TraceWriter
	{
		[Address(RVA = "0x1321DA4", Offset = "0x1321DA4", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x600009C")]
		 get { } //Length: 8
		[Address(RVA = "0x1321DAC", Offset = "0x1321DAC", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x600009D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000028")]
	public override TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
	{
		[Address(RVA = "0x1321E18", Offset = "0x1321E18", Length = "0x5C")]
		[Token(Token = "0x60000A0")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000027")]
	public override TypeNameHandling TypeNameHandling
	{
		[Address(RVA = "0x1321DBC", Offset = "0x1321DBC", Length = "0x5C")]
		[Token(Token = "0x600009F")]
		 set { } //Length: 92
	}

	[Address(RVA = "0x1322350", Offset = "0x1322350", Length = "0x130")]
	[Token(Token = "0x60000B2")]
	public JsonSerializer() { }

	[Address(RVA = "0x1321B64", Offset = "0x1321B64", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000098")]
	public override void add_Error(EventHandler<ErrorEventArgs> value) { }

	[Address(RVA = "0x1322504", Offset = "0x1322504", Length = "0xA10")]
	[Token(Token = "0x60000B6")]
	private static void ApplySerializerSettings(JsonSerializer serializer, JsonSerializerSettings settings) { }

	[Address(RVA = "0x13224D0", Offset = "0x13224D0", Length = "0x34")]
	[Token(Token = "0x60000B4")]
	public static JsonSerializer Create(JsonSerializerSettings settings) { }

	[Address(RVA = "0x1322480", Offset = "0x1322480", Length = "0x50")]
	[Token(Token = "0x60000B3")]
	public static JsonSerializer Create() { }

	[Address(RVA = "0x1322F14", Offset = "0x1322F14", Length = "0xB0")]
	[Token(Token = "0x60000B5")]
	public static JsonSerializer CreateDefault() { }

	[Address(RVA = "0x1324434", Offset = "0x1324434", Length = "0x88")]
	[Token(Token = "0x60000C0")]
	private TraceJsonReader CreateTraceJsonReader(JsonReader reader) { }

	[Address(RVA = "0x13248A0", Offset = "0x13248A0", Length = "0x10")]
	[DebuggerStepThrough]
	[NullableContext(2)]
	[Token(Token = "0x60000BA")]
	public object Deserialize(JsonReader reader, Type objectType) { }

	[Address(RVA = "0xF2BEFC", Offset = "0xF2BEFC", Length = "0x110")]
	[DebuggerStepThrough]
	[NullableContext(2)]
	[Token(Token = "0x60000B9")]
	public T Deserialize(JsonReader reader) { }

	[Address(RVA = "0x13248B0", Offset = "0x13248B0", Length = "0x280")]
	[NullableContext(2)]
	[Token(Token = "0x60000BB")]
	internal override object DeserializeInternal(JsonReader reader, Type objectType) { }

	[Address(RVA = "0x1322290", Offset = "0x1322290", Length = "0xC0")]
	[Token(Token = "0x60000B1")]
	public override bool get_CheckAdditionalContent() { }

	[Address(RVA = "0x1322274", Offset = "0x1322274", Length = "0xC")]
	[Token(Token = "0x60000AE")]
	public override StreamingContext get_Context() { }

	[Address(RVA = "0x13221C4", Offset = "0x13221C4", Length = "0x8")]
	[Token(Token = "0x60000AC")]
	public override IContractResolver get_ContractResolver() { }

	[Address(RVA = "0x1322164", Offset = "0x1322164", Length = "0x60")]
	[Token(Token = "0x60000AB")]
	public override JsonConverterCollection get_Converters() { }

	[Address(RVA = "0x1322288", Offset = "0x1322288", Length = "0x8")]
	[Token(Token = "0x60000B0")]
	public override Nullable<Int32> get_MaxDepth() { }

	[Address(RVA = "0x1322100", Offset = "0x1322100", Length = "0x8")]
	[Token(Token = "0x60000A9")]
	public override MetadataPropertyHandling get_MetadataPropertyHandling() { }

	[Address(RVA = "0x1321F88", Offset = "0x1321F88", Length = "0x8")]
	[Token(Token = "0x60000A4")]
	public override NullValueHandling get_NullValueHandling() { }

	[Address(RVA = "0x1321DA4", Offset = "0x1321DA4", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x600009C")]
	public override ITraceWriter get_TraceWriter() { }

	[Address(RVA = "0x1325E14", Offset = "0x1325E14", Length = "0x8")]
	[Token(Token = "0x60000C3")]
	internal JsonConverter GetMatchingConverter(Type type) { }

	[Address(RVA = "0x1325E1C", Offset = "0x1325E1C", Length = "0x15C")]
	[Token(Token = "0x60000C4")]
	internal static JsonConverter GetMatchingConverter(IList<JsonConverter> converters, Type objectType) { }

	[Address(RVA = "0x1325DB0", Offset = "0x1325DB0", Length = "0x64")]
	[Token(Token = "0x60000C2")]
	internal IReferenceResolver GetReferenceResolver() { }

	[Address(RVA = "0x1325F78", Offset = "0x1325F78", Length = "0x28")]
	[Token(Token = "0x60000C5")]
	internal void OnError(ErrorEventArgs e) { }

	[Address(RVA = "0x132388C", Offset = "0x132388C", Length = "0x10")]
	[DebuggerStepThrough]
	[Token(Token = "0x60000B7")]
	public void Populate(JsonReader reader, object target) { }

	[Address(RVA = "0x132389C", Offset = "0x132389C", Length = "0x278")]
	[Token(Token = "0x60000B8")]
	internal override void PopulateInternal(JsonReader reader, object target) { }

	[Address(RVA = "0x1321C14", Offset = "0x1321C14", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000099")]
	public override void remove_Error(EventHandler<ErrorEventArgs> value) { }

	[Address(RVA = "0x13244BC", Offset = "0x13244BC", Length = "0x3E4")]
	[NullableContext(2)]
	[Token(Token = "0x60000BD")]
	private void ResetReader(JsonReader reader, CultureInfo previousCulture, Nullable<DateTimeZoneHandling> previousDateTimeZoneHandling, Nullable<DateParseHandling> previousDateParseHandling, Nullable<FloatParseHandling> previousFloatParseHandling, Nullable<Int32> previousMaxDepth, string previousDateFormatString) { }

	[Address(RVA = "0x1324B40", Offset = "0x1324B40", Length = "0x14")]
	[Token(Token = "0x60000BF")]
	public void Serialize(JsonWriter jsonWriter, object value) { }

	[Address(RVA = "0x1324B30", Offset = "0x1324B30", Length = "0x10")]
	[NullableContext(2)]
	[Token(Token = "0x60000BE")]
	public void Serialize(JsonWriter jsonWriter, object value, Type objectType) { }

	[Address(RVA = "0x1324B54", Offset = "0x1324B54", Length = "0x101C")]
	[NullableContext(2)]
	[Token(Token = "0x60000C1")]
	internal override void SerializeInternal(JsonWriter jsonWriter, object value, Type objectType) { }

	[Address(RVA = "0x13220A4", Offset = "0x13220A4", Length = "0x5C")]
	[Token(Token = "0x60000A8")]
	public override void set_ConstructorHandling(ConstructorHandling value) { }

	[Address(RVA = "0x1322280", Offset = "0x1322280", Length = "0x8")]
	[Token(Token = "0x60000AF")]
	public override void set_Context(StreamingContext value) { }

	[Address(RVA = "0x13221CC", Offset = "0x13221CC", Length = "0xA8")]
	[Token(Token = "0x60000AD")]
	public override void set_ContractResolver(IContractResolver value) { }

	[Address(RVA = "0x1321FEC", Offset = "0x1321FEC", Length = "0x5C")]
	[Token(Token = "0x60000A6")]
	public override void set_DefaultValueHandling(DefaultValueHandling value) { }

	[Address(RVA = "0x1321DB4", Offset = "0x1321DB4", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x600009E")]
	public override void set_EqualityComparer(IEqualityComparer value) { }

	[Address(RVA = "0x1322108", Offset = "0x1322108", Length = "0x5C")]
	[Token(Token = "0x60000AA")]
	public override void set_MetadataPropertyHandling(MetadataPropertyHandling value) { }

	[Address(RVA = "0x1321F2C", Offset = "0x1321F2C", Length = "0x5C")]
	[Token(Token = "0x60000A3")]
	public override void set_MissingMemberHandling(MissingMemberHandling value) { }

	[Address(RVA = "0x1321F90", Offset = "0x1321F90", Length = "0x5C")]
	[Token(Token = "0x60000A5")]
	public override void set_NullValueHandling(NullValueHandling value) { }

	[Address(RVA = "0x1322048", Offset = "0x1322048", Length = "0x5C")]
	[Token(Token = "0x60000A7")]
	public override void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	[Address(RVA = "0x1321E74", Offset = "0x1321E74", Length = "0x5C")]
	[Token(Token = "0x60000A1")]
	public override void set_PreserveReferencesHandling(PreserveReferencesHandling value) { }

	[Address(RVA = "0x1321ED0", Offset = "0x1321ED0", Length = "0x5C")]
	[Token(Token = "0x60000A2")]
	public override void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	[Address(RVA = "0x1321CC4", Offset = "0x1321CC4", Length = "0x70")]
	[NullableContext(2)]
	[Token(Token = "0x600009A")]
	public override void set_ReferenceResolver(IReferenceResolver value) { }

	[Address(RVA = "0x1321D34", Offset = "0x1321D34", Length = "0x70")]
	[Token(Token = "0x600009B")]
	public override void set_SerializationBinder(ISerializationBinder value) { }

	[Address(RVA = "0x1321DAC", Offset = "0x1321DAC", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x600009D")]
	public override void set_TraceWriter(ITraceWriter value) { }

	[Address(RVA = "0x1321E18", Offset = "0x1321E18", Length = "0x5C")]
	[Token(Token = "0x60000A0")]
	public override void set_TypeNameAssemblyFormatHandling(TypeNameAssemblyFormatHandling value) { }

	[Address(RVA = "0x1321DBC", Offset = "0x1321DBC", Length = "0x5C")]
	[Token(Token = "0x600009F")]
	public override void set_TypeNameHandling(TypeNameHandling value) { }

	[Address(RVA = "0x1323B14", Offset = "0x1323B14", Length = "0x920")]
	[NullableContext(2)]
	[Token(Token = "0x60000BC")]
	internal void SetupReader(JsonReader reader, out CultureInfo previousCulture, out Nullable<DateTimeZoneHandling>& previousDateTimeZoneHandling, out Nullable<DateParseHandling>& previousDateParseHandling, out Nullable<FloatParseHandling>& previousFloatParseHandling, out Nullable<Int32>& previousMaxDepth, out string previousDateFormatString) { }

}

