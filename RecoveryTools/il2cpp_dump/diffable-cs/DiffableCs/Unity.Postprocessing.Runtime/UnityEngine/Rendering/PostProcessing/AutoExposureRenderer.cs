namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000015")]
internal sealed class AutoExposureRenderer : PostProcessEffectRenderer<AutoExposure>
{
	[Token(Token = "0x4000036")]
	private const int k_NumEyes = 2; //Field offset: 0x0
	[Token(Token = "0x4000037")]
	private const int k_NumAutoExposureTextures = 2; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000038")]
	private readonly RenderTexture[][] m_AutoExposurePool; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000039")]
	private Int32[] m_AutoExposurePingPong; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400003A")]
	private RenderTexture m_CurrentAutoExposure; //Field offset: 0x30

	[Address(RVA = "0x17ADB18", Offset = "0x17ADB18", Length = "0x148")]
	[Token(Token = "0x600001F")]
	public AutoExposureRenderer() { }

	[Address(RVA = "0x17ADC60", Offset = "0x17ADC60", Length = "0x1F4")]
	[Token(Token = "0x6000020")]
	private void CheckTexture(int eye, int id) { }

	[Address(RVA = "0x17AE4E4", Offset = "0x17AE4E4", Length = "0xE4")]
	[Token(Token = "0x6000022")]
	public virtual void Release() { }

	[Address(RVA = "0x17ADE54", Offset = "0x17ADE54", Length = "0x690")]
	[Token(Token = "0x6000021")]
	public virtual void Render(PostProcessRenderContext context) { }

}

