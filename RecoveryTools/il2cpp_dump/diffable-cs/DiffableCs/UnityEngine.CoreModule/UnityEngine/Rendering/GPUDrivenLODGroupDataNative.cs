namespace UnityEngine.Rendering;

[Token(Token = "0x2000360")]
[UsedByNativeCode]
internal struct GPUDrivenLODGroupDataNative
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B07")]
	public Int32* lodGroupID; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B08")]
	public Int32* lodOffset; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B09")]
	public Int32* lodCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B0A")]
	public LODFadeMode* fadeMode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B0B")]
	public Vector3* worldSpaceReferencePoint; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B0C")]
	public Single* worldSpaceSize; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B0D")]
	public Int16* renderersCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B0E")]
	public Boolean* lastLODIsBillboard; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B0F")]
	public Byte* forceLODMask; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B10")]
	public int lodGroupCount; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B11")]
	public Int32* invalidLODGroupID; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B12")]
	public int invalidLODGroupCount; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B13")]
	public Int16* lodRenderersCount; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B14")]
	public Single* lodScreenRelativeTransitionHeight; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B15")]
	public Single* lodFadeTransitionWidth; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000B16")]
	public int lodDataCount; //Field offset: 0x78

}

