namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x2000402")]
internal sealed class ObjectReader
{
	[Token(Token = "0x2000404")]
	public sealed class TopLevelAssemblyTypeResolver
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400105B")]
		private Assembly m_topLevelAssembly; //Field offset: 0x10

		[Address(RVA = "0x11D0368", Offset = "0x11D0368", Length = "0x28")]
		[Token(Token = "0x6001EE2")]
		public TopLevelAssemblyTypeResolver(Assembly topLevelAssembly) { }

		[Address(RVA = "0x11D0390", Offset = "0x11D0390", Length = "0x68")]
		[Token(Token = "0x6001EE3")]
		public Type ResolveType(Assembly assembly, string simpleTypeName, bool ignoreCase) { }

	}

	[Token(Token = "0x2000403")]
	public class TypeNAssembly
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001059")]
		public Type type; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400105A")]
		public string assemblyName; //Field offset: 0x18

		[Address(RVA = "0x11D0360", Offset = "0x11D0360", Length = "0x8")]
		[Token(Token = "0x6001EE1")]
		public TypeNAssembly() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001041")]
	internal Stream m_stream; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001042")]
	internal ISurrogateSelector m_surrogates; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001043")]
	internal StreamingContext m_context; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001044")]
	internal ObjectManager m_objectManager; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001045")]
	internal InternalFE formatterEnums; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001046")]
	internal SerializationBinder m_binder; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001047")]
	internal long topId; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001048")]
	internal bool bSimpleAssembly; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001049")]
	internal object handlerObject; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400104A")]
	internal object m_topObject; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400104B")]
	internal Header[] headers; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400104C")]
	internal HeaderHandler handler; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400104D")]
	internal SerObjectInfoInit serObjectInfoInit; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400104E")]
	internal IFormatterConverter m_formatterConverter; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400104F")]
	internal SerStack stack; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4001050")]
	private SerStack valueFixupStack; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4001051")]
	internal Object[] crossAppDomainArray; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4001052")]
	private bool bFullDeserialization; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA1")]
	[Token(Token = "0x4001053")]
	private bool bOldFormatDetected; //Field offset: 0xA1
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4001054")]
	private IntSizedArray valTypeObjectIdTable; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4001055")]
	private NameCache typeCache; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4001056")]
	private string previousAssemblyString; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4001057")]
	private string previousName; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4001058")]
	private Type previousType; //Field offset: 0xC8

	[Token(Token = "0x170003E0")]
	internal object TopObject
	{
		[Address(RVA = "0x11CD418", Offset = "0x11CD418", Length = "0x8")]
		[Token(Token = "0x6001EC1")]
		internal get { } //Length: 8
		[Address(RVA = "0x11CD420", Offset = "0x11CD420", Length = "0x14")]
		[Token(Token = "0x6001EC2")]
		internal set { } //Length: 20
	}

	[Token(Token = "0x170003DF")]
	private SerStack ValueFixupStack
	{
		[Address(RVA = "0x11CD39C", Offset = "0x11CD39C", Length = "0x7C")]
		[Token(Token = "0x6001EC0")]
		private get { } //Length: 124
	}

	[Address(RVA = "0x11C87D4", Offset = "0x11C87D4", Length = "0x108")]
	[Token(Token = "0x6001EC3")]
	internal ObjectReader(Stream stream, ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder) { }

	[Address(RVA = "0x11CFC4C", Offset = "0x11CFC4C", Length = "0x58")]
	[Token(Token = "0x6001EDB")]
	internal Type Bind(string assemblyString, string typeString) { }

	[Address(RVA = "0x11CDA6C", Offset = "0x11CDA6C", Length = "0x130")]
	[Token(Token = "0x6001EC6")]
	private void CheckSerializable(Type t) { }

	[Address(RVA = "0x11D0220", Offset = "0x11D0220", Length = "0x140")]
	[Token(Token = "0x6001EE0")]
	private static void CheckTypeForwardedTo(Assembly sourceAssembly, Assembly destAssembly, Type resolvedType) { }

	[Address(RVA = "0x11C6828", Offset = "0x11C6828", Length = "0x40")]
	[Token(Token = "0x6001ECA")]
	internal ReadObjectInfo CreateReadObjectInfo(Type objectType, String[] memberNames, Type[] memberTypes) { }

	[Address(RVA = "0x11C603C", Offset = "0x11C603C", Length = "0x30")]
	[Token(Token = "0x6001EC9")]
	internal ReadObjectInfo CreateReadObjectInfo(Type objectType) { }

	[Address(RVA = "0x11CDCA0", Offset = "0x11CDCA0", Length = "0x30")]
	[Token(Token = "0x6001EC8")]
	internal object CrossAppDomainArray(int index) { }

	[Address(RVA = "0x11C89E0", Offset = "0x11C89E0", Length = "0x304")]
	[Token(Token = "0x6001EC4")]
	internal object Deserialize(HeaderHandler handler, __BinaryParser serParser, bool fCheck) { }

	[Address(RVA = "0x11CFCA4", Offset = "0x11CFCA4", Length = "0x2EC")]
	[Token(Token = "0x6001EDC")]
	internal Type FastBindToType(string assemblyName, string typeName) { }

	[Address(RVA = "0x11CD418", Offset = "0x11CD418", Length = "0x8")]
	[Token(Token = "0x6001EC1")]
	internal object get_TopObject() { }

	[Address(RVA = "0x11CD39C", Offset = "0x11CD39C", Length = "0x7C")]
	[Token(Token = "0x6001EC0")]
	private SerStack get_ValueFixupStack() { }

	[Address(RVA = "0x11CFB64", Offset = "0x11CFB64", Length = "0xE8")]
	[Token(Token = "0x6001EDA")]
	internal long GetId(long objectId) { }

	[Address(RVA = "0x11CFFF0", Offset = "0x11CFFF0", Length = "0x230")]
	[Token(Token = "0x6001EDE")]
	private static void GetSimplyNamedTypeFromAssembly(Assembly assm, string typeName, ref Type type) { }

	[Address(RVA = "0x11C3288", Offset = "0x11C3288", Length = "0x1A0")]
	[Token(Token = "0x6001EDF")]
	internal Type GetType(BinaryAssemblyInfo assemblyInfo, string name) { }

	[Address(RVA = "0x11CD998", Offset = "0x11CD998", Length = "0xD4")]
	[Token(Token = "0x6001EC5")]
	private bool HasSurrogate(Type t) { }

	[Address(RVA = "0x11CDB9C", Offset = "0x11CDB9C", Length = "0x104")]
	[Token(Token = "0x6001EC7")]
	private void InitFullDeserialization() { }

	[Address(RVA = "0x11CF1A4", Offset = "0x11CF1A4", Length = "0xCC")]
	[Token(Token = "0x6001ED2")]
	private void NextRectangleMap(ParseRecord pr) { }

	[Address(RVA = "0x11CDCD0", Offset = "0x11CDCD0", Length = "0x16C")]
	[Token(Token = "0x6001ECB")]
	internal void Parse(ParseRecord pr) { }

	[Address(RVA = "0x11CEB3C", Offset = "0x11CEB3C", Length = "0x660")]
	[Token(Token = "0x6001ED1")]
	private void ParseArray(ParseRecord pr) { }

	[Address(RVA = "0x11CF270", Offset = "0x11CF270", Length = "0x78C")]
	[Token(Token = "0x6001ED3")]
	private void ParseArrayMember(ParseRecord pr) { }

	[Address(RVA = "0x11CFA34", Offset = "0x11CFA34", Length = "0x20")]
	[Token(Token = "0x6001ED4")]
	private void ParseArrayMemberEnd(ParseRecord pr) { }

	[Address(RVA = "0x11CE940", Offset = "0x11CE940", Length = "0x1FC")]
	[Token(Token = "0x6001ECC")]
	private void ParseError(ParseRecord processing, ParseRecord onStack) { }

	[Address(RVA = "0x11CE3A8", Offset = "0x11CE3A8", Length = "0x4D0")]
	[Token(Token = "0x6001ED5")]
	private void ParseMember(ParseRecord pr) { }

	[Address(RVA = "0x11CE878", Offset = "0x11CE878", Length = "0xC8")]
	[Token(Token = "0x6001ED6")]
	private void ParseMemberEnd(ParseRecord pr) { }

	[Address(RVA = "0x11CDE6C", Offset = "0x11CDE6C", Length = "0x314")]
	[Token(Token = "0x6001ECF")]
	private void ParseObject(ParseRecord pr) { }

	[Address(RVA = "0x11CE180", Offset = "0x11CE180", Length = "0x228")]
	[Token(Token = "0x6001ED0")]
	private void ParseObjectEnd(ParseRecord pr) { }

	[Address(RVA = "0x11CDE3C", Offset = "0x11CDE3C", Length = "0x18")]
	[Token(Token = "0x6001ECD")]
	private void ParseSerializedStreamHeader(ParseRecord pr) { }

	[Address(RVA = "0x11CDE54", Offset = "0x11CDE54", Length = "0x18")]
	[Token(Token = "0x6001ECE")]
	private void ParseSerializedStreamHeaderEnd(ParseRecord pr) { }

	[Address(RVA = "0x11CF9FC", Offset = "0x11CF9FC", Length = "0x38")]
	[Token(Token = "0x6001ED7")]
	private void ParseString(ParseRecord pr, ParseRecord parentPr) { }

	[Address(RVA = "0x11CF19C", Offset = "0x11CF19C", Length = "0x8")]
	[Token(Token = "0x6001ED8")]
	private void RegisterObject(object obj, ParseRecord pr, ParseRecord objectPr) { }

	[Address(RVA = "0x11CFA54", Offset = "0x11CFA54", Length = "0x110")]
	[Token(Token = "0x6001ED9")]
	private void RegisterObject(object obj, ParseRecord pr, ParseRecord objectPr, bool bIsString) { }

	[Address(RVA = "0x11CFF90", Offset = "0x11CFF90", Length = "0x60")]
	[Token(Token = "0x6001EDD")]
	private static Assembly ResolveSimpleAssemblyName(AssemblyName assemblyName) { }

	[Address(RVA = "0x11CD420", Offset = "0x11CD420", Length = "0x14")]
	[Token(Token = "0x6001EC2")]
	internal void set_TopObject(object value) { }

}

