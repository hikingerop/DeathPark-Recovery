namespace UnityEngine.UIElements;

[Token(Token = "0x20002AE")]
internal class MeshGenerationNodeImpl : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AD1")]
	private GCHandle m_SelfHandle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AD2")]
	private Entry m_ParentEntry; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AD3")]
	private EntryRecorder m_EntryRecorder; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AD4")]
	private bool <disposed>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x17000391")]
	protected private bool disposed
	{
		[Address(RVA = "0x1CC5210", Offset = "0x1CC5210", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60012B1")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC5218", Offset = "0x1CC5218", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60012B2")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1CC50B0", Offset = "0x1CC50B0", Length = "0x28")]
	[Token(Token = "0x60012A9")]
	public MeshGenerationNodeImpl() { }

	[Address(RVA = "0x1CC5220", Offset = "0x1CC5220", Length = "0x64")]
	[Token(Token = "0x60012B3")]
	public override void Dispose() { }

	[Address(RVA = "0x1CC5284", Offset = "0x1CC5284", Length = "0x44")]
	[Token(Token = "0x60012B4")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1CC4FA4", Offset = "0x1CC4FA4", Length = "0xEC")]
	[Token(Token = "0x60012B0")]
	public void DrawGradients(NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, VectorImage gradientsOwner) { }

	[Address(RVA = "0x1CC4E30", Offset = "0x1CC4E30", Length = "0xBC")]
	[Token(Token = "0x60012AF")]
	public void DrawMesh(NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, Texture texture = null, bool skipAtlas = false) { }

	[Address(RVA = "0x1CC5210", Offset = "0x1CC5210", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60012B1")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1CC51F0", Offset = "0x1CC51F0", Length = "0xC")]
	[Token(Token = "0x60012AC")]
	public void GetNode(out MeshGenerationNode node) { }

	[Address(RVA = "0x1CC5208", Offset = "0x1CC5208", Length = "0x8")]
	[Token(Token = "0x60012AE")]
	public Entry GetParentEntry() { }

	[Address(RVA = "0x1CC51FC", Offset = "0x1CC51FC", Length = "0xC")]
	[Token(Token = "0x60012AD")]
	public void GetUnsafeNode(out UnsafeMeshGenerationNode node) { }

	[Address(RVA = "0x1CC50D8", Offset = "0x1CC50D8", Length = "0x98")]
	[Token(Token = "0x60012AA")]
	public void Init(Entry parentEntry, EntryRecorder entryRecorder, bool safe) { }

	[Address(RVA = "0x1CC5170", Offset = "0x1CC5170", Length = "0x80")]
	[Token(Token = "0x60012AB")]
	public void Reset() { }

	[Address(RVA = "0x1CC5218", Offset = "0x1CC5218", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60012B2")]
	private void set_disposed(bool value) { }

}

