namespace Firebase;

[DefaultMember("Item")]
[Token(Token = "0x200000F")]
internal class CharVector : IDisposable, IEnumerable, IList<Byte>, ICollection<Byte>, IEnumerable<Byte>
{
	[Token(Token = "0x2000010")]
	internal sealed class CharVectorEnumerator : IEnumerator, IEnumerator<Byte>, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002A")]
		private CharVector collectionRef; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002B")]
		private int currentIndex; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400002C")]
		private object currentObject; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400002D")]
		private int currentSize; //Field offset: 0x28

		[Token(Token = "0x17000014")]
		public override byte Current
		{
			[Address(RVA = "0xED9008", Offset = "0xED9008", Length = "0xE4")]
			[Token(Token = "0x6000078")]
			 get { } //Length: 228
		}

		[Token(Token = "0x17000015")]
		private override object global::System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xED90EC", Offset = "0xED90EC", Length = "0x2C")]
			[Token(Token = "0x6000079")]
			private get { } //Length: 44
		}

		[Address(RVA = "0xED83EC", Offset = "0xED83EC", Length = "0x48")]
		[Token(Token = "0x6000077")]
		public CharVectorEnumerator(CharVector collection) { }

		[Address(RVA = "0xED9220", Offset = "0xED9220", Length = "0x10")]
		[Token(Token = "0x600007C")]
		public override void Dispose() { }

		[Address(RVA = "0xED9008", Offset = "0xED9008", Length = "0xE4")]
		[Token(Token = "0x6000078")]
		public override byte get_Current() { }

		[Address(RVA = "0xED90EC", Offset = "0xED90EC", Length = "0x2C")]
		[Token(Token = "0x6000079")]
		private override object global::System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xED9118", Offset = "0xED9118", Length = "0x88")]
		[Token(Token = "0x600007A")]
		public override bool MoveNext() { }

		[Address(RVA = "0xED91A0", Offset = "0xED91A0", Length = "0x80")]
		[Token(Token = "0x600007B")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000028")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000029")]
	protected bool swigCMemOwn; //Field offset: 0x20

	[Token(Token = "0x17000013")]
	public override int Count
	{
		[Address(RVA = "0xED7F68", Offset = "0xED7F68", Length = "0x4")]
		[Token(Token = "0x6000066")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000011")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0xED7DAC", Offset = "0xED7DAC", Length = "0x8")]
		[Token(Token = "0x6000063")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public override byte Item
	{
		[Address(RVA = "0xED7DB4", Offset = "0xED7DB4", Length = "0x4")]
		[Token(Token = "0x6000064")]
		 get { } //Length: 4
		[Address(RVA = "0xED7E90", Offset = "0xED7E90", Length = "0x4")]
		[Token(Token = "0x6000065")]
		 set { } //Length: 4
	}

	[Address(RVA = "0xED7A38", Offset = "0xED7A38", Length = "0x54")]
	[Token(Token = "0x600005F")]
	internal CharVector(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xED85C4", Offset = "0xED85C4", Length = "0xCC")]
	[Token(Token = "0x600006D")]
	public override void Add(byte x) { }

	[Address(RVA = "0xED848C", Offset = "0xED848C", Length = "0xBC")]
	[Token(Token = "0x600006C")]
	public override void Clear() { }

	[Address(RVA = "0xED8BE4", Offset = "0xED8BE4", Length = "0xD8")]
	[Token(Token = "0x6000074")]
	public override bool Contains(byte value) { }

	[Address(RVA = "0xED8034", Offset = "0xED8034", Length = "0x34")]
	[Token(Token = "0x6000067")]
	public void CopyTo(Byte[] array) { }

	[Address(RVA = "0xED8284", Offset = "0xED8284", Length = "0x38")]
	[Token(Token = "0x6000068")]
	public override void CopyTo(Byte[] array, int arrayIndex) { }

	[Address(RVA = "0xED8068", Offset = "0xED8068", Length = "0x21C")]
	[Token(Token = "0x6000069")]
	public void CopyTo(int index, Byte[] array, int arrayIndex, int count) { }

	[Address(RVA = "0xED7B20", Offset = "0xED7B20", Length = "0x70")]
	[Token(Token = "0x6000061")]
	public override void Dispose() { }

	[Address(RVA = "0xED7B90", Offset = "0xED7B90", Length = "0x1A0")]
	[Token(Token = "0x6000062")]
	public override void Dispose(bool disposing) { }

	[Address(RVA = "0xED7A8C", Offset = "0xED7A8C", Length = "0x94")]
	[Token(Token = "0x6000060")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xED7F68", Offset = "0xED7F68", Length = "0x4")]
	[Token(Token = "0x6000066")]
	public override int get_Count() { }

	[Address(RVA = "0xED7DAC", Offset = "0xED7DAC", Length = "0x8")]
	[Token(Token = "0x6000063")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0xED7DB4", Offset = "0xED7DB4", Length = "0x4")]
	[Token(Token = "0x6000064")]
	public override byte get_Item(int index) { }

	[Address(RVA = "0xED7DB8", Offset = "0xED7DB8", Length = "0xD8")]
	[Token(Token = "0x6000070")]
	private byte getitem(int index) { }

	[Address(RVA = "0xED82BC", Offset = "0xED82BC", Length = "0xD8")]
	[Token(Token = "0x600006F")]
	private byte getitemcopy(int index) { }

	[Address(RVA = "0xED8394", Offset = "0xED8394", Length = "0x58")]
	[Token(Token = "0x600006A")]
	private override IEnumerator<Byte> global::System.Collections.Generic.IEnumerable<System.Byte>.GetEnumerator() { }

	[Address(RVA = "0xED8434", Offset = "0xED8434", Length = "0x58")]
	[Token(Token = "0x600006B")]
	private override IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xED8D48", Offset = "0xED8D48", Length = "0xD8")]
	[Token(Token = "0x6000075")]
	public override int IndexOf(byte value) { }

	[Address(RVA = "0xED892C", Offset = "0xED892C", Length = "0xD4")]
	[Token(Token = "0x6000072")]
	public override void Insert(int index, byte x) { }

	[Address(RVA = "0xED8EA4", Offset = "0xED8EA4", Length = "0xD8")]
	[Token(Token = "0x6000076")]
	public override bool Remove(byte value) { }

	[Address(RVA = "0xED8A94", Offset = "0xED8A94", Length = "0xCC")]
	[Token(Token = "0x6000073")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0xED7E90", Offset = "0xED7E90", Length = "0x4")]
	[Token(Token = "0x6000065")]
	public override void set_Item(int index, byte value) { }

	[Address(RVA = "0xED7E94", Offset = "0xED7E94", Length = "0xD4")]
	[Token(Token = "0x6000071")]
	private void setitem(int index, byte val) { }

	[Address(RVA = "0xED7F6C", Offset = "0xED7F6C", Length = "0xC8")]
	[Token(Token = "0x600006E")]
	private uint size() { }

}

