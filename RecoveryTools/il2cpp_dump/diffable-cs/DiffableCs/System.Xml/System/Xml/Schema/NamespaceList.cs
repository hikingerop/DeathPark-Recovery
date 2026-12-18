namespace System.Xml.Schema;

[Token(Token = "0x20001CB")]
internal class NamespaceList
{
	[Token(Token = "0x20001CC")]
	internal enum ListType
	{
		Any = 0,
		Other = 1,
		Set = 2,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000888")]
	private ListType type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000889")]
	private Hashtable set; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400088A")]
	private string targetNamespace; //Field offset: 0x20

	[Token(Token = "0x170004D0")]
	public ICollection Enumerate
	{
		[Address(RVA = "0x1568B10", Offset = "0x1568B10", Length = "0x64")]
		[Token(Token = "0x60011A8")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170004CF")]
	public string Excluded
	{
		[Address(RVA = "0x1568B08", Offset = "0x1568B08", Length = "0x8")]
		[Token(Token = "0x60011A7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004CE")]
	public ListType Type
	{
		[Address(RVA = "0x1568B00", Offset = "0x1568B00", Length = "0x8")]
		[Token(Token = "0x60011A6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x156873C", Offset = "0x156873C", Length = "0x8")]
	[Token(Token = "0x60011A3")]
	public NamespaceList() { }

	[Address(RVA = "0x1568744", Offset = "0x1568744", Length = "0x290")]
	[Token(Token = "0x60011A4")]
	public NamespaceList(string namespaces, string targetNamespace) { }

	[Address(RVA = "0x1568B74", Offset = "0x1568B74", Length = "0x84")]
	[Token(Token = "0x60011A9")]
	public override bool Allows(string ns) { }

	[Address(RVA = "0x1568BF8", Offset = "0x1568BF8", Length = "0x1C")]
	[Token(Token = "0x60011AA")]
	public bool Allows(XmlQualifiedName qname) { }

	[Address(RVA = "0x15689D4", Offset = "0x15689D4", Length = "0x12C")]
	[Token(Token = "0x60011A5")]
	public NamespaceList Clone() { }

	[Address(RVA = "0x1569984", Offset = "0x1569984", Length = "0x140")]
	[Token(Token = "0x60011AE")]
	private NamespaceList CompareSetToOther(NamespaceList other) { }

	[Address(RVA = "0x1568B10", Offset = "0x1568B10", Length = "0x64")]
	[Token(Token = "0x60011A8")]
	public ICollection get_Enumerate() { }

	[Address(RVA = "0x1568B08", Offset = "0x1568B08", Length = "0x8")]
	[Token(Token = "0x60011A7")]
	public string get_Excluded() { }

	[Address(RVA = "0x1568B00", Offset = "0x1568B00", Length = "0x8")]
	[Token(Token = "0x60011A6")]
	public ListType get_Type() { }

	[Address(RVA = "0x1569AC4", Offset = "0x1569AC4", Length = "0x524")]
	[Token(Token = "0x60011AF")]
	public static NamespaceList Intersection(NamespaceList o1, NamespaceList o2, bool v1Compat) { }

	[Address(RVA = "0x15690B4", Offset = "0x15690B4", Length = "0x3A0")]
	[Token(Token = "0x60011AC")]
	public static bool IsSubset(NamespaceList sub, NamespaceList super) { }

	[Address(RVA = "0x1569FE8", Offset = "0x1569FE8", Length = "0x60")]
	[Token(Token = "0x60011B0")]
	private void RemoveNamespace(string tns) { }

	[Address(RVA = "0x1568C14", Offset = "0x1568C14", Length = "0x4A0")]
	[Token(Token = "0x60011AB")]
	public virtual string ToString() { }

	[Address(RVA = "0x1569454", Offset = "0x1569454", Length = "0x530")]
	[Token(Token = "0x60011AD")]
	public static NamespaceList Union(NamespaceList o1, NamespaceList o2, bool v1Compat) { }

}

