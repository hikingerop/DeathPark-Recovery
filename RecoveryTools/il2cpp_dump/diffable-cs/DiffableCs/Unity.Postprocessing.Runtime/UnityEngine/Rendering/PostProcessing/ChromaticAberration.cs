namespace UnityEngine.Rendering.PostProcessing;

[PostProcess(typeof(ChromaticAberrationRenderer), "Unity/Chromatic Aberration", True)]
[Token(Token = "0x200001A")]
public sealed class ChromaticAberration : PostProcessEffectSettings
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000053")]
	[Tooltip("Shifts the hue of chromatic aberrations.")]
	public TextureParameter spectralLut; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Range(0, 1)]
	[Token(Token = "0x4000054")]
	[Tooltip("Amount of tangential distortion.")]
	public FloatParameter intensity; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[FormerlySerializedAs("mobileOptimized")]
	[Token(Token = "0x4000055")]
	[Tooltip("Boost performances by lowering the effect quality. This settings is meant to be used on mobile and other low-end platforms but can also provide a nice performance boost on desktops and consoles.")]
	public BoolParameter fastMode; //Field offset: 0x40

	[Address(RVA = "0x17AF718", Offset = "0x17AF718", Length = "0xD4")]
	[Token(Token = "0x6000029")]
	public ChromaticAberration() { }

	[Address(RVA = "0x17AF6DC", Offset = "0x17AF6DC", Length = "0x3C")]
	[Token(Token = "0x6000028")]
	public virtual bool IsEnabledAndSupported(PostProcessRenderContext context) { }

}

