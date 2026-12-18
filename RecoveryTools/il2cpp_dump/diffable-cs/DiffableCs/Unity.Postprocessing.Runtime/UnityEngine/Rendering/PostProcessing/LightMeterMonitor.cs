namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200004A")]
public sealed class LightMeterMonitor : Monitor
{
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000143")]
	public int width; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000144")]
	public int height; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000145")]
	public bool showCurves; //Field offset: 0x24

	[Address(RVA = "0x17BE7DC", Offset = "0x17BE7DC", Length = "0x1C")]
	[Token(Token = "0x60000A7")]
	public LightMeterMonitor() { }

	[Address(RVA = "0x17BE3A0", Offset = "0x17BE3A0", Length = "0x3D0")]
	[Token(Token = "0x60000A6")]
	internal virtual void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BE2F8", Offset = "0x17BE2F8", Length = "0xA8")]
	[Token(Token = "0x60000A5")]
	internal virtual bool ShaderResourcesAvailable(PostProcessRenderContext context) { }

}

