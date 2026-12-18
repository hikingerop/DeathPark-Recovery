namespace System.Xml.Schema;

[DefaultMember("Item")]
[Token(Token = "0x200015E")]
internal class SymbolsDictionary
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000752")]
	private int last; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000753")]
	private Hashtable names; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000754")]
	private Hashtable wildcards; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000755")]
	private ArrayList particles; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000756")]
	private object particleLast; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000757")]
	private bool isUpaEnforced; //Field offset: 0x38

	[Token(Token = "0x170003E3")]
	public int Count
	{
		[Address(RVA = "0x1691A90", Offset = "0x1691A90", Length = "0xC")]
		[Token(Token = "0x6000EE7")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170003E4")]
	public bool IsUpaEnforced
	{
		[Address(RVA = "0x1691A9C", Offset = "0x1691A9C", Length = "0x8")]
		[Token(Token = "0x6000EE8")]
		 get { } //Length: 8
		[Address(RVA = "0x1691AA4", Offset = "0x1691AA4", Length = "0x8")]
		[Token(Token = "0x6000EE9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003E5")]
	public int Item
	{
		[Address(RVA = "0x1692780", Offset = "0x1692780", Length = "0x94")]
		[Token(Token = "0x6000EEE")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x16919F0", Offset = "0x16919F0", Length = "0xA0")]
	[Token(Token = "0x6000EE6")]
	public SymbolsDictionary() { }

	[Address(RVA = "0x1691AAC", Offset = "0x1691AAC", Length = "0x108")]
	[Token(Token = "0x6000EEA")]
	public int AddName(XmlQualifiedName name, object particle) { }

	[Address(RVA = "0x1691BB4", Offset = "0x1691BB4", Length = "0x35C")]
	[Token(Token = "0x6000EEB")]
	public void AddNamespaceList(NamespaceList list, object particle, bool allowLocal) { }

	[Address(RVA = "0x1691F10", Offset = "0x1691F10", Length = "0x158")]
	[Token(Token = "0x6000EEC")]
	private void AddWildcard(string wildcard, object particle) { }

	[Address(RVA = "0x1692814", Offset = "0x1692814", Length = "0x30")]
	[Token(Token = "0x6000EEF")]
	public bool Exists(XmlQualifiedName name) { }

	[Address(RVA = "0x1691A90", Offset = "0x1691A90", Length = "0xC")]
	[Token(Token = "0x6000EE7")]
	public int get_Count() { }

	[Address(RVA = "0x1691A9C", Offset = "0x1691A9C", Length = "0x8")]
	[Token(Token = "0x6000EE8")]
	public bool get_IsUpaEnforced() { }

	[Address(RVA = "0x1692780", Offset = "0x1692780", Length = "0x94")]
	[Token(Token = "0x6000EEE")]
	public int get_Item(XmlQualifiedName name) { }

	[Address(RVA = "0x1692068", Offset = "0x1692068", Length = "0x718")]
	[Token(Token = "0x6000EED")]
	public ICollection GetNamespaceListSymbols(NamespaceList list) { }

	[Address(RVA = "0x1692844", Offset = "0x1692844", Length = "0x34")]
	[Token(Token = "0x6000EF0")]
	public object GetParticle(int symbol) { }

	[Address(RVA = "0x1692878", Offset = "0x1692878", Length = "0x63C")]
	[Token(Token = "0x6000EF1")]
	public string NameOf(int symbol) { }

	[Address(RVA = "0x1691AA4", Offset = "0x1691AA4", Length = "0x8")]
	[Token(Token = "0x6000EE9")]
	public void set_IsUpaEnforced(bool value) { }

}

