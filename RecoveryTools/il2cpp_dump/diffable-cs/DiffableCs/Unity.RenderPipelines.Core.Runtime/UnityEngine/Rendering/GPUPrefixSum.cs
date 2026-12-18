namespace UnityEngine.Rendering;

[Token(Token = "0x20001BC")]
public struct GPUPrefixSum
{
	[Token(Token = "0x20001C1")]
	internal struct DirectArgs
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008B7")]
		public bool exclusive; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008B8")]
		public int inputCount; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008B9")]
		public GraphicsBuffer input; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008BA")]
		public SupportResources supportResources; //Field offset: 0x10

	}

	[Token(Token = "0x20001C2")]
	internal struct IndirectDirectArgs
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008BB")]
		public bool exclusive; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008BC")]
		public int inputCountBufferByteOffset; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008BD")]
		public ComputeBuffer inputCountBuffer; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008BE")]
		public GraphicsBuffer input; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008BF")]
		public SupportResources supportResources; //Field offset: 0x18

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\Utilities\\GPUPrefixSum\\GPUPrefixSum.Data.cs")]
	[Token(Token = "0x20001BE")]
	internal struct LevelOffsets
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008A3")]
		public uint count; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008A4")]
		public uint offset; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008A5")]
		public uint parentOffset; //Field offset: 0x8

	}

	[Token(Token = "0x20001BF")]
	internal struct RenderGraphResources
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008A6")]
		internal int alignedElementCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008A7")]
		internal int maxBufferCount; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008A8")]
		internal int maxLevelCount; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008A9")]
		internal BufferHandle prefixBuffer0; //Field offset: 0xC
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008AA")]
		internal BufferHandle prefixBuffer1; //Field offset: 0x18
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40008AB")]
		internal BufferHandle totalLevelCountBuffer; //Field offset: 0x24
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40008AC")]
		internal BufferHandle levelOffsetBuffer; //Field offset: 0x30
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40008AD")]
		internal BufferHandle indirectDispatchArgsBuffer; //Field offset: 0x3C

		[Token(Token = "0x170001B0")]
		public BufferHandle output
		{
			[Address(RVA = "0x194FFE0", Offset = "0x194FFE0", Length = "0x10")]
			[Token(Token = "0x6000D3F")]
			 get { } //Length: 16
		}

		[Address(RVA = "0x194FFF0", Offset = "0x194FFF0", Length = "0x5C")]
		[Token(Token = "0x6000D40")]
		public static RenderGraphResources Create(int newMaxElementCount, RenderGraph renderGraph, RenderGraphBuilder builder, bool outputIsTemp = false) { }

		[Address(RVA = "0x194FFE0", Offset = "0x194FFE0", Length = "0x10")]
		[Token(Token = "0x6000D3F")]
		public BufferHandle get_output() { }

		[Address(RVA = "0x195004C", Offset = "0x195004C", Length = "0x314")]
		[Token(Token = "0x6000D41")]
		private void Initialize(int newMaxElementCount, RenderGraph renderGraph, RenderGraphBuilder builder, bool outputIsTemp = false) { }

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\Utilities\\GPUPrefixSum\\GPUPrefixSum.Data.cs")]
	[Token(Token = "0x20001BD")]
	public static class ShaderDefs
	{
		[Token(Token = "0x400089F")]
		public const int GroupSize = 128; //Field offset: 0x0
		[Token(Token = "0x40008A0")]
		public const int ArgsBufferStride = 16; //Field offset: 0x0
		[Token(Token = "0x40008A1")]
		public const int ArgsBufferUpper = 0; //Field offset: 0x0
		[Token(Token = "0x40008A2")]
		public const int ArgsBufferLower = 8; //Field offset: 0x0

		[Address(RVA = "0x194FF70", Offset = "0x194FF70", Length = "0x18")]
		[Token(Token = "0x6000D3D")]
		public static int AlignUpGroup(int value) { }

		[Address(RVA = "0x194FF88", Offset = "0x194FF88", Length = "0x58")]
		[Token(Token = "0x6000D3E")]
		public static void CalculateTotalBufferSize(int maxElementCount, out int totalSize, out int levelCounts) { }

		[Address(RVA = "0x194FF58", Offset = "0x194FF58", Length = "0x18")]
		[Token(Token = "0x6000D3C")]
		public static int DivUpGroup(int value) { }

	}

	[Token(Token = "0x20001C4")]
	private static class ShaderIDs
	{
		[Token(Token = "0x40008C8")]
		public static readonly int _InputBuffer; //Field offset: 0x0
		[Token(Token = "0x40008C9")]
		public static readonly int _OutputBuffer; //Field offset: 0x4
		[Token(Token = "0x40008CA")]
		public static readonly int _InputCountBuffer; //Field offset: 0x8
		[Token(Token = "0x40008CB")]
		public static readonly int _TotalLevelsBuffer; //Field offset: 0xC
		[Token(Token = "0x40008CC")]
		public static readonly int _OutputTotalLevelsBuffer; //Field offset: 0x10
		[Token(Token = "0x40008CD")]
		public static readonly int _OutputDispatchLevelArgsBuffer; //Field offset: 0x14
		[Token(Token = "0x40008CE")]
		public static readonly int _LevelsOffsetsBuffer; //Field offset: 0x18
		[Token(Token = "0x40008CF")]
		public static readonly int _OutputLevelsOffsetsBuffer; //Field offset: 0x1C
		[Token(Token = "0x40008D0")]
		public static readonly int _PrefixSumIntArgs; //Field offset: 0x20

		[Address(RVA = "0x19507CC", Offset = "0x19507CC", Length = "0x208")]
		[Token(Token = "0x6000D4A")]
		private static ShaderIDs() { }

	}

	[Token(Token = "0x20001C0")]
	internal struct SupportResources
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008AE")]
		internal bool ownsResources; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008AF")]
		internal int alignedElementCount; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008B0")]
		internal int maxBufferCount; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008B1")]
		internal int maxLevelCount; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008B2")]
		internal GraphicsBuffer prefixBuffer0; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008B3")]
		internal GraphicsBuffer prefixBuffer1; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008B4")]
		internal GraphicsBuffer totalLevelCountBuffer; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008B5")]
		internal GraphicsBuffer levelOffsetBuffer; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40008B6")]
		internal GraphicsBuffer indirectDispatchArgsBuffer; //Field offset: 0x30

		[Token(Token = "0x170001B1")]
		public GraphicsBuffer output
		{
			[Address(RVA = "0x1950360", Offset = "0x1950360", Length = "0x8")]
			[Token(Token = "0x6000D42")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x19507BC", Offset = "0x19507BC", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000D48")]
		internal static void <Dispose>g__TryFreeBuffer|15_0(GraphicsBuffer resource) { }

		[Address(RVA = "0x1950368", Offset = "0x1950368", Length = "0x68")]
		[Token(Token = "0x6000D43")]
		public static SupportResources Create(int maxElementCount) { }

		[Address(RVA = "0x1950744", Offset = "0x1950744", Length = "0x78")]
		[Token(Token = "0x6000D47")]
		public void Dispose() { }

		[Address(RVA = "0x1950360", Offset = "0x1950360", Length = "0x8")]
		[Token(Token = "0x6000D42")]
		public GraphicsBuffer get_output() { }

		[Address(RVA = "0x1950608", Offset = "0x1950608", Length = "0x5C")]
		[Token(Token = "0x6000D44")]
		public static SupportResources Load(RenderGraphResources shaderGraphResources) { }

		[Address(RVA = "0x1950664", Offset = "0x1950664", Length = "0xE0")]
		[Token(Token = "0x6000D46")]
		private void LoadFromShaderGraph(RenderGraphResources shaderGraphResources) { }

		[Address(RVA = "0x19503D0", Offset = "0x19503D0", Length = "0x238")]
		[Token(Token = "0x6000D45")]
		internal void Resize(int newMaxElementCount) { }

	}

	[Token(Token = "0x20001C3")]
	internal struct SystemResources
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008C0")]
		public ComputeShader computeAsset; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008C1")]
		internal int kernelCalculateLevelDispatchArgsFromConst; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008C2")]
		internal int kernelCalculateLevelDispatchArgsFromBuffer; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008C3")]
		internal int kernelPrefixSumOnGroup; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008C4")]
		internal int kernelPrefixSumOnGroupExclusive; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008C5")]
		internal int kernelPrefixSumNextInput; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008C6")]
		internal int kernelPrefixSumResolveParent; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008C7")]
		internal int kernelPrefixSumResolveParentExclusive; //Field offset: 0x20

		[Address(RVA = "0x194F5FC", Offset = "0x194F5FC", Length = "0x1B8")]
		[Token(Token = "0x6000D49")]
		internal void LoadKernels() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400089E")]
	private SystemResources resources; //Field offset: 0x0

	[Address(RVA = "0x194F5E8", Offset = "0x194F5E8", Length = "0x14")]
	[Token(Token = "0x6000D37")]
	public GPUPrefixSum(SystemResources resources) { }

	[Address(RVA = "0x194FB68", Offset = "0x194FB68", Length = "0x1FC")]
	[Token(Token = "0x6000D3A")]
	public void DispatchDirect(CommandBuffer cmdBuffer, in DirectArgs arguments) { }

	[Address(RVA = "0x194FD64", Offset = "0x194FD64", Length = "0x1F4")]
	[Token(Token = "0x6000D3B")]
	public void DispatchIndirect(CommandBuffer cmdBuffer, in IndirectDirectArgs arguments) { }

	[Address(RVA = "0x194F7C8", Offset = "0x194F7C8", Length = "0x3A0")]
	[Token(Token = "0x6000D39")]
	internal void ExecuteCommonIndirect(CommandBuffer cmdBuffer, GraphicsBuffer inputBuffer, in SupportResources supportResources, bool isExclusive) { }

	[Address(RVA = "0x194F7B4", Offset = "0x194F7B4", Length = "0x14")]
	[Token(Token = "0x6000D38")]
	private Vector4 PackPrefixSumArgs(int a, int b, int c, int d) { }

}

