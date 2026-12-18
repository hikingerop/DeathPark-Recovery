namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200056B")]
internal class GradientRemap : LinkedPoolItem<GradientRemap>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001314")]
	public int origIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001315")]
	public int destIndex; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001316")]
	public RectInt location; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001317")]
	public GradientRemap next; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001318")]
	public TextureId atlas; //Field offset: 0x38

	[Address(RVA = "0x1BE5C60", Offset = "0x1BE5C60", Length = "0x48")]
	[Token(Token = "0x600267B")]
	public GradientRemap() { }

	[Address(RVA = "0x1BE5CBC", Offset = "0x1BE5CBC", Length = "0x68")]
	[Token(Token = "0x600267A")]
	public void Reset() { }

}

