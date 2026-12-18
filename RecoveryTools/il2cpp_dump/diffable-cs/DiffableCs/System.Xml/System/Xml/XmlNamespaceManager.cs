namespace System.Xml;

[Token(Token = "0x20000DD")]
public class XmlNamespaceManager : IXmlNamespaceResolver, IEnumerable
{
	[Token(Token = "0x20000DE")]
	private struct NamespaceDeclaration
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000586")]
		public string prefix; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000587")]
		public string uri; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000588")]
		public int scopeId; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000589")]
		public int previousNsIndex; //Field offset: 0x14

		[Address(RVA = "0x165B068", Offset = "0x165B068", Length = "0xC")]
		[Token(Token = "0x6000B70")]
		public void Set(string prefix, string uri, int scopeId, int previousNsIndex) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400057E")]
	private NamespaceDeclaration[] nsdecls; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400057F")]
	private int lastDecl; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000580")]
	private XmlNameTable nameTable; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000581")]
	private int scopeId; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000582")]
	private Dictionary<String, Int32> hashTable; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000583")]
	private bool useHashtable; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000584")]
	private string xml; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000585")]
	private string xmlNs; //Field offset: 0x48

	[Token(Token = "0x170002DD")]
	public override string DefaultNamespace
	{
		[Address(RVA = "0x165B07C", Offset = "0x165B07C", Length = "0x40")]
		[Token(Token = "0x6000B66")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170002DC")]
	public override XmlNameTable NameTable
	{
		[Address(RVA = "0x165B074", Offset = "0x165B074", Length = "0x8")]
		[Token(Token = "0x6000B65")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x165AEAC", Offset = "0x165AEAC", Length = "0x8")]
	[Token(Token = "0x6000B63")]
	internal XmlNamespaceManager() { }

	[Address(RVA = "0x165AEB4", Offset = "0x165AEB4", Length = "0x1B4")]
	[Token(Token = "0x6000B64")]
	public XmlNamespaceManager(XmlNameTable nameTable) { }

	[Address(RVA = "0x165B1B4", Offset = "0x165B1B4", Length = "0x3A8")]
	[Token(Token = "0x6000B69")]
	public override void AddNamespace(string prefix, string uri) { }

	[Address(RVA = "0x165B07C", Offset = "0x165B07C", Length = "0x40")]
	[Token(Token = "0x6000B66")]
	public override string get_DefaultNamespace() { }

	[Address(RVA = "0x165B074", Offset = "0x165B074", Length = "0x8")]
	[Token(Token = "0x6000B65")]
	public override XmlNameTable get_NameTable() { }

	[Address(RVA = "0x165B828", Offset = "0x165B828", Length = "0x178")]
	[Token(Token = "0x6000B6B")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x165B9A0", Offset = "0x165B9A0", Length = "0x1BC")]
	[Token(Token = "0x6000B6C")]
	public override IDictionary<String, String> GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x165BB5C", Offset = "0x165BB5C", Length = "0x4C")]
	[Token(Token = "0x6000B6D")]
	public override string LookupNamespace(string prefix) { }

	[Address(RVA = "0x165B55C", Offset = "0x165B55C", Length = "0x194")]
	[Token(Token = "0x6000B6E")]
	private int LookupNamespaceDecl(string prefix) { }

	[Address(RVA = "0x165BBA8", Offset = "0x165BBA8", Length = "0xC4")]
	[Token(Token = "0x6000B6F")]
	public override string LookupPrefix(string uri) { }

	[Address(RVA = "0x165B0CC", Offset = "0x165B0CC", Length = "0xE8")]
	[Token(Token = "0x6000B68")]
	public override bool PopScope() { }

	[Address(RVA = "0x165B0BC", Offset = "0x165B0BC", Length = "0x10")]
	[Token(Token = "0x6000B67")]
	public override void PushScope() { }

	[Address(RVA = "0x165B6F0", Offset = "0x165B6F0", Length = "0x138")]
	[Token(Token = "0x6000B6A")]
	public override void RemoveNamespace(string prefix, string uri) { }

}

