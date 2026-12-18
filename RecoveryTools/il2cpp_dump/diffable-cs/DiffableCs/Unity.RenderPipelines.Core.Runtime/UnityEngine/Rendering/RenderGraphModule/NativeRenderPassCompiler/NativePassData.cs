namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[Token(Token = "0x2000296")]
internal struct NativePassData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BDC")]
	public FixedAttachmentArray<LoadAudit> loadAudit; //Field offset: 0x0
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000BDD")]
	public FixedAttachmentArray<StoreAudit> storeAudit; //Field offset: 0x44
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000BDE")]
	public PassBreakAudit breakAudit; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000BDF")]
	public FixedAttachmentArray<PassFragmentData> fragments; //Field offset: 0xD0
	[FieldOffset(Offset = "0x194")]
	[Token(Token = "0x4000BE0")]
	public FixedAttachmentArray<NativePassAttachment> attachments; //Field offset: 0x194
	[FieldOffset(Offset = "0x298")]
	[Token(Token = "0x4000BE1")]
	public int firstGraphPass; //Field offset: 0x298
	[FieldOffset(Offset = "0x29C")]
	[Token(Token = "0x4000BE2")]
	public int lastGraphPass; //Field offset: 0x29C
	[FieldOffset(Offset = "0x2A0")]
	[Token(Token = "0x4000BE3")]
	public int numGraphPasses; //Field offset: 0x2A0
	[FieldOffset(Offset = "0x2A4")]
	[Token(Token = "0x4000BE4")]
	public int firstNativeSubPass; //Field offset: 0x2A4
	[FieldOffset(Offset = "0x2A8")]
	[Token(Token = "0x4000BE5")]
	public int numNativeSubPasses; //Field offset: 0x2A8
	[FieldOffset(Offset = "0x2AC")]
	[Token(Token = "0x4000BE6")]
	public int width; //Field offset: 0x2AC
	[FieldOffset(Offset = "0x2B0")]
	[Token(Token = "0x4000BE7")]
	public int height; //Field offset: 0x2B0
	[FieldOffset(Offset = "0x2B4")]
	[Token(Token = "0x4000BE8")]
	public int volumeDepth; //Field offset: 0x2B4
	[FieldOffset(Offset = "0x2B8")]
	[Token(Token = "0x4000BE9")]
	public int samples; //Field offset: 0x2B8
	[FieldOffset(Offset = "0x2BC")]
	[Token(Token = "0x4000BEA")]
	public bool hasDepth; //Field offset: 0x2BC
	[FieldOffset(Offset = "0x2BD")]
	[Token(Token = "0x4000BEB")]
	public bool hasFoveatedRasterization; //Field offset: 0x2BD

	[Address(RVA = "0x1988F44", Offset = "0x1988F44", Length = "0x1D4")]
	[Token(Token = "0x60011E6")]
	public NativePassData(ref PassData pass, CompilerContextData ctx) { }

	[Address(RVA = "0x198AF60", Offset = "0x198AF60", Length = "0x318")]
	[Token(Token = "0x60011F0")]
	private void AddDepthAttachmentFirstDuringMerge(CompilerContextData contextData, in PassFragmentData depthAttachment) { }

	[Address(RVA = "0x1989D98", Offset = "0x1989D98", Length = "0x824")]
	[Token(Token = "0x60011EC")]
	public static PassBreakAudit CanMerge(CompilerContextData contextData, int activeNativePassId, int passIdToMerge) { }

	[Address(RVA = "0x198A960", Offset = "0x198A960", Length = "0x600")]
	[Token(Token = "0x60011EE")]
	private static bool CanMergeNativeSubPass(CompilerContextData contextData, NativePassData nativePass, PassData passToMerge) { }

	[Address(RVA = "0x19898C8", Offset = "0x19898C8", Length = "0x148")]
	[Token(Token = "0x60011E8")]
	public void Clear() { }

	[Address(RVA = "0x1989C5C", Offset = "0x1989C5C", Length = "0x13C")]
	[IsReadOnly]
	[Token(Token = "0x60011EB")]
	public void GetGraphPassNames(CompilerContextData ctx, DynamicArray<Name> dest) { }

	[Address(RVA = "0x19897E0", Offset = "0x19897E0", Length = "0xE8")]
	[Token(Token = "0x60011E7")]
	public SubPassFlags GetSubPassFlagForMerging() { }

	[Address(RVA = "0x1989A20", Offset = "0x1989A20", Length = "0x23C")]
	[IsReadOnly]
	[Token(Token = "0x60011EA")]
	public ReadOnlySpan<PassData> GraphPasses(CompilerContextData ctx, out NativeArray<PassData>& actualPasses) { }

	[Address(RVA = "0x1989A10", Offset = "0x1989A10", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x60011E9")]
	public bool IsValid() { }

	[Address(RVA = "0x198B7F4", Offset = "0x198B7F4", Length = "0x148")]
	[Token(Token = "0x60011F2")]
	public static void SetPassStatesForNativePass(CompilerContextData contextData, int nativePassId) { }

	[Address(RVA = "0x198A714", Offset = "0x198A714", Length = "0x24C")]
	[Token(Token = "0x60011ED")]
	private static bool TotalAttachmentsSizeExceedPixelStorageLimit(CompilerContextData contextData, ref NativePassData nativePass, ref FixedAttachmentArray<PassFragmentData>& attachmentsToTryAdding) { }

	[Address(RVA = "0x198B278", Offset = "0x198B278", Length = "0x57C")]
	[Token(Token = "0x60011F1")]
	public static PassBreakAudit TryMerge(CompilerContextData contextData, int activeNativePassId, int passIdToMerge) { }

	[Address(RVA = "0x1989118", Offset = "0x1989118", Length = "0x6C8")]
	[Token(Token = "0x60011EF")]
	public static void TryMergeNativeSubPass(CompilerContextData contextData, ref NativePassData nativePass, ref PassData passToMerge) { }

}

