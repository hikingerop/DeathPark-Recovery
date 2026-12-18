namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000061")]
public abstract class PostProcessEffectRenderer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400018D")]
	protected bool m_ResetHistory; //Field offset: 0x10

	[Address(RVA = "0x17C26D4", Offset = "0x17C26D4", Length = "0x10")]
	[Token(Token = "0x6000112")]
	protected PostProcessEffectRenderer() { }

	[Address(RVA = "0x17C26B4", Offset = "0x17C26B4", Length = "0x8")]
	[Token(Token = "0x600010D")]
	public override DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17C26B0", Offset = "0x17C26B0", Length = "0x4")]
	[Token(Token = "0x600010C")]
	public override void Init() { }

	[Address(RVA = "0x17C26C8", Offset = "0x17C26C8", Length = "0xC")]
	[Token(Token = "0x600010F")]
	public override void Release() { }

	[Token(Token = "0x6000110")]
	public abstract void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C26BC", Offset = "0x17C26BC", Length = "0xC")]
	[Token(Token = "0x600010E")]
	public override void ResetHistory() { }

	[Token(Token = "0x6000111")]
	internal abstract void SetSettings(PostProcessEffectSettings settings) { }

}

