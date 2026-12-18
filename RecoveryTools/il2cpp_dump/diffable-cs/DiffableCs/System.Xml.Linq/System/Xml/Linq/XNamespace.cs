namespace System.Xml.Linq;

[Token(Token = "0x200001D")]
public sealed class XNamespace
{
	[Token(Token = "0x4000048")]
	private static XHashtable<WeakReference> s_namespaces; //Field offset: 0x0
	[Token(Token = "0x4000049")]
	private static WeakReference s_refNone; //Field offset: 0x8
	[Token(Token = "0x400004A")]
	private static WeakReference s_refXml; //Field offset: 0x10
	[Token(Token = "0x400004B")]
	private static WeakReference s_refXmlns; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004C")]
	private string _namespaceName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004D")]
	private int _hashCode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400004E")]
	private XHashtable<XName> _names; //Field offset: 0x20

	[Token(Token = "0x17000020")]
	public string NamespaceName
	{
		[Address(RVA = "0x154A804", Offset = "0x154A804", Length = "0x8")]
		[Token(Token = "0x60000A6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	public static XNamespace None
	{
		[Address(RVA = "0x154A5EC", Offset = "0x154A5EC", Length = "0x5C")]
		[Token(Token = "0x60000A9")]
		 get { } //Length: 92
	}

	[Token(Token = "0x17000022")]
	public static XNamespace Xml
	{
		[Address(RVA = "0x154A8F4", Offset = "0x154A8F4", Length = "0x60")]
		[Token(Token = "0x60000AA")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000023")]
	public static XNamespace Xmlns
	{
		[Address(RVA = "0x154A954", Offset = "0x154A954", Length = "0x60")]
		[Token(Token = "0x60000AB")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x154A708", Offset = "0x154A708", Length = "0xFC")]
	[Token(Token = "0x60000A5")]
	internal XNamespace(string namespaceName) { }

	[Address(RVA = "0x154A814", Offset = "0x154A814", Length = "0xE0")]
	[Token(Token = "0x60000B6")]
	private static XNamespace EnsureNamespace(ref WeakReference refNmsp, string namespaceName) { }

	[Address(RVA = "0x154A9C0", Offset = "0x154A9C0", Length = "0xC")]
	[Token(Token = "0x60000AE")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x154A9E0", Offset = "0x154A9E0", Length = "0x14")]
	[Token(Token = "0x60000B4")]
	private static string ExtractLocalName(XName n) { }

	[Address(RVA = "0x154A9F4", Offset = "0x154A9F4", Length = "0x78")]
	[Token(Token = "0x60000B5")]
	private static string ExtractNamespace(WeakReference r) { }

	[Address(RVA = "0x1549304", Offset = "0x1549304", Length = "0x5C")]
	[Token(Token = "0x60000AC")]
	public static XNamespace Get(string namespaceName) { }

	[Address(RVA = "0x154A1DC", Offset = "0x154A1DC", Length = "0x300")]
	[Token(Token = "0x60000B3")]
	internal static XNamespace Get(string namespaceName, int index, int count) { }

	[Address(RVA = "0x154A804", Offset = "0x154A804", Length = "0x8")]
	[Token(Token = "0x60000A6")]
	public string get_NamespaceName() { }

	[Address(RVA = "0x154A5EC", Offset = "0x154A5EC", Length = "0x5C")]
	[Token(Token = "0x60000A9")]
	public static XNamespace get_None() { }

	[Address(RVA = "0x154A8F4", Offset = "0x154A8F4", Length = "0x60")]
	[Token(Token = "0x60000AA")]
	public static XNamespace get_Xml() { }

	[Address(RVA = "0x154A954", Offset = "0x154A954", Length = "0x60")]
	[Token(Token = "0x60000AB")]
	public static XNamespace get_Xmlns() { }

	[Address(RVA = "0x154A9CC", Offset = "0x154A9CC", Length = "0x8")]
	[Token(Token = "0x60000AF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1547200", Offset = "0x1547200", Length = "0x5C")]
	[Token(Token = "0x60000A7")]
	public XName GetName(string localName) { }

	[Address(RVA = "0x154A4DC", Offset = "0x154A4DC", Length = "0x110")]
	[Token(Token = "0x60000B2")]
	internal XName GetName(string localName, int index, int count) { }

	[Address(RVA = "0x1548530", Offset = "0x1548530", Length = "0xC")]
	[Token(Token = "0x60000B0")]
	public static bool op_Equality(XNamespace left, XNamespace right) { }

	[Address(RVA = "0x154A9B4", Offset = "0x154A9B4", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x60000AD")]
	public static XNamespace op_Implicit(string namespaceName) { }

	[Address(RVA = "0x154A9D4", Offset = "0x154A9D4", Length = "0xC")]
	[Token(Token = "0x60000B1")]
	public static bool op_Inequality(XNamespace left, XNamespace right) { }

	[Address(RVA = "0x154A80C", Offset = "0x154A80C", Length = "0x8")]
	[Token(Token = "0x60000A8")]
	public virtual string ToString() { }

}

