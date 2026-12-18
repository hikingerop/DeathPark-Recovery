namespace UnityEngine.Rendering.PostProcessing;

[PostProcess(typeof(DepthOfFieldRenderer), "Unity/Depth of Field", False)]
[Token(Token = "0x2000025")]
public sealed class DepthOfField : PostProcessEffectSettings
{
	[FieldOffset(Offset = "0x30")]
	[Min(0.1)]
	[Token(Token = "0x4000097")]
	[Tooltip("Distance to the point of focus.")]
	public FloatParameter focusDistance; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Range(0.05, 32)]
	[Token(Token = "0x4000098")]
	[Tooltip("Ratio of aperture (known as f-stop or f-number). The smaller the value is, the shallower the depth of field is.")]
	public FloatParameter aperture; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Range(1, 300)]
	[Token(Token = "0x4000099")]
	[Tooltip("Distance between the lens and the film. The larger the value is, the shallower the depth of field is.")]
	public FloatParameter focalLength; //Field offset: 0x40
	[DisplayName("Max Blur Size")]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400009A")]
	[Tooltip("Convolution kernel size of the bokeh filter, which determines the maximum radius of bokeh. It also affects performances (the larger the kernel is, the longer the GPU time is required).")]
	public KernelSizeParameter kernelSize; //Field offset: 0x48

	[Address(RVA = "0x17B3D2C", Offset = "0x17B3D2C", Length = "0xF0")]
	[Token(Token = "0x6000040")]
	public DepthOfField() { }

	[Address(RVA = "0x17B3CF4", Offset = "0x17B3CF4", Length = "0x38")]
	[Token(Token = "0x600003F")]
	public virtual bool IsEnabledAndSupported(PostProcessRenderContext context) { }

}

