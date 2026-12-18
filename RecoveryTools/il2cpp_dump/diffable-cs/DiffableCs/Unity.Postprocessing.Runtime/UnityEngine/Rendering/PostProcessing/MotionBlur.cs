namespace UnityEngine.Rendering.PostProcessing;

[PostProcess(typeof(MotionBlurRenderer), "Unity/Motion Blur", False)]
[Token(Token = "0x200002F")]
public sealed class MotionBlur : PostProcessEffectSettings
{
	[FieldOffset(Offset = "0x30")]
	[Range(0, 360)]
	[Token(Token = "0x40000BE")]
	[Tooltip("The angle of rotary shutter. Larger values give longer exposure.")]
	public FloatParameter shutterAngle; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Range(4, 32)]
	[Token(Token = "0x40000BF")]
	[Tooltip("The amount of sample points. This affects quality and performance.")]
	public IntParameter sampleCount; //Field offset: 0x38

	[Address(RVA = "0x17B609C", Offset = "0x17B609C", Length = "0xA8")]
	[Token(Token = "0x600005A")]
	public MotionBlur() { }

	[Address(RVA = "0x17B5FEC", Offset = "0x17B5FEC", Length = "0xB0")]
	[Token(Token = "0x6000059")]
	public virtual bool IsEnabledAndSupported(PostProcessRenderContext context) { }

}

