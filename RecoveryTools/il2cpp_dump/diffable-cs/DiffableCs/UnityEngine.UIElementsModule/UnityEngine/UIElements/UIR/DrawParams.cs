namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200057F")]
internal class DrawParams
{
	[Token(Token = "0x40013AE")]
	internal static readonly Rect k_UnlimitedRect; //Field offset: 0x0
	[Token(Token = "0x40013AF")]
	internal static readonly Rect k_FullNormalizedRect; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013B0")]
	internal readonly Stack<Matrix4x4> view; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013B1")]
	internal readonly Stack<Rect> scissor; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013B2")]
	internal readonly List<RenderTexture> renderTexture; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013B3")]
	internal readonly List<Material> defaultMaterial; //Field offset: 0x28

	[Address(RVA = "0x1BEC328", Offset = "0x1BEC328", Length = "0x64")]
	[Token(Token = "0x60026E0")]
	private static DrawParams() { }

	[Address(RVA = "0x1BEC1C4", Offset = "0x1BEC1C4", Length = "0x164")]
	[Token(Token = "0x60026DF")]
	public DrawParams() { }

	[Address(RVA = "0x1BEBFA8", Offset = "0x1BEBFA8", Length = "0x21C")]
	[Token(Token = "0x60026DE")]
	public void Reset() { }

}

