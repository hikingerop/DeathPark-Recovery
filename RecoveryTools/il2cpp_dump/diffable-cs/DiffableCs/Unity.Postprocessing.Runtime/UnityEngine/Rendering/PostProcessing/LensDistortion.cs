namespace UnityEngine.Rendering.PostProcessing;

[PostProcess(typeof(LensDistortionRenderer), "Unity/Lens Distortion", True)]
[Token(Token = "0x200002D")]
public sealed class LensDistortion : PostProcessEffectSettings
{
	[FieldOffset(Offset = "0x30")]
	[Range(-100, 100)]
	[Token(Token = "0x40000B8")]
	[Tooltip("Total distortion amount.")]
	public FloatParameter intensity; //Field offset: 0x30
	[DisplayName("X Multiplier")]
	[FieldOffset(Offset = "0x38")]
	[Range(0, 1)]
	[Token(Token = "0x40000B9")]
	[Tooltip("Intensity multiplier on the x-axis. Set it to 0 to disable distortion on this axis.")]
	public FloatParameter intensityX; //Field offset: 0x38
	[DisplayName("Y Multiplier")]
	[FieldOffset(Offset = "0x40")]
	[Range(0, 1)]
	[Token(Token = "0x40000BA")]
	[Tooltip("Intensity multiplier on the y-axis. Set it to 0 to disable distortion on this axis.")]
	public FloatParameter intensityY; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Range(-1, 1)]
	[Space]
	[Token(Token = "0x40000BB")]
	[Tooltip("Distortion center point (x-axis).")]
	public FloatParameter centerX; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Range(-1, 1)]
	[Token(Token = "0x40000BC")]
	[Tooltip("Distortion center point (y-axis).")]
	public FloatParameter centerY; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Range(0.01, 5)]
	[Space]
	[Token(Token = "0x40000BD")]
	[Tooltip("Global screen scaling.")]
	public FloatParameter scale; //Field offset: 0x58

	[Address(RVA = "0x17B5C8C", Offset = "0x17B5C8C", Length = "0x11C")]
	[Token(Token = "0x6000056")]
	public LensDistortion() { }

	[Address(RVA = "0x17B5A24", Offset = "0x17B5A24", Length = "0x268")]
	[Token(Token = "0x6000055")]
	public virtual bool IsEnabledAndSupported(PostProcessRenderContext context) { }

}

