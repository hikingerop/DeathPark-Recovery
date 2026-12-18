namespace System.Runtime.Serialization.Formatters.Binary;

[ComVisible(True)]
[Token(Token = "0x20003FA")]
public sealed class BinaryFormatter
{
	[Token(Token = "0x4000FF8")]
	private static Dictionary<Type, TypeInformation> typeNameCache; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000FF1")]
	internal ISurrogateSelector m_surrogates; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000FF2")]
	internal StreamingContext m_context; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000FF3")]
	internal SerializationBinder m_binder; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000FF4")]
	internal FormatterTypeStyle m_typeFormat; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000FF5")]
	internal FormatterAssemblyStyle m_assemblyFormat; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000FF6")]
	internal TypeFilterLevel m_securityLevel; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000FF7")]
	internal Object[] m_crossAppDomainArray; //Field offset: 0x40

	[Token(Token = "0x170003D9")]
	public FormatterAssemblyStyle AssemblyFormat
	{
		[Address(RVA = "0x11C84F8", Offset = "0x11C84F8", Length = "0x8")]
		[Token(Token = "0x6001E54")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003DB")]
	public override SerializationBinder Binder
	{
		[Address(RVA = "0x11C8508", Offset = "0x11C8508", Length = "0x8")]
		[Token(Token = "0x6001E56")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003DA")]
	public override ISurrogateSelector SurrogateSelector
	{
		[Address(RVA = "0x11C8500", Offset = "0x11C8500", Length = "0x8")]
		[Token(Token = "0x6001E55")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11C96C8", Offset = "0x11C96C8", Length = "0x8C")]
	[Token(Token = "0x6001E60")]
	private static BinaryFormatter() { }

	[Address(RVA = "0x11C8510", Offset = "0x11C8510", Length = "0x3C")]
	[Token(Token = "0x6001E57")]
	public BinaryFormatter() { }

	[Address(RVA = "0x11C854C", Offset = "0x11C854C", Length = "0x4C")]
	[Token(Token = "0x6001E58")]
	public BinaryFormatter(ISurrogateSelector selector, StreamingContext context) { }

	[Address(RVA = "0x11C8598", Offset = "0x11C8598", Length = "0xC")]
	[Token(Token = "0x6001E59")]
	public override object Deserialize(Stream serializationStream) { }

	[Address(RVA = "0x11C85AC", Offset = "0x11C85AC", Length = "0x228")]
	[Token(Token = "0x6001E5A")]
	internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck) { }

	[Address(RVA = "0x11C85A4", Offset = "0x11C85A4", Length = "0x8")]
	[Token(Token = "0x6001E5B")]
	public override object Deserialize(Stream serializationStream, HeaderHandler handler) { }

	[Address(RVA = "0x11C9438", Offset = "0x11C9438", Length = "0x254")]
	[Token(Token = "0x6001E5F")]
	internal static TypeInformation GetTypeInformation(Type type) { }

	[Address(RVA = "0x11C8CE4", Offset = "0x11C8CE4", Length = "0xC")]
	[Token(Token = "0x6001E5C")]
	public override void Serialize(Stream serializationStream, object graph) { }

	[Address(RVA = "0x11C8CF0", Offset = "0x11C8CF0", Length = "0x8")]
	[Token(Token = "0x6001E5D")]
	public override void Serialize(Stream serializationStream, object graph, Header[] headers) { }

	[Address(RVA = "0x11C8CF8", Offset = "0x11C8CF8", Length = "0x1D4")]
	[Token(Token = "0x6001E5E")]
	internal void Serialize(Stream serializationStream, object graph, Header[] headers, bool fCheck) { }

	[Address(RVA = "0x11C84F8", Offset = "0x11C84F8", Length = "0x8")]
	[Token(Token = "0x6001E54")]
	public void set_AssemblyFormat(FormatterAssemblyStyle value) { }

	[Address(RVA = "0x11C8508", Offset = "0x11C8508", Length = "0x8")]
	[Token(Token = "0x6001E56")]
	public override void set_Binder(SerializationBinder value) { }

	[Address(RVA = "0x11C8500", Offset = "0x11C8500", Length = "0x8")]
	[Token(Token = "0x6001E55")]
	public override void set_SurrogateSelector(ISurrogateSelector value) { }

}

