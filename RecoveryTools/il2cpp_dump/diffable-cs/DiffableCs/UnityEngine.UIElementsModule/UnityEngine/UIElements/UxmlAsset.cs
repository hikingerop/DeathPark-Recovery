namespace UnityEngine.UIElements;

[Token(Token = "0x20004BB")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class UxmlAsset : IUxmlAttributes
{
	[Token(Token = "0x4000F67")]
	public const string NullNodeType = "null"; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000F68")]
	private string m_FullTypeName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000F69")]
	private UxmlNamespaceDefinition m_XmlNamespace; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000F6A")]
	private int m_Id; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000F6B")]
	private int m_OrderInDocument; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000F6C")]
	private int m_ParentId; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000F6D")]
	private List<UxmlNamespaceDefinition> m_NamespaceDefinitions; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000F6E")]
	protected List<String> m_Properties; //Field offset: 0x40

	[Token(Token = "0x1700092E")]
	public string fullTypeName
	{
		[Address(RVA = "0x1BB0BA4", Offset = "0x1BB0BA4", Length = "0x8")]
		[Token(Token = "0x60022C5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700092F")]
	public int id
	{
		[Address(RVA = "0x1BB0BAC", Offset = "0x1BB0BAC", Length = "0x8")]
		[Token(Token = "0x60022C6")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB0BB4", Offset = "0x1BB0BB4", Length = "0x8")]
		[Token(Token = "0x60022C7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000930")]
	public int orderInDocument
	{
		[Address(RVA = "0x1BB0BBC", Offset = "0x1BB0BBC", Length = "0x8")]
		[Token(Token = "0x60022C8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000931")]
	public int parentId
	{
		[Address(RVA = "0x1BB0BC4", Offset = "0x1BB0BC4", Length = "0x8")]
		[Token(Token = "0x60022C9")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB0BCC", Offset = "0x1BB0BCC", Length = "0x8")]
		[Token(Token = "0x60022CA")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1BB0B68", Offset = "0x1BB0B68", Length = "0x3C")]
	[Token(Token = "0x60022C4")]
	public UxmlAsset(string fullTypeName, UxmlNamespaceDefinition xmlNamespace = null) { }

	[Address(RVA = "0x1BB0BA4", Offset = "0x1BB0BA4", Length = "0x8")]
	[Token(Token = "0x60022C5")]
	public string get_fullTypeName() { }

	[Address(RVA = "0x1BB0BAC", Offset = "0x1BB0BAC", Length = "0x8")]
	[Token(Token = "0x60022C6")]
	public int get_id() { }

	[Address(RVA = "0x1BB0BBC", Offset = "0x1BB0BBC", Length = "0x8")]
	[Token(Token = "0x60022C8")]
	public int get_orderInDocument() { }

	[Address(RVA = "0x1BB0BC4", Offset = "0x1BB0BC4", Length = "0x8")]
	[Token(Token = "0x60022C9")]
	public int get_parentId() { }

	[Address(RVA = "0x1BADE80", Offset = "0x1BADE80", Length = "0xEC")]
	[Token(Token = "0x60022CD")]
	public void RemoveAttribute(string attributeName) { }

	[Address(RVA = "0x1BB0BB4", Offset = "0x1BB0BB4", Length = "0x8")]
	[Token(Token = "0x60022C7")]
	public void set_id(int value) { }

	[Address(RVA = "0x1BB0BCC", Offset = "0x1BB0BCC", Length = "0x8")]
	[Token(Token = "0x60022CA")]
	public void set_parentId(int value) { }

	[Address(RVA = "0x1BADF6C", Offset = "0x1BADF6C", Length = "0x4")]
	[Token(Token = "0x60022CC")]
	public void SetAttribute(string name, string value) { }

	[Address(RVA = "0x1BB0CC0", Offset = "0x1BB0CC0", Length = "0x16C")]
	[Token(Token = "0x60022CE")]
	private void SetOrAddProperty(string propertyName, string propertyValue) { }

	[Address(RVA = "0x1BB0E2C", Offset = "0x1BB0E2C", Length = "0x80")]
	[Token(Token = "0x60022CF")]
	public virtual string ToString() { }

	[Address(RVA = "0x1BB0BD4", Offset = "0x1BB0BD4", Length = "0xEC")]
	[Token(Token = "0x60022CB")]
	public override bool TryGetAttributeValue(string propertyName, out string value) { }

}

