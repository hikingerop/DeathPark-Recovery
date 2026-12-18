namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x200002A")]
public class JsonSerializerSettings
{
	[Token(Token = "0x400009E")]
	internal static readonly StreamingContext DefaultContext; //Field offset: 0x0
	[Nullable(1)]
	[Token(Token = "0x400009F")]
	internal static readonly CultureInfo DefaultCulture; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000A0")]
	internal Nullable<Formatting> _formatting; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A1")]
	internal Nullable<DateFormatHandling> _dateFormatHandling; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000A2")]
	internal Nullable<DateTimeZoneHandling> _dateTimeZoneHandling; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000A3")]
	internal Nullable<DateParseHandling> _dateParseHandling; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000A4")]
	internal Nullable<FloatFormatHandling> _floatFormatHandling; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000A5")]
	internal Nullable<FloatParseHandling> _floatParseHandling; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000A6")]
	internal Nullable<StringEscapeHandling> _stringEscapeHandling; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000A7")]
	internal CultureInfo _culture; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000A8")]
	internal Nullable<Boolean> _checkAdditionalContent; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40000A9")]
	internal Nullable<Int32> _maxDepth; //Field offset: 0x54
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40000AA")]
	internal bool _maxDepthSet; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000AB")]
	internal string _dateFormatString; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000AC")]
	internal bool _dateFormatStringSet; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40000AD")]
	internal Nullable<TypeNameAssemblyFormatHandling> _typeNameAssemblyFormatHandling; //Field offset: 0x6C
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40000AE")]
	internal Nullable<DefaultValueHandling> _defaultValueHandling; //Field offset: 0x74
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40000AF")]
	internal Nullable<PreserveReferencesHandling> _preserveReferencesHandling; //Field offset: 0x7C
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40000B0")]
	internal Nullable<NullValueHandling> _nullValueHandling; //Field offset: 0x84
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40000B1")]
	internal Nullable<ObjectCreationHandling> _objectCreationHandling; //Field offset: 0x8C
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40000B2")]
	internal Nullable<MissingMemberHandling> _missingMemberHandling; //Field offset: 0x94
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40000B3")]
	internal Nullable<ReferenceLoopHandling> _referenceLoopHandling; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000B4")]
	internal Nullable<StreamingContext> _context; //Field offset: 0xA8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40000B5")]
	internal Nullable<ConstructorHandling> _constructorHandling; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40000B6")]
	internal Nullable<TypeNameHandling> _typeNameHandling; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40000B7")]
	internal Nullable<MetadataPropertyHandling> _metadataPropertyHandling; //Field offset: 0xD0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD8")]
	[Nullable(1)]
	[Token(Token = "0x40000B8")]
	private IList<JsonConverter> <Converters>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40000B9")]
	private IContractResolver <ContractResolver>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40000BA")]
	private IEqualityComparer <EqualityComparer>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40000BB")]
	private Func<IReferenceResolver> <ReferenceResolverProvider>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40000BC")]
	private ITraceWriter <TraceWriter>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40000BD")]
	private ISerializationBinder <SerializationBinder>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[FieldOffset(Offset = "0x108")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40000BE")]
	private EventHandler<ErrorEventArgs> <Error>k__BackingField; //Field offset: 0x108

	[Token(Token = "0x17000040")]
	public ConstructorHandling ConstructorHandling
	{
		[Address(RVA = "0x1323684", Offset = "0x1323684", Length = "0xC0")]
		[Token(Token = "0x60000D0")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000047")]
	public StreamingContext Context
	{
		[Address(RVA = "0x1323744", Offset = "0x1323744", Length = "0x148")]
		[Token(Token = "0x60000D7")]
		 get { } //Length: 328
	}

	[Token(Token = "0x17000041")]
	public IContractResolver ContractResolver
	{
		[Address(RVA = "0x1325FA8", Offset = "0x1325FA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D1")]
		 get { } //Length: 8
	}

	[Nullable(1)]
	[Token(Token = "0x1700003B")]
	public IList<JsonConverter> Converters
	{
		[Address(RVA = "0x1325FA0", Offset = "0x1325FA0", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x60000CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public DefaultValueHandling DefaultValueHandling
	{
		[Address(RVA = "0x13235C4", Offset = "0x13235C4", Length = "0xC0")]
		[Token(Token = "0x60000CA")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000042")]
	public IEqualityComparer EqualityComparer
	{
		[Address(RVA = "0x1325FB0", Offset = "0x1325FB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D2")]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x17000046")]
	public EventHandler<ErrorEventArgs> Error
	{
		[Address(RVA = "0x1325FD0", Offset = "0x1325FD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public MetadataPropertyHandling MetadataPropertyHandling
	{
		[Address(RVA = "0x1323084", Offset = "0x1323084", Length = "0xC0")]
		[Token(Token = "0x60000CE")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000037")]
	public MissingMemberHandling MissingMemberHandling
	{
		[Address(RVA = "0x1323384", Offset = "0x1323384", Length = "0xC0")]
		[Token(Token = "0x60000C7")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000039")]
	public NullValueHandling NullValueHandling
	{
		[Address(RVA = "0x1323504", Offset = "0x1323504", Length = "0xC0")]
		[Token(Token = "0x60000C9")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000038")]
	public ObjectCreationHandling ObjectCreationHandling
	{
		[Address(RVA = "0x1323444", Offset = "0x1323444", Length = "0xC0")]
		[Token(Token = "0x60000C8")]
		 get { } //Length: 192
	}

	[Token(Token = "0x1700003C")]
	public PreserveReferencesHandling PreserveReferencesHandling
	{
		[Address(RVA = "0x1323204", Offset = "0x1323204", Length = "0xC0")]
		[Token(Token = "0x60000CC")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000036")]
	public ReferenceLoopHandling ReferenceLoopHandling
	{
		[Address(RVA = "0x13232C4", Offset = "0x13232C4", Length = "0xC0")]
		[Token(Token = "0x60000C6")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000043")]
	public Func<IReferenceResolver> ReferenceResolverProvider
	{
		[Address(RVA = "0x1325FB8", Offset = "0x1325FB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000045")]
	public ISerializationBinder SerializationBinder
	{
		[Address(RVA = "0x1325FC8", Offset = "0x1325FC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000044")]
	public ITraceWriter TraceWriter
	{
		[Address(RVA = "0x1325FC0", Offset = "0x1325FC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003F")]
	public TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
	{
		[Address(RVA = "0x1323144", Offset = "0x1323144", Length = "0xC0")]
		[Token(Token = "0x60000CF")]
		 get { } //Length: 192
	}

	[Token(Token = "0x1700003D")]
	public TypeNameHandling TypeNameHandling
	{
		[Address(RVA = "0x1322FC4", Offset = "0x1322FC4", Length = "0xC0")]
		[Token(Token = "0x60000CD")]
		 get { } //Length: 192
	}

	[Address(RVA = "0x1325FD8", Offset = "0x1325FD8", Length = "0x80")]
	[Token(Token = "0x60000D8")]
	private static JsonSerializerSettings() { }

	[Address(RVA = "0x1323684", Offset = "0x1323684", Length = "0xC0")]
	[Token(Token = "0x60000D0")]
	public ConstructorHandling get_ConstructorHandling() { }

	[Address(RVA = "0x1323744", Offset = "0x1323744", Length = "0x148")]
	[Token(Token = "0x60000D7")]
	public StreamingContext get_Context() { }

	[Address(RVA = "0x1325FA8", Offset = "0x1325FA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D1")]
	public IContractResolver get_ContractResolver() { }

	[Address(RVA = "0x1325FA0", Offset = "0x1325FA0", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(1)]
	[Token(Token = "0x60000CB")]
	public IList<JsonConverter> get_Converters() { }

	[Address(RVA = "0x13235C4", Offset = "0x13235C4", Length = "0xC0")]
	[Token(Token = "0x60000CA")]
	public DefaultValueHandling get_DefaultValueHandling() { }

	[Address(RVA = "0x1325FB0", Offset = "0x1325FB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D2")]
	public IEqualityComparer get_EqualityComparer() { }

	[Address(RVA = "0x1325FD0", Offset = "0x1325FD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D6")]
	public EventHandler<ErrorEventArgs> get_Error() { }

	[Address(RVA = "0x1323084", Offset = "0x1323084", Length = "0xC0")]
	[Token(Token = "0x60000CE")]
	public MetadataPropertyHandling get_MetadataPropertyHandling() { }

	[Address(RVA = "0x1323384", Offset = "0x1323384", Length = "0xC0")]
	[Token(Token = "0x60000C7")]
	public MissingMemberHandling get_MissingMemberHandling() { }

	[Address(RVA = "0x1323504", Offset = "0x1323504", Length = "0xC0")]
	[Token(Token = "0x60000C9")]
	public NullValueHandling get_NullValueHandling() { }

	[Address(RVA = "0x1323444", Offset = "0x1323444", Length = "0xC0")]
	[Token(Token = "0x60000C8")]
	public ObjectCreationHandling get_ObjectCreationHandling() { }

	[Address(RVA = "0x1323204", Offset = "0x1323204", Length = "0xC0")]
	[Token(Token = "0x60000CC")]
	public PreserveReferencesHandling get_PreserveReferencesHandling() { }

	[Address(RVA = "0x13232C4", Offset = "0x13232C4", Length = "0xC0")]
	[Token(Token = "0x60000C6")]
	public ReferenceLoopHandling get_ReferenceLoopHandling() { }

	[Address(RVA = "0x1325FB8", Offset = "0x1325FB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D3")]
	public Func<IReferenceResolver> get_ReferenceResolverProvider() { }

	[Address(RVA = "0x1325FC8", Offset = "0x1325FC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D5")]
	public ISerializationBinder get_SerializationBinder() { }

	[Address(RVA = "0x1325FC0", Offset = "0x1325FC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D4")]
	public ITraceWriter get_TraceWriter() { }

	[Address(RVA = "0x1323144", Offset = "0x1323144", Length = "0xC0")]
	[Token(Token = "0x60000CF")]
	public TypeNameAssemblyFormatHandling get_TypeNameAssemblyFormatHandling() { }

	[Address(RVA = "0x1322FC4", Offset = "0x1322FC4", Length = "0xC0")]
	[Token(Token = "0x60000CD")]
	public TypeNameHandling get_TypeNameHandling() { }

}

