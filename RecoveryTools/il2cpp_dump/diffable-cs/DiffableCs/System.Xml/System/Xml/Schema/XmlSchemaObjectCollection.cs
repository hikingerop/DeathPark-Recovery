namespace System.Xml.Schema;

[DefaultMember("Item")]
[Token(Token = "0x2000231")]
public class XmlSchemaObjectCollection : CollectionBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BA4")]
	private XmlSchemaObject parent; //Field offset: 0x18

	[Token(Token = "0x1700061C")]
	public override XmlSchemaObject Item
	{
		[Address(RVA = "0x15BB16C", Offset = "0x15BB16C", Length = "0x100")]
		[Token(Token = "0x60015FB")]
		 get { } //Length: 256
		[Address(RVA = "0x15BB26C", Offset = "0x15BB26C", Length = "0xC8")]
		[Token(Token = "0x60015FC")]
		 set { } //Length: 200
	}

	[Address(RVA = "0x15B377C", Offset = "0x15B377C", Length = "0x8")]
	[Token(Token = "0x60015FA")]
	public XmlSchemaObjectCollection() { }

	[Address(RVA = "0x15B4D30", Offset = "0x15B4D30", Length = "0xB8")]
	[Token(Token = "0x60015FE")]
	public int Add(XmlSchemaObject item) { }

	[Address(RVA = "0x15BB5E4", Offset = "0x15BB5E4", Length = "0x28")]
	[Token(Token = "0x6001606")]
	private void Add(XmlSchemaObjectCollection collToAdd) { }

	[Address(RVA = "0x15B87B0", Offset = "0x15B87B0", Length = "0x80")]
	[Token(Token = "0x6001605")]
	internal XmlSchemaObjectCollection Clone() { }

	[Address(RVA = "0x15BB16C", Offset = "0x15BB16C", Length = "0x100")]
	[Token(Token = "0x60015FB")]
	public override XmlSchemaObject get_Item(int index) { }

	[Address(RVA = "0x15BB334", Offset = "0x15BB334", Length = "0x80")]
	[Token(Token = "0x60015FD")]
	public XmlSchemaObjectEnumerator GetEnumerator() { }

	[Address(RVA = "0x15BB3B4", Offset = "0x15BB3B4", Length = "0xC8")]
	[Token(Token = "0x60015FF")]
	public void Insert(int index, XmlSchemaObject item) { }

	[Address(RVA = "0x15BB5AC", Offset = "0x15BB5AC", Length = "0x1C")]
	[Token(Token = "0x6001603")]
	protected virtual void OnClear() { }

	[Address(RVA = "0x15BB534", Offset = "0x15BB534", Length = "0x1C")]
	[Token(Token = "0x6001601")]
	protected virtual void OnInsert(int index, object item) { }

	[Address(RVA = "0x15BB5C8", Offset = "0x15BB5C8", Length = "0x1C")]
	[Token(Token = "0x6001604")]
	protected virtual void OnRemove(int index, object item) { }

	[Address(RVA = "0x15BB550", Offset = "0x15BB550", Length = "0x5C")]
	[Token(Token = "0x6001602")]
	protected virtual void OnSet(int index, object oldValue, object newValue) { }

	[Address(RVA = "0x15BB47C", Offset = "0x15BB47C", Length = "0xB8")]
	[Token(Token = "0x6001600")]
	public void Remove(XmlSchemaObject item) { }

	[Address(RVA = "0x15BB26C", Offset = "0x15BB26C", Length = "0xC8")]
	[Token(Token = "0x60015FC")]
	public override void set_Item(int index, XmlSchemaObject value) { }

}

