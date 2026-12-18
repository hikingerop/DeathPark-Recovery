namespace UnityEngine.Rendering;

[Token(Token = "0x20001C5")]
public struct GPUSort
{
	[Token(Token = "0x20001C7")]
	internal struct Args
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008D9")]
		public uint count; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008DA")]
		public uint maxDepth; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008DB")]
		public GraphicsBuffer inputKeys; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008DC")]
		public GraphicsBuffer inputValues; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008DD")]
		public SupportResources resources; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008DE")]
		internal int workGroupCount; //Field offset: 0x28

	}

	[Token(Token = "0x20001C8")]
	internal struct RenderGraphResources
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008DF")]
		public BufferHandle sortBufferKeys; //Field offset: 0x0
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008E0")]
		public BufferHandle sortBufferValues; //Field offset: 0xC

		[Address(RVA = "0x19511DC", Offset = "0x19511DC", Length = "0xFC")]
		[Token(Token = "0x6000D50")]
		public static RenderGraphResources Create(int count, RenderGraph renderGraph, RenderGraphBuilder builder) { }

	}

	[Token(Token = "0x20001C6")]
	private enum Stage
	{
		LocalBMS = 0,
		LocalDisperse = 1,
		BigFlip = 2,
		BigDisperse = 3,
	}

	[Token(Token = "0x20001C9")]
	internal struct SupportResources
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008E1")]
		public GraphicsBuffer sortBufferKeys; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008E2")]
		public GraphicsBuffer sortBufferValues; //Field offset: 0x8

		[Address(RVA = "0x1951360", Offset = "0x1951360", Length = "0x38")]
		[Token(Token = "0x6000D52")]
		public void Dispose() { }

		[Address(RVA = "0x19512D8", Offset = "0x19512D8", Length = "0x88")]
		[Token(Token = "0x6000D51")]
		public static SupportResources Load(RenderGraphResources renderGraphResources) { }

	}

	[Token(Token = "0x20001CA")]
	internal struct SystemResources
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008E3")]
		public ComputeShader computeAsset; //Field offset: 0x0

	}

	[Token(Token = "0x40008D1")]
	private const uint kWorkGroupSize = 1024; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D2")]
	private LocalKeyword[] m_Keywords; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008D3")]
	private SystemResources resources; //Field offset: 0x8

	[Address(RVA = "0x19509D4", Offset = "0x19509D4", Length = "0x1A4")]
	[Token(Token = "0x6000D4B")]
	public GPUSort(SystemResources resources) { }

	[Address(RVA = "0x1950E2C", Offset = "0x1950E2C", Length = "0x1B8")]
	[Token(Token = "0x6000D4D")]
	private void CopyBuffer(CommandBuffer cmd, GraphicsBuffer src, GraphicsBuffer dst) { }

	[Address(RVA = "0x1950FF4", Offset = "0x1950FF4", Length = "0x1E8")]
	[Token(Token = "0x6000D4F")]
	public void Dispatch(CommandBuffer cmd, Args args) { }

	[Address(RVA = "0x1950B78", Offset = "0x1950B78", Length = "0x2B4")]
	[Token(Token = "0x6000D4C")]
	private void DispatchStage(CommandBuffer cmd, Args args, uint h, Stage stage) { }

	[Address(RVA = "0x1950FE4", Offset = "0x1950FE4", Length = "0x10")]
	[Token(Token = "0x6000D4E")]
	internal static int DivRoundUp(int x, int y) { }

}

