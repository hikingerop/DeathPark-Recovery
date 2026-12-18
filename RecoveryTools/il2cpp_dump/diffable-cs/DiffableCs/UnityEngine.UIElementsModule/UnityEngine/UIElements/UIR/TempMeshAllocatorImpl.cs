namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200055B")]
internal class TempMeshAllocatorImpl : IDisposable
{
	[Token(Token = "0x200055C")]
	private struct ThreadData
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40012BF")]
		public List<IntPtr> allocations; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40012BA")]
	private GCHandle m_GCHandle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40012BB")]
	private ThreadData[] m_ThreadData; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40012BC")]
	private TempAllocator<Vertex> m_VertexPool; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40012BD")]
	private TempAllocator<UInt16> m_IndexPool; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40012BE")]
	private bool <disposed>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x170009B5")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BE2140", Offset = "0x1BE2140", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002624")]
		 get { } //Length: 8
		[Address(RVA = "0x1BE2148", Offset = "0x1BE2148", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002625")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BE1A64", Offset = "0x1BE1A64", Length = "0x1A8")]
	[Token(Token = "0x600261F")]
	public TempMeshAllocatorImpl() { }

	[Address(RVA = "0xF56900", Offset = "0xF56900", Length = "0x178")]
	[Token(Token = "0x6002621")]
	private NativeSlice<T> Allocate(int count, int alignment) { }

	[Address(RVA = "0x1BE1C18", Offset = "0x1BE1C18", Length = "0x254")]
	[Token(Token = "0x6002622")]
	public void AllocateTempMesh(int vertexCount, int indexCount, out NativeSlice<Vertex>& vertices, out NativeSlice<UInt16>& indices) { }

	[Address(RVA = "0x1BE1E74", Offset = "0x1BE1E74", Length = "0x2CC")]
	[Token(Token = "0x6002623")]
	public void Clear() { }

	[Address(RVA = "0x1BE1C0C", Offset = "0x1BE1C0C", Length = "0xC")]
	[Token(Token = "0x6002620")]
	public void CreateNativeHandle(out TempMeshAllocator allocator) { }

	[Address(RVA = "0x1BE2150", Offset = "0x1BE2150", Length = "0x64")]
	[Token(Token = "0x6002626")]
	public override void Dispose() { }

	[Address(RVA = "0x1BE21B4", Offset = "0x1BE21B4", Length = "0xA4")]
	[Token(Token = "0x6002627")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1BE2140", Offset = "0x1BE2140", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002624")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BE2148", Offset = "0x1BE2148", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002625")]
	private void set_disposed(bool value) { }

}

