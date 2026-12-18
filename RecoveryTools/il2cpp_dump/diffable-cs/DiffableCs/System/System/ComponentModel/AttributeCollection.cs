namespace System.ComponentModel;

[DefaultMember("Item")]
[Token(Token = "0x200010A")]
public class AttributeCollection : ICollection, IEnumerable
{
	[Token(Token = "0x200010B")]
	private struct AttributeEntry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004BF")]
		public Type type; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004C0")]
		public int index; //Field offset: 0x8

	}

	[Token(Token = "0x40004B9")]
	public static readonly AttributeCollection Empty; //Field offset: 0x0
	[Token(Token = "0x40004BA")]
	private static Hashtable s_defaultAttributes; //Field offset: 0x8
	[Token(Token = "0x40004BC")]
	private static readonly object s_internalSyncObject; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004BB")]
	private readonly Attribute[] _attributes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004BD")]
	private AttributeEntry[] _foundAttributeTypes; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004BE")]
	private int _index; //Field offset: 0x20

	[Token(Token = "0x17000140")]
	protected override Attribute[] Attributes
	{
		[Address(RVA = "0x17141E8", Offset = "0x17141E8", Length = "0x8")]
		[Token(Token = "0x600064F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000141")]
	public int Count
	{
		[Address(RVA = "0x17141F0", Offset = "0x17141F0", Length = "0x24")]
		[Token(Token = "0x6000650")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000142")]
	public override Attribute Item
	{
		[Address(RVA = "0x1714214", Offset = "0x1714214", Length = "0x4D0")]
		[Token(Token = "0x6000651")]
		 get { } //Length: 1232
	}

	[Token(Token = "0x17000145")]
	private override int System.Collections.ICollection.Count
	{
		[Address(RVA = "0x1714CE8", Offset = "0x1714CE8", Length = "0x24")]
		[Token(Token = "0x6000657")]
		private get { } //Length: 36
	}

	[Token(Token = "0x17000143")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1714CD8", Offset = "0x1714CD8", Length = "0x8")]
		[Token(Token = "0x6000655")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000144")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1714CE0", Offset = "0x1714CE0", Length = "0x8")]
		[Token(Token = "0x6000656")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1714D7C", Offset = "0x1714D7C", Length = "0x90")]
	[Token(Token = "0x600065A")]
	private static AttributeCollection() { }

	[Address(RVA = "0x17140AC", Offset = "0x17140AC", Length = "0x13C")]
	[Token(Token = "0x600064E")]
	public AttributeCollection(Attribute[] attributes) { }

	[Address(RVA = "0x1714C54", Offset = "0x1714C54", Length = "0x60")]
	[Token(Token = "0x6000652")]
	public bool Contains(Attribute attribute) { }

	[Address(RVA = "0x1714D10", Offset = "0x1714D10", Length = "0x6C")]
	[Token(Token = "0x6000659")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x17141E8", Offset = "0x17141E8", Length = "0x8")]
	[Token(Token = "0x600064F")]
	protected override Attribute[] get_Attributes() { }

	[Address(RVA = "0x17141F0", Offset = "0x17141F0", Length = "0x24")]
	[Token(Token = "0x6000650")]
	public int get_Count() { }

	[Address(RVA = "0x1714214", Offset = "0x1714214", Length = "0x4D0")]
	[Token(Token = "0x6000651")]
	public override Attribute get_Item(Type attributeType) { }

	[Address(RVA = "0x17146E4", Offset = "0x17146E4", Length = "0x570")]
	[Token(Token = "0x6000653")]
	protected Attribute GetDefaultAttribute(Type attributeType) { }

	[Address(RVA = "0x1714CB4", Offset = "0x1714CB4", Length = "0x24")]
	[Token(Token = "0x6000654")]
	public IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1714CE8", Offset = "0x1714CE8", Length = "0x24")]
	[Token(Token = "0x6000657")]
	private override int System.Collections.ICollection.get_Count() { }

	[Address(RVA = "0x1714CD8", Offset = "0x1714CD8", Length = "0x8")]
	[Token(Token = "0x6000655")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1714CE0", Offset = "0x1714CE0", Length = "0x8")]
	[Token(Token = "0x6000656")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x1714D0C", Offset = "0x1714D0C", Length = "0x4")]
	[Token(Token = "0x6000658")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

