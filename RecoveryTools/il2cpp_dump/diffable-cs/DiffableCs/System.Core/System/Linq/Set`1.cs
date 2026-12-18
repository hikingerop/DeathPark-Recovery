namespace System.Linq;

[Token(Token = "0x2000037")]
internal class Set
{
	[Token(Token = "0x2000038")]
	public struct Slot
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AA")]
		internal int hashCode; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AB")]
		internal TElement value; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AC")]
		internal int next; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A5")]
	private Int32[] buckets; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A6")]
	private Slot<TElement>[] slots; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A7")]
	private int count; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A8")]
	private int freeList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A9")]
	private IEqualityComparer<TElement> comparer; //Field offset: 0x0

	[Address(RVA = "0x104BD94", Offset = "0x104BD94", Length = "0xB8")]
	[Token(Token = "0x6000161")]
	public Set`1(IEqualityComparer<TElement> comparer) { }

	[Address(RVA = "0x104BE4C", Offset = "0x104BE4C", Length = "0xE8")]
	[Token(Token = "0x6000162")]
	public bool Add(TElement value) { }

	[Address(RVA = "0x104BF34", Offset = "0x104BF34", Length = "0x534")]
	[Token(Token = "0x6000163")]
	private bool Find(TElement value, bool add) { }

	[Address(RVA = "0x104C650", Offset = "0x104C650", Length = "0x1A8")]
	[Token(Token = "0x6000165")]
	internal int InternalGetHashCode(TElement value) { }

	[Address(RVA = "0x104C468", Offset = "0x104C468", Length = "0x1E8")]
	[Token(Token = "0x6000164")]
	private void Resize() { }

}

