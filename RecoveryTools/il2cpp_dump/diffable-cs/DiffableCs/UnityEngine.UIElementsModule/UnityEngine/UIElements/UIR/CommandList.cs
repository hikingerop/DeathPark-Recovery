namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000518")]
internal class CommandList : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010C5")]
	public VisualElement m_Owner; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010C6")]
	private readonly IntPtr m_VertexDecl; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010C7")]
	private readonly IntPtr m_StencilState; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010C8")]
	public MaterialPropertyBlock constantProps; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010C9")]
	public MaterialPropertyBlock batchProps; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40010CA")]
	public GCHandle handle; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40010CB")]
	private List<SerializedCommand> m_Commands; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40010CC")]
	private Vector4[] m_GpuTextureData; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40010CD")]
	private NativeList<DrawBufferRange> m_DrawRanges; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40010CE")]
	private bool <disposed>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000979")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BC58D4", Offset = "0x1BC58D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002486")]
		 get { } //Length: 8
		[Address(RVA = "0x1BC58DC", Offset = "0x1BC58DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002487")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BC4FDC", Offset = "0x1BC4FDC", Length = "0x198")]
	[Token(Token = "0x6002480")]
	public CommandList(VisualElement owner, IntPtr vertexDecl, IntPtr stencilState) { }

	[Address(RVA = "0x1BC5708", Offset = "0x1BC5708", Length = "0x84")]
	[Token(Token = "0x6002484")]
	public void ApplyBatchProps() { }

	[Address(RVA = "0x1BC58E4", Offset = "0x1BC58E4", Length = "0x64")]
	[Token(Token = "0x6002488")]
	public override void Dispose() { }

	[Address(RVA = "0x1BC5948", Offset = "0x1BC5948", Length = "0x84")]
	[Token(Token = "0x6002489")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1BC578C", Offset = "0x1BC578C", Length = "0x148")]
	[Token(Token = "0x6002485")]
	public void DrawRanges(GPUBuffer<UInt16> ib, GPUBuffer<Vertex> vb, NativeSlice<DrawBufferRange> ranges) { }

	[Address(RVA = "0x1BC52B4", Offset = "0x1BC52B4", Length = "0x364")]
	[Token(Token = "0x6002482")]
	public void Execute() { }

	[Address(RVA = "0x1BC58D4", Offset = "0x1BC58D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002486")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BC5174", Offset = "0x1BC5174", Length = "0x140")]
	[Token(Token = "0x6002481")]
	public void Reset(VisualElement newOwner) { }

	[Address(RVA = "0x1BC58DC", Offset = "0x1BC58DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002487")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1BC5618", Offset = "0x1BC5618", Length = "0xF0")]
	[Token(Token = "0x6002483")]
	public void SetTexture(int name, Texture texture, int gpuDataOffset, Vector4 gpuData0, Vector4 gpuData1) { }

}

