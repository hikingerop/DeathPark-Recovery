namespace System.Xml.Serialization;

[Token(Token = "0x2000143")]
internal class ClassMap : ObjectMap
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006D9")]
	private Hashtable _elements; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006DA")]
	private ArrayList _elementMembers; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006DB")]
	private Hashtable _attributeMembers; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006DC")]
	private XmlTypeMapMemberAttribute[] _attributeMembersArray; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006DD")]
	private ArrayList _flatLists; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006DE")]
	private ArrayList _allMembers; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40006DF")]
	private ArrayList _membersWithDefault; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40006E0")]
	private ArrayList _listMembers; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40006E1")]
	private XmlTypeMapMemberAnyElement _defaultAnyElement; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40006E2")]
	private XmlTypeMapMemberAnyAttribute _defaultAnyAttribute; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40006E3")]
	private XmlTypeMapMemberNamespaces _namespaceDeclarations; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40006E4")]
	private XmlTypeMapMember _xmlTextCollector; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40006E5")]
	private XmlTypeMapMember _returnMember; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40006E6")]
	private bool _ignoreMemberNamespace; //Field offset: 0x78
	[FieldOffset(Offset = "0x79")]
	[Token(Token = "0x40006E7")]
	private bool _canBeSimpleType; //Field offset: 0x79
	[FieldOffset(Offset = "0x7A")]
	[Token(Token = "0x40006E8")]
	private Nullable<Boolean> _isOrderDependentMap; //Field offset: 0x7A

	[Token(Token = "0x1700039E")]
	public ArrayList AllMembers
	{
		[Address(RVA = "0x168A170", Offset = "0x168A170", Length = "0x8")]
		[Token(Token = "0x6000E20")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039C")]
	public ICollection AttributeMembers
	{
		[Address(RVA = "0x16818AC", Offset = "0x16818AC", Length = "0x3E0")]
		[Token(Token = "0x6000E1E")]
		 get { } //Length: 992
	}

	[Token(Token = "0x1700039A")]
	public XmlTypeMapMemberAnyAttribute DefaultAnyAttributeMember
	{
		[Address(RVA = "0x168A158", Offset = "0x168A158", Length = "0x8")]
		[Token(Token = "0x6000E1C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000399")]
	public XmlTypeMapMemberAnyElement DefaultAnyElementMember
	{
		[Address(RVA = "0x168A150", Offset = "0x168A150", Length = "0x8")]
		[Token(Token = "0x6000E1B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039D")]
	public ICollection ElementMembers
	{
		[Address(RVA = "0x168A168", Offset = "0x168A168", Length = "0x8")]
		[Token(Token = "0x6000E1F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039F")]
	public ArrayList FlatLists
	{
		[Address(RVA = "0x168A178", Offset = "0x168A178", Length = "0x8")]
		[Token(Token = "0x6000E21")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A4")]
	public bool HasSimpleContent
	{
		[Address(RVA = "0x168A374", Offset = "0x168A374", Length = "0x6C")]
		[Token(Token = "0x6000E27")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000398")]
	public bool IsOrderDependentMap
	{
		[Address(RVA = "0x1689D74", Offset = "0x1689D74", Length = "0x3DC")]
		[Token(Token = "0x6000E1A")]
		 get { } //Length: 988
	}

	[Token(Token = "0x170003A0")]
	public ArrayList ListMembers
	{
		[Address(RVA = "0x168A180", Offset = "0x168A180", Length = "0x8")]
		[Token(Token = "0x6000E22")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039B")]
	public XmlTypeMapMemberNamespaces NamespaceDeclarations
	{
		[Address(RVA = "0x168A160", Offset = "0x168A160", Length = "0x8")]
		[Token(Token = "0x6000E1D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A2")]
	public XmlTypeMapMember ReturnMember
	{
		[Address(RVA = "0x168A190", Offset = "0x168A190", Length = "0x8")]
		[Token(Token = "0x6000E24")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A3")]
	public XmlQualifiedName SimpleContentBaseType
	{
		[Address(RVA = "0x168A198", Offset = "0x168A198", Length = "0x1D4")]
		[Token(Token = "0x6000E25")]
		 get { } //Length: 468
	}

	[Token(Token = "0x170003A1")]
	public XmlTypeMapMember XmlTextCollector
	{
		[Address(RVA = "0x168A188", Offset = "0x168A188", Length = "0x8")]
		[Token(Token = "0x6000E23")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x168A3E0", Offset = "0x168A3E0", Length = "0x9C")]
	[Token(Token = "0x6000E28")]
	public ClassMap() { }

	[Address(RVA = "0x1688960", Offset = "0x1688960", Length = "0xAC0")]
	[Token(Token = "0x6000E14")]
	public void AddMember(XmlTypeMapMember member) { }

	[Address(RVA = "0x1689420", Offset = "0x1689420", Length = "0xE0")]
	[Token(Token = "0x6000E19")]
	private string BuildKey(string name, string ns, int explicitOrder) { }

	[Address(RVA = "0x168A170", Offset = "0x168A170", Length = "0x8")]
	[Token(Token = "0x6000E20")]
	public ArrayList get_AllMembers() { }

	[Address(RVA = "0x16818AC", Offset = "0x16818AC", Length = "0x3E0")]
	[Token(Token = "0x6000E1E")]
	public ICollection get_AttributeMembers() { }

	[Address(RVA = "0x168A158", Offset = "0x168A158", Length = "0x8")]
	[Token(Token = "0x6000E1C")]
	public XmlTypeMapMemberAnyAttribute get_DefaultAnyAttributeMember() { }

	[Address(RVA = "0x168A150", Offset = "0x168A150", Length = "0x8")]
	[Token(Token = "0x6000E1B")]
	public XmlTypeMapMemberAnyElement get_DefaultAnyElementMember() { }

	[Address(RVA = "0x168A168", Offset = "0x168A168", Length = "0x8")]
	[Token(Token = "0x6000E1F")]
	public ICollection get_ElementMembers() { }

	[Address(RVA = "0x168A178", Offset = "0x168A178", Length = "0x8")]
	[Token(Token = "0x6000E21")]
	public ArrayList get_FlatLists() { }

	[Address(RVA = "0x168A374", Offset = "0x168A374", Length = "0x6C")]
	[Token(Token = "0x6000E27")]
	public bool get_HasSimpleContent() { }

	[Address(RVA = "0x1689D74", Offset = "0x1689D74", Length = "0x3DC")]
	[Token(Token = "0x6000E1A")]
	public bool get_IsOrderDependentMap() { }

	[Address(RVA = "0x168A180", Offset = "0x168A180", Length = "0x8")]
	[Token(Token = "0x6000E22")]
	public ArrayList get_ListMembers() { }

	[Address(RVA = "0x168A160", Offset = "0x168A160", Length = "0x8")]
	[Token(Token = "0x6000E1D")]
	public XmlTypeMapMemberNamespaces get_NamespaceDeclarations() { }

	[Address(RVA = "0x168A190", Offset = "0x168A190", Length = "0x8")]
	[Token(Token = "0x6000E24")]
	public XmlTypeMapMember get_ReturnMember() { }

	[Address(RVA = "0x168A198", Offset = "0x168A198", Length = "0x1D4")]
	[Token(Token = "0x6000E25")]
	public XmlQualifiedName get_SimpleContentBaseType() { }

	[Address(RVA = "0x168A188", Offset = "0x168A188", Length = "0x8")]
	[Token(Token = "0x6000E23")]
	public XmlTypeMapMember get_XmlTextCollector() { }

	[Address(RVA = "0x16895A4", Offset = "0x16895A4", Length = "0xBC")]
	[Token(Token = "0x6000E16")]
	public XmlTypeMapMemberAttribute GetAttribute(string name, string ns) { }

	[Address(RVA = "0x1689A0C", Offset = "0x1689A0C", Length = "0x368")]
	[Token(Token = "0x6000E18")]
	public XmlTypeMapElementInfo GetElement(string name, string ns) { }

	[Address(RVA = "0x1689660", Offset = "0x1689660", Length = "0x3AC")]
	[Token(Token = "0x6000E17")]
	public XmlTypeMapElementInfo GetElement(string name, string ns, int minimalOrder) { }

	[Address(RVA = "0x1689500", Offset = "0x1689500", Length = "0xA4")]
	[Token(Token = "0x6000E15")]
	private void RegisterFlatList(XmlTypeMapMemberExpandable member) { }

	[Address(RVA = "0x168A36C", Offset = "0x168A36C", Length = "0x8")]
	[Token(Token = "0x6000E26")]
	public void SetCanBeSimpleType(bool can) { }

}

