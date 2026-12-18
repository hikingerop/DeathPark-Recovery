namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000568")]
internal class VectorImageRenderInfo : LinkedPoolItem<VectorImageRenderInfo>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400130E")]
	public int useCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400130F")]
	public GradientRemap firstGradientRemap; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001310")]
	public Alloc gradientSettingsAlloc; //Field offset: 0x28

	[Address(RVA = "0x1BE59B4", Offset = "0x1BE59B4", Length = "0x48")]
	[Token(Token = "0x6002674")]
	public VectorImageRenderInfo() { }

	[Address(RVA = "0x1BE5A18", Offset = "0x1BE5A18", Length = "0x10")]
	[Token(Token = "0x6002673")]
	public void Reset() { }

}

