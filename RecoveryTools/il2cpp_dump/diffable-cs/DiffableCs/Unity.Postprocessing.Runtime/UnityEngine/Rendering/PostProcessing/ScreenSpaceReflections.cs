namespace UnityEngine.Rendering.PostProcessing;

[PostProcess(typeof(ScreenSpaceReflectionsRenderer), "Unity/Screen-space reflections", True)]
[Token(Token = "0x200003B")]
public sealed class ScreenSpaceReflections : PostProcessEffectSettings
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000FE")]
	[Tooltip("Choose a quality preset, or use \"Custom\" to create your own custom preset. Don't use a preset higher than \"Medium\" if you desire good performance on consoles.")]
	public ScreenSpaceReflectionPresetParameter preset; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Range(0, 256)]
	[Token(Token = "0x40000FF")]
	[Tooltip("Maximum number of steps in the raymarching pass. Higher values mean more reflections.")]
	public IntParameter maximumIterationCount; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000100")]
	[Tooltip("Changes the size of the SSR buffer. Downsample it to maximize performances or supersample it for higher quality results with reduced performance.")]
	public ScreenSpaceReflectionResolutionParameter resolution; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Range(1, 64)]
	[Token(Token = "0x4000101")]
	[Tooltip("Ray thickness. Lower values are more expensive but allow the effect to detect smaller details.")]
	public FloatParameter thickness; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000102")]
	[Tooltip("Maximum distance to traverse after which it will stop drawing reflections.")]
	public FloatParameter maximumMarchDistance; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Range(0, 1)]
	[Token(Token = "0x4000103")]
	[Tooltip("Fades reflections close to the near planes.")]
	public FloatParameter distanceFade; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Range(0, 1)]
	[Token(Token = "0x4000104")]
	[Tooltip("Fades reflections close to the screen edges.")]
	public FloatParameter vignette; //Field offset: 0x60

	[Address(RVA = "0x17BA850", Offset = "0x17BA850", Length = "0x17C")]
	[Token(Token = "0x6000081")]
	public ScreenSpaceReflections() { }

	[Address(RVA = "0x17BA694", Offset = "0x17BA694", Length = "0x1BC")]
	[Token(Token = "0x6000080")]
	public virtual bool IsEnabledAndSupported(PostProcessRenderContext context) { }

}

