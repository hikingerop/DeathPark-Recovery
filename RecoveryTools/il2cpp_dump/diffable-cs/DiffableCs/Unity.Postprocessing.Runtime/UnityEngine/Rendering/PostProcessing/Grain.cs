namespace UnityEngine.Rendering.PostProcessing;

[PostProcess(typeof(GrainRenderer), "Unity/Grain", True)]
[Token(Token = "0x200002B")]
public sealed class Grain : PostProcessEffectSettings
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000B1")]
	[Tooltip("Enable the use of colored grain.")]
	public BoolParameter colored; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Range(0, 1)]
	[Token(Token = "0x40000B2")]
	[Tooltip("Grain strength. Higher values mean more visible grain.")]
	public FloatParameter intensity; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Range(0.3, 3)]
	[Token(Token = "0x40000B3")]
	[Tooltip("Grain particle size.")]
	public FloatParameter size; //Field offset: 0x40
	[DisplayName("Luminance Contribution")]
	[FieldOffset(Offset = "0x48")]
	[Range(0, 1)]
	[Token(Token = "0x40000B4")]
	[Tooltip("Controls the noise response curve based on scene luminance. Lower values mean less noise in dark areas.")]
	public FloatParameter lumContrib; //Field offset: 0x48

	[Address(RVA = "0x17B526C", Offset = "0x17B526C", Length = "0xF0")]
	[Token(Token = "0x6000050")]
	public Grain() { }

	[Address(RVA = "0x17B5230", Offset = "0x17B5230", Length = "0x3C")]
	[Token(Token = "0x600004F")]
	public virtual bool IsEnabledAndSupported(PostProcessRenderContext context) { }

}

