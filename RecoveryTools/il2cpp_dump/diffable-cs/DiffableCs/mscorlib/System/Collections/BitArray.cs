namespace System.Collections;

[DefaultMember("Item")]
[Token(Token = "0x2000595")]
public sealed class BitArray : ICollection, IEnumerable, ICloneable
{
	[Token(Token = "0x2000596")]
	private class BitArrayEnumeratorSimple : IEnumerator, ICloneable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400174B")]
		private BitArray bitarray; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400174C")]
		private int index; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400174D")]
		private int version; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400174E")]
		private bool currentElement; //Field offset: 0x20

		[Token(Token = "0x1700065F")]
		public override object Current
		{
			[Address(RVA = "0x124D334", Offset = "0x124D334", Length = "0x148")]
			[Token(Token = "0x6002974")]
			 get { } //Length: 328
		}

		[Address(RVA = "0x124D148", Offset = "0x124D148", Length = "0x40")]
		[Token(Token = "0x6002971")]
		internal BitArrayEnumeratorSimple(BitArray bitarray) { }

		[Address(RVA = "0x124D188", Offset = "0x124D188", Length = "0x8")]
		[Token(Token = "0x6002972")]
		public override object Clone() { }

		[Address(RVA = "0x124D334", Offset = "0x124D334", Length = "0x148")]
		[Token(Token = "0x6002974")]
		public override object get_Current() { }

		[Address(RVA = "0x124D190", Offset = "0x124D190", Length = "0x1A4")]
		[Token(Token = "0x6002973")]
		public override bool MoveNext() { }

		[Address(RVA = "0x124D47C", Offset = "0x124D47C", Length = "0x78")]
		[Token(Token = "0x6002975")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001747")]
	private Int32[] m_array; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001748")]
	private int m_length; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001749")]
	private int _version; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400174A")]
	private object _syncRoot; //Field offset: 0x20

	[Token(Token = "0x1700065C")]
	public override int Count
	{
		[Address(RVA = "0x124D018", Offset = "0x124D018", Length = "0x8")]
		[Token(Token = "0x600296B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700065E")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x124D090", Offset = "0x124D090", Length = "0x8")]
		[Token(Token = "0x600296D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700065A")]
	public bool Item
	{
		[Address(RVA = "0x124C634", Offset = "0x124C634", Length = "0x4")]
		[Token(Token = "0x6002962")]
		 get { } //Length: 4
		[Address(RVA = "0x124C710", Offset = "0x124C710", Length = "0x4")]
		[Token(Token = "0x6002963")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700065B")]
	public int Length
	{
		[Address(RVA = "0x124C99C", Offset = "0x124C99C", Length = "0x8")]
		[Token(Token = "0x6002968")]
		 get { } //Length: 8
		[Address(RVA = "0x124C9A4", Offset = "0x124C9A4", Length = "0x194")]
		[Token(Token = "0x6002969")]
		 set { } //Length: 404
	}

	[Token(Token = "0x1700065D")]
	public override object SyncRoot
	{
		[Address(RVA = "0x124D020", Offset = "0x124D020", Length = "0x70")]
		[Token(Token = "0x600296C")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x124C3F0", Offset = "0x124C3F0", Length = "0x8")]
	[Token(Token = "0x600295F")]
	public BitArray(int length) { }

	[Address(RVA = "0x124C3F8", Offset = "0x124C3F8", Length = "0x13C")]
	[Token(Token = "0x6002960")]
	public BitArray(int length, bool defaultValue) { }

	[Address(RVA = "0x124C550", Offset = "0x124C550", Length = "0xE4")]
	[Token(Token = "0x6002961")]
	public BitArray(BitArray bits) { }

	[Address(RVA = "0x124D098", Offset = "0x124D098", Length = "0x58")]
	[Token(Token = "0x600296E")]
	public override object Clone() { }

	[Address(RVA = "0x124CB38", Offset = "0x124CB38", Length = "0x4E0")]
	[Token(Token = "0x600296A")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x124C638", Offset = "0x124C638", Length = "0xD8")]
	[Token(Token = "0x6002964")]
	public bool Get(int index) { }

	[Address(RVA = "0x124D018", Offset = "0x124D018", Length = "0x8")]
	[Token(Token = "0x600296B")]
	public override int get_Count() { }

	[Address(RVA = "0x124D090", Offset = "0x124D090", Length = "0x8")]
	[Token(Token = "0x600296D")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x124C634", Offset = "0x124C634", Length = "0x4")]
	[Token(Token = "0x6002962")]
	public bool get_Item(int index) { }

	[Address(RVA = "0x124C99C", Offset = "0x124C99C", Length = "0x8")]
	[Token(Token = "0x6002968")]
	public int get_Length() { }

	[Address(RVA = "0x124D020", Offset = "0x124D020", Length = "0x70")]
	[Token(Token = "0x600296C")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x124C534", Offset = "0x124C534", Length = "0x1C")]
	[Token(Token = "0x6002970")]
	private static int GetArrayLength(int n, int div) { }

	[Address(RVA = "0x124D0F0", Offset = "0x124D0F0", Length = "0x58")]
	[Token(Token = "0x600296F")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x124C88C", Offset = "0x124C88C", Length = "0x110")]
	[Token(Token = "0x6002967")]
	public BitArray Or(BitArray value) { }

	[Address(RVA = "0x124C714", Offset = "0x124C714", Length = "0x11C")]
	[Token(Token = "0x6002965")]
	public void Set(int index, bool value) { }

	[Address(RVA = "0x124C710", Offset = "0x124C710", Length = "0x4")]
	[Token(Token = "0x6002963")]
	public void set_Item(int index, bool value) { }

	[Address(RVA = "0x124C9A4", Offset = "0x124C9A4", Length = "0x194")]
	[Token(Token = "0x6002969")]
	public void set_Length(int value) { }

	[Address(RVA = "0x124C830", Offset = "0x124C830", Length = "0x5C")]
	[Token(Token = "0x6002966")]
	public void SetAll(bool value) { }

}

