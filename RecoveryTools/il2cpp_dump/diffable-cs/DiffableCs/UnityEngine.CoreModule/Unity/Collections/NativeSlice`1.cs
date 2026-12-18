namespace Unity.Collections;

[DebuggerDisplay("Length = {Length}")]
[DebuggerTypeProxy(typeof(NativeSliceDebugView`1))]
[DefaultMember("Item")]
[NativeContainer]
[NativeContainerSupportsMinMaxWriteRestriction]
[Token(Token = "0x2000059")]
public struct NativeSlice : IEnumerable<T>, IEnumerable, IEquatable<NativeSlice`1<T>>
{
	[ExcludeFromDocs]
	[Token(Token = "0x200005A")]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000106")]
		private NativeSlice<T> m_Array; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000107")]
		private int m_Index; //Field offset: 0x0

		[Token(Token = "0x17000025")]
		public override T Current
		{
			[Address(RVA = "0xFD69C4", Offset = "0xFD69C4", Length = "0xE4")]
			[Token(Token = "0x60000FD")]
			 get { } //Length: 228
		}

		[Token(Token = "0x17000026")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD6AA8", Offset = "0xFD6AA8", Length = "0xE4")]
			[Token(Token = "0x60000FE")]
			private get { } //Length: 228
		}

		[Address(RVA = "0xFD6950", Offset = "0xFD6950", Length = "0x14")]
		[Token(Token = "0x60000F9")]
		public Enumerator(ref NativeSlice<T>& array) { }

		[Address(RVA = "0xFD6964", Offset = "0xFD6964", Length = "0x4")]
		[Token(Token = "0x60000FA")]
		public override void Dispose() { }

		[Address(RVA = "0xFD69C4", Offset = "0xFD69C4", Length = "0xE4")]
		[Token(Token = "0x60000FD")]
		public override T get_Current() { }

		[Address(RVA = "0xFD6968", Offset = "0xFD6968", Length = "0x50")]
		[Token(Token = "0x60000FB")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD69B8", Offset = "0xFD69B8", Length = "0xC")]
		[Token(Token = "0x60000FC")]
		public override void Reset() { }

		[Address(RVA = "0xFD6AA8", Offset = "0xFD6AA8", Length = "0xE4")]
		[Token(Token = "0x60000FE")]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000103")]
	internal Byte* m_Buffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000104")]
	internal int m_Stride; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000105")]
	internal int m_Length; //Field offset: 0x0

	[Token(Token = "0x17000022")]
	public T Item
	{
		[Address(RVA = "0x102110C", Offset = "0x102110C", Length = "0x110")]
		[Token(Token = "0x60000EE")]
		 get { } //Length: 272
		[Address(RVA = "0x102121C", Offset = "0x102121C", Length = "0x134")]
		[Token(Token = "0x60000EF")]
		[WriteAccessRequired]
		 set { } //Length: 308
	}

	[Token(Token = "0x17000024")]
	public int Length
	{
		[Address(RVA = "0x102147C", Offset = "0x102147C", Length = "0x8")]
		[Token(Token = "0x60000F2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	public int Stride
	{
		[Address(RVA = "0x1021474", Offset = "0x1021474", Length = "0x8")]
		[Token(Token = "0x60000F1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1020FA8", Offset = "0x1020FA8", Length = "0x14")]
	[Token(Token = "0x60000EA")]
	public NativeSlice`1(NativeSlice<T> slice, int start, int length) { }

	[Address(RVA = "0x1020FBC", Offset = "0x1020FBC", Length = "0x7C")]
	[Token(Token = "0x60000EB")]
	public NativeSlice`1(NativeArray<T> array) { }

	[Address(RVA = "0x102108C", Offset = "0x102108C", Length = "0x80")]
	[Token(Token = "0x60000ED")]
	public NativeSlice`1(NativeArray<T> array, int start, int length) { }

	[Address(RVA = "0x1021350", Offset = "0x1021350", Length = "0x124")]
	[Token(Token = "0x60000F0")]
	[WriteAccessRequired]
	public void CopyFrom(NativeSlice<T> slice) { }

	[Address(RVA = "0x10215F4", Offset = "0x10215F4", Length = "0x34")]
	[Token(Token = "0x60000F6")]
	public override bool Equals(NativeSlice<T> other) { }

	[Address(RVA = "0x1021628", Offset = "0x1021628", Length = "0xFC")]
	[Token(Token = "0x60000F7")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x102110C", Offset = "0x102110C", Length = "0x110")]
	[Token(Token = "0x60000EE")]
	public T get_Item(int index) { }

	[Address(RVA = "0x102147C", Offset = "0x102147C", Length = "0x8")]
	[Token(Token = "0x60000F2")]
	public int get_Length() { }

	[Address(RVA = "0x1021474", Offset = "0x1021474", Length = "0x8")]
	[Token(Token = "0x60000F1")]
	public int get_Stride() { }

	[Address(RVA = "0x1021484", Offset = "0x1021484", Length = "0x70")]
	[Token(Token = "0x60000F3")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0x1021724", Offset = "0x1021724", Length = "0x20")]
	[Token(Token = "0x60000F8")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1021038", Offset = "0x1021038", Length = "0x54")]
	[Token(Token = "0x60000EC")]
	public static NativeSlice<T> op_Implicit(NativeArray<T> array) { }

	[Address(RVA = "0x102121C", Offset = "0x102121C", Length = "0x134")]
	[Token(Token = "0x60000EF")]
	[WriteAccessRequired]
	public void set_Item(int index, T value) { }

	[Address(RVA = "0x10214F4", Offset = "0x10214F4", Length = "0x7C")]
	[Token(Token = "0x60000F4")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x1021570", Offset = "0x1021570", Length = "0x84")]
	[Token(Token = "0x60000F5")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

