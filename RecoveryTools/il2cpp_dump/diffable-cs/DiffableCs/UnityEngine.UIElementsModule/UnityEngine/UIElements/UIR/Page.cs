namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200057A")]
internal class Page : IDisposable
{
	[Token(Token = "0x200057B")]
	internal class DataSet : IDisposable
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001387")]
		private bool <disposed>k__BackingField; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001388")]
		public GPUBuffer<T> gpuData; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001389")]
		public NativeArray<T> cpuData; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400138A")]
		public NativeArray<GfxUpdateBufferRange> updateRanges; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400138B")]
		public GPUBufferAllocator allocator; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400138C")]
		private readonly uint m_UpdateRangePoolSize; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400138D")]
		private uint m_ElemStride; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400138E")]
		private uint m_UpdateRangeMin; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400138F")]
		private uint m_UpdateRangeMax; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001390")]
		private uint m_UpdateRangesEnqueued; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001391")]
		private uint m_UpdateRangesBatchStart; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001392")]
		private bool m_UpdateRangesSaturated; //Field offset: 0x0

		[Token(Token = "0x170009CE")]
		protected private bool disposed
		{
			[Address(RVA = "0xFB7FE4", Offset = "0xFB7FE4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60026D4")]
			 get { } //Length: 8
			[Address(RVA = "0xFB7FEC", Offset = "0xFB7FEC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60026D5")]
			private set { } //Length: 8
		}

		[Address(RVA = "0xFB7E68", Offset = "0xFB7E68", Length = "0x17C")]
		[Token(Token = "0x60026D3")]
		public DataSet`1(GPUBufferType bufferType, uint totalCount, uint maxQueuedFrameCount, uint updateRangePoolSize, bool mockBuffer) { }

		[Address(RVA = "0xFB7FF4", Offset = "0xFB7FF4", Length = "0x7C")]
		[Token(Token = "0x60026D6")]
		public override void Dispose() { }

		[Address(RVA = "0xFB8070", Offset = "0xFB8070", Length = "0x9C")]
		[Token(Token = "0x60026D7")]
		public void Dispose(bool disposing) { }

		[Address(RVA = "0xFB7FE4", Offset = "0xFB7FE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60026D4")]
		protected bool get_disposed() { }

		[Address(RVA = "0xFB82B8", Offset = "0xFB82B8", Length = "0x50")]
		[Token(Token = "0x60026D9")]
		private bool HasMappedBufferRange() { }

		[Address(RVA = "0xFB810C", Offset = "0xFB810C", Length = "0x1AC")]
		[Token(Token = "0x60026D8")]
		public void RegisterUpdate(uint start, uint size) { }

		[Address(RVA = "0xFB85AC", Offset = "0xFB85AC", Length = "0x2C")]
		[Token(Token = "0x60026DD")]
		private void ResetUpdateState() { }

		[Address(RVA = "0xFB8350", Offset = "0xFB8350", Length = "0xF0")]
		[Token(Token = "0x60026DB")]
		public void SendFullRange() { }

		[Address(RVA = "0xFB8440", Offset = "0xFB8440", Length = "0x16C")]
		[Token(Token = "0x60026DC")]
		public void SendPartialRanges() { }

		[Address(RVA = "0xFB8308", Offset = "0xFB8308", Length = "0x48")]
		[Token(Token = "0x60026DA")]
		public void SendUpdates() { }

		[Address(RVA = "0xFB7FEC", Offset = "0xFB7FEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60026D5")]
		private void set_disposed(bool value) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001382")]
	private bool <disposed>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001383")]
	public DataSet<Vertex> vertices; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001384")]
	public DataSet<UInt16> indices; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001385")]
	public Page next; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001386")]
	public int framesEmpty; //Field offset: 0x30

	[Token(Token = "0x170009CC")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BEBEC0", Offset = "0x1BEBEC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60026CE")]
		 get { } //Length: 8
		[Address(RVA = "0x1BEBEC8", Offset = "0x1BEBEC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60026CF")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170009CD")]
	public bool isEmpty
	{
		[Address(RVA = "0x1BEBF60", Offset = "0x1BEBF60", Length = "0x48")]
		[Token(Token = "0x60026D2")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x1BEBD74", Offset = "0x1BEBD74", Length = "0x14C")]
	[Token(Token = "0x60026CD")]
	public Page(uint vertexMaxCount, uint indexMaxCount, uint maxQueuedFrameCount, bool mockPage) { }

	[Address(RVA = "0x1BEB15C", Offset = "0x1BEB15C", Length = "0x6C")]
	[Token(Token = "0x60026D0")]
	public override void Dispose() { }

	[Address(RVA = "0x1BEBED0", Offset = "0x1BEBED0", Length = "0x90")]
	[Token(Token = "0x60026D1")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1BEBEC0", Offset = "0x1BEBEC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60026CE")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BEBF60", Offset = "0x1BEBF60", Length = "0x48")]
	[Token(Token = "0x60026D2")]
	public bool get_isEmpty() { }

	[Address(RVA = "0x1BEBEC8", Offset = "0x1BEBEC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60026CF")]
	private void set_disposed(bool value) { }

}

