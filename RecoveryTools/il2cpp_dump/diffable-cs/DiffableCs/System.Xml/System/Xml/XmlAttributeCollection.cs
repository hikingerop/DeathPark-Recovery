namespace System.Xml;

[DefaultMember("ItemOf")]
[Token(Token = "0x200008E")]
public sealed class XmlAttributeCollection : XmlNamedNodeMap, ICollection, IEnumerable
{

	[Token(Token = "0x170001C9")]
	public XmlAttribute ItemOf
	{
		[Address(RVA = "0x162D4C4", Offset = "0x162D4C4", Length = "0x144")]
		[Token(Token = "0x6000771")]
		 get { } //Length: 324
	}

	[Token(Token = "0x170001CA")]
	public XmlAttribute ItemOf
	{
		[Address(RVA = "0x162D608", Offset = "0x162D608", Length = "0x120")]
		[Token(Token = "0x6000772")]
		 get { } //Length: 288
	}

	[Token(Token = "0x170001CB")]
	public XmlAttribute ItemOf
	{
		[Address(RVA = "0x162D728", Offset = "0x162D728", Length = "0x150")]
		[Token(Token = "0x6000773")]
		 get { } //Length: 336
	}

	[Token(Token = "0x170001CE")]
	private override int System.Collections.ICollection.Count
	{
		[Address(RVA = "0x162E0DC", Offset = "0x162E0DC", Length = "0x8")]
		[Token(Token = "0x600077D")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170001CC")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x162E0D0", Offset = "0x162E0D0", Length = "0x8")]
		[Token(Token = "0x600077B")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170001CD")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x162E0D8", Offset = "0x162E0D8", Length = "0x4")]
		[Token(Token = "0x600077C")]
		private get { } //Length: 4
	}

	[Address(RVA = "0x162D4BC", Offset = "0x162D4BC", Length = "0x8")]
	[Token(Token = "0x6000770")]
	internal XmlAttributeCollection(XmlNode parent) { }

	[Address(RVA = "0x162E0E4", Offset = "0x162E0E4", Length = "0xE4")]
	[Token(Token = "0x600077E")]
	internal virtual XmlNode AddNode(XmlNode node) { }

	[Address(RVA = "0x162DC28", Offset = "0x162DC28", Length = "0x114")]
	[Token(Token = "0x6000776")]
	public XmlAttribute Append(XmlAttribute node) { }

	[Address(RVA = "0x162DD3C", Offset = "0x162DD3C", Length = "0x48")]
	[Token(Token = "0x6000781")]
	internal void Detach(XmlAttribute attr) { }

	[Address(RVA = "0x162D878", Offset = "0x162D878", Length = "0x17C")]
	[Token(Token = "0x6000774")]
	internal int FindNodeOffsetNS(XmlAttribute node) { }

	[Address(RVA = "0x162D4C4", Offset = "0x162D4C4", Length = "0x144")]
	[Token(Token = "0x6000771")]
	public XmlAttribute get_ItemOf(int i) { }

	[Address(RVA = "0x162D608", Offset = "0x162D608", Length = "0x120")]
	[Token(Token = "0x6000772")]
	public XmlAttribute get_ItemOf(string name) { }

	[Address(RVA = "0x162D728", Offset = "0x162D728", Length = "0x150")]
	[Token(Token = "0x6000773")]
	public XmlAttribute get_ItemOf(string localName, string namespaceURI) { }

	[Address(RVA = "0x162E2CC", Offset = "0x162E2CC", Length = "0xB0")]
	[Token(Token = "0x600077F")]
	internal virtual XmlNode InsertNodeAt(int i, XmlNode node) { }

	[Address(RVA = "0x162DD84", Offset = "0x162DD84", Length = "0x154")]
	[Token(Token = "0x6000782")]
	internal void InsertParentIntoElementIdAttrMap(XmlAttribute attr) { }

	[Address(RVA = "0x162DB88", Offset = "0x162DB88", Length = "0xA0")]
	[Token(Token = "0x6000787")]
	internal XmlAttribute InternalAppendAttribute(XmlAttribute node) { }

	[Address(RVA = "0x162CAD8", Offset = "0x162CAD8", Length = "0xF0")]
	[Token(Token = "0x6000785")]
	internal bool PrepareParentInElementIdAttrMap(string attrPrefix, string attrLocalName) { }

	[Address(RVA = "0x162DED8", Offset = "0x162DED8", Length = "0x84")]
	[Token(Token = "0x6000777")]
	public XmlAttribute Remove(XmlAttribute node) { }

	[Address(RVA = "0x162E008", Offset = "0x162E008", Length = "0x48")]
	[Token(Token = "0x6000779")]
	public void RemoveAll() { }

	[Address(RVA = "0x162DF5C", Offset = "0x162DF5C", Length = "0xAC")]
	[Token(Token = "0x6000778")]
	public XmlAttribute RemoveAt(int i) { }

	[Address(RVA = "0x162E1C8", Offset = "0x162E1C8", Length = "0x104")]
	[Token(Token = "0x6000784")]
	internal int RemoveDuplicateAttribute(XmlAttribute attr) { }

	[Address(RVA = "0x162E37C", Offset = "0x162E37C", Length = "0x1A0")]
	[Token(Token = "0x6000780")]
	internal virtual XmlNode RemoveNodeAt(int i) { }

	[Address(RVA = "0x162E51C", Offset = "0x162E51C", Length = "0x154")]
	[Token(Token = "0x6000783")]
	internal void RemoveParentFromElementIdAttrMap(XmlAttribute attr) { }

	[Address(RVA = "0x162CBC8", Offset = "0x162CBC8", Length = "0xBC")]
	[Token(Token = "0x6000786")]
	internal void ResetParentInElementIdAttrMap(string oldVal, string newVal) { }

	[Address(RVA = "0x162D9F4", Offset = "0x162D9F4", Length = "0x194")]
	[Token(Token = "0x6000775")]
	public virtual XmlNode SetNamedItem(XmlNode node) { }

	[Address(RVA = "0x162E050", Offset = "0x162E050", Length = "0x80")]
	[Token(Token = "0x600077A")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x162E0DC", Offset = "0x162E0DC", Length = "0x8")]
	[Token(Token = "0x600077D")]
	private override int System.Collections.ICollection.get_Count() { }

	[Address(RVA = "0x162E0D0", Offset = "0x162E0D0", Length = "0x8")]
	[Token(Token = "0x600077B")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x162E0D8", Offset = "0x162E0D8", Length = "0x4")]
	[Token(Token = "0x600077C")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

}

