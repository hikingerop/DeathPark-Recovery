namespace UnityEngine.Rendering.PostProcessing;

[PostProcess(typeof(AutoExposureRenderer), "Unity/Auto Exposure", True)]
[Token(Token = "0x2000014")]
public sealed class AutoExposure : PostProcessEffectSettings
{
	[DisplayName("Filtering (%)")]
	[FieldOffset(Offset = "0x30")]
	[MinMax(1, 99)]
	[Token(Token = "0x400002F")]
	[Tooltip("Filters the bright and dark parts of the histogram when computing the average luminance. This is to avoid very dark pixels and very bright pixels from contributing to the auto exposure. Unit is in percent.")]
	public Vector2Parameter filtering; //Field offset: 0x30
	[DisplayName("Minimum (EV)")]
	[FieldOffset(Offset = "0x38")]
	[Range(-9, 9)]
	[Token(Token = "0x4000030")]
	[Tooltip("Minimum average luminance to consider for auto exposure. Unit is EV.")]
	public FloatParameter minLuminance; //Field offset: 0x38
	[DisplayName("Maximum (EV)")]
	[FieldOffset(Offset = "0x40")]
	[Range(-9, 9)]
	[Token(Token = "0x4000031")]
	[Tooltip("Maximum average luminance to consider for auto exposure. Unit is EV.")]
	public FloatParameter maxLuminance; //Field offset: 0x40
	[DisplayName("Exposure Compensation")]
	[FieldOffset(Offset = "0x48")]
	[Min(0)]
	[Token(Token = "0x4000032")]
	[Tooltip("Use this to scale the global exposure of the scene.")]
	public FloatParameter keyValue; //Field offset: 0x48
	[DisplayName("Type")]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000033")]
	[Tooltip("Use \"Progressive\" if you want auto exposure to be animated. Use \"Fixed\" otherwise.")]
	public EyeAdaptationParameter eyeAdaptation; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Min(0)]
	[Token(Token = "0x4000034")]
	[Tooltip("Adaptation speed from a dark to a light environment.")]
	public FloatParameter speedUp; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Min(0)]
	[Token(Token = "0x4000035")]
	[Tooltip("Adaptation speed from a light to a dark environment.")]
	public FloatParameter speedDown; //Field offset: 0x60

	[Address(RVA = "0x17AD9B4", Offset = "0x17AD9B4", Length = "0x164")]
	[Token(Token = "0x600001E")]
	public AutoExposure() { }

	[Address(RVA = "0x17AD85C", Offset = "0x17AD85C", Length = "0x158")]
	[Token(Token = "0x600001D")]
	public virtual bool IsEnabledAndSupported(PostProcessRenderContext context) { }

}

