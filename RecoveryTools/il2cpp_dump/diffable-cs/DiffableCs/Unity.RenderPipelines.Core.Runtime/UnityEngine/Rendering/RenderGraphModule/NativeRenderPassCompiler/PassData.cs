namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[Token(Token = "0x200028E")]
internal struct PassData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B8C")]
	public int passId; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000B8D")]
	public RenderGraphPassType type; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B8E")]
	public bool hasFoveatedRasterization; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000B8F")]
	public int tag; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B90")]
	public PassMergeState mergeState; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000B91")]
	public int nativePassIndex; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B92")]
	public int nativeSubPassIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000B93")]
	public int firstInput; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B94")]
	public int numInputs; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000B95")]
	public int firstOutput; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B96")]
	public int numOutputs; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000B97")]
	public int firstFragment; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B98")]
	public int numFragments; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000B99")]
	public int firstFragmentInput; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B9A")]
	public int numFragmentInputs; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000B9B")]
	public int firstRandomAccessResource; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B9C")]
	public int numRandomAccessResources; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000B9D")]
	public int firstCreate; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B9E")]
	public int numCreated; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000B9F")]
	public int firstDestroy; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BA0")]
	public int numDestroyed; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000BA1")]
	public int fragmentInfoWidth; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BA2")]
	public int fragmentInfoHeight; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000BA3")]
	public int fragmentInfoVolumeDepth; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BA4")]
	public int fragmentInfoSamples; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000BA5")]
	public int waitOnGraphicsFencePassId; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000BA6")]
	public bool asyncCompute; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x4000BA7")]
	public bool hasSideEffects; //Field offset: 0x69
	[FieldOffset(Offset = "0x6A")]
	[Token(Token = "0x4000BA8")]
	public bool culled; //Field offset: 0x6A
	[FieldOffset(Offset = "0x6B")]
	[Token(Token = "0x4000BA9")]
	public bool beginNativeSubpass; //Field offset: 0x6B
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000BAA")]
	public bool fragmentInfoValid; //Field offset: 0x6C
	[FieldOffset(Offset = "0x6D")]
	[Token(Token = "0x4000BAB")]
	public bool fragmentInfoHasDepth; //Field offset: 0x6D
	[FieldOffset(Offset = "0x6E")]
	[Token(Token = "0x4000BAC")]
	public bool insertGraphicsFence; //Field offset: 0x6E

	[Address(RVA = "0x1988160", Offset = "0x1988160", Length = "0x70")]
	[Token(Token = "0x60011D0")]
	public PassData(in RenderGraphPass pass, int passIndex) { }

	[Address(RVA = "0x1988540", Offset = "0x1988540", Length = "0x1A0")]
	[Token(Token = "0x60011DD")]
	internal void AddFirstUse(ResourceHandle h, CompilerContextData ctx) { }

	[Address(RVA = "0x19884E8", Offset = "0x19884E8", Length = "0x24")]
	[Token(Token = "0x60011DA")]
	internal void AddFragment(ResourceHandle h, CompilerContextData ctx) { }

	[Address(RVA = "0x198850C", Offset = "0x198850C", Length = "0x24")]
	[Token(Token = "0x60011DB")]
	internal void AddFragmentInput(ResourceHandle h, CompilerContextData ctx) { }

	[Address(RVA = "0x19886E0", Offset = "0x19886E0", Length = "0x1A0")]
	[Token(Token = "0x60011DE")]
	internal void AddLastUse(ResourceHandle h, CompilerContextData ctx) { }

	[Address(RVA = "0x1988530", Offset = "0x1988530", Length = "0x10")]
	[Token(Token = "0x60011DC")]
	internal void AddRandomAccessResource() { }

	[Address(RVA = "0x19883A0", Offset = "0x19883A0", Length = "0x58")]
	[IsReadOnly]
	[Token(Token = "0x60011D6")]
	public ReadOnlySpan<ResourceHandle> FirstUsedResources(CompilerContextData ctx) { }

	[Address(RVA = "0x1988348", Offset = "0x1988348", Length = "0x58")]
	[IsReadOnly]
	[Token(Token = "0x60011D5")]
	public ReadOnlySpan<PassFragmentData> FragmentInputs(CompilerContextData ctx) { }

	[Address(RVA = "0x19882F0", Offset = "0x19882F0", Length = "0x58")]
	[IsReadOnly]
	[Token(Token = "0x60011D4")]
	public ReadOnlySpan<PassFragmentData> Fragments(CompilerContextData ctx) { }

	[Address(RVA = "0x19880F8", Offset = "0x19880F8", Length = "0x68")]
	[Token(Token = "0x60011CF")]
	public Name GetName(CompilerContextData ctx) { }

	[Address(RVA = "0x1988298", Offset = "0x1988298", Length = "0x58")]
	[IsReadOnly]
	[Token(Token = "0x60011D3")]
	public ReadOnlySpan<PassInputData> Inputs(CompilerContextData ctx) { }

	[Address(RVA = "0x1988880", Offset = "0x1988880", Length = "0x18C")]
	[IsReadOnly]
	[Token(Token = "0x60011DF")]
	internal bool IsUsedAsFragment(ResourceHandle h, CompilerContextData ctx) { }

	[Address(RVA = "0x1988450", Offset = "0x1988450", Length = "0x58")]
	[IsReadOnly]
	[Token(Token = "0x60011D8")]
	public ReadOnlySpan<ResourceHandle> LastUsedResources(CompilerContextData ctx) { }

	[Address(RVA = "0x1988240", Offset = "0x1988240", Length = "0x58")]
	[IsReadOnly]
	[Token(Token = "0x60011D2")]
	public ReadOnlySpan<PassOutputData> Outputs(CompilerContextData ctx) { }

	[Address(RVA = "0x19883F8", Offset = "0x19883F8", Length = "0x58")]
	[Token(Token = "0x60011D7")]
	public ReadOnlySpan<PassRandomWriteData> RandomWriteTextures(CompilerContextData ctx) { }

	[Address(RVA = "0x19881D0", Offset = "0x19881D0", Length = "0x70")]
	[Token(Token = "0x60011D1")]
	public void ResetAndInitialize(in RenderGraphPass pass, int passIndex) { }

	[Address(RVA = "0x19884A8", Offset = "0x19884A8", Length = "0x40")]
	[Token(Token = "0x60011D9")]
	private void SetupAndValidateFragmentInfo(ResourceHandle h, CompilerContextData ctx) { }

}

