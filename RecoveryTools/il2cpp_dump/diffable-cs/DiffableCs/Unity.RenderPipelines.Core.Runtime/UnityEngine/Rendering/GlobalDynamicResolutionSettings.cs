namespace UnityEngine.Rendering;

[Token(Token = "0x200004C")]
public struct GlobalDynamicResolutionSettings
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000108")]
	public bool enabled; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x4000109")]
	public bool useMipBias; //Field offset: 0x1
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400010A")]
	public List<AdvancedUpscalers> advancedUpscalersByPriority; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400010B")]
	public uint DLSSPerfQualitySetting; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400010C")]
	public UpsamplerScheduleType DLSSInjectionPoint; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400010D")]
	public UpsamplerScheduleType TAAUInjectionPoint; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400010E")]
	public UpsamplerScheduleType STPInjectionPoint; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400010F")]
	public UpsamplerScheduleType defaultInjectionPoint; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000110")]
	public bool DLSSUseOptimalSettings; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Range(0, 1)]
	[Token(Token = "0x4000111")]
	public float DLSSSharpness; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000112")]
	public bool FSR2EnableSharpness; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Range(0, 1)]
	[Token(Token = "0x4000113")]
	public float FSR2Sharpness; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000114")]
	public bool FSR2UseOptimalSettings; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000115")]
	public uint FSR2QualitySetting; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000116")]
	public UpsamplerScheduleType FSR2InjectionPoint; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000117")]
	public bool fsrOverrideSharpness; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Range(0, 1)]
	[Token(Token = "0x4000118")]
	public float fsrSharpness; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000119")]
	public float maxPercentage; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400011A")]
	public float minPercentage; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400011B")]
	public DynamicResolutionType dynResType; //Field offset: 0x50
	[FieldOffset(Offset = "0x51")]
	[Token(Token = "0x400011C")]
	public DynamicResUpscaleFilter upsampleFilter; //Field offset: 0x51
	[FieldOffset(Offset = "0x52")]
	[Token(Token = "0x400011D")]
	public bool forceResolution; //Field offset: 0x52
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400011E")]
	public float forcedPercentage; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400011F")]
	public float lowResTransparencyMinimumThreshold; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000120")]
	public float rayTracingHalfResThreshold; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000121")]
	public float lowResSSGIMinimumThreshold; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000122")]
	public float lowResVolumetricCloudsMinimumThreshold; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Obsolete("Obsolete, used only for data migration. Use the advancedUpscalersByPriority list instead to add the proper supported advanced upscaler by priority.")]
	[Token(Token = "0x4000123")]
	public bool enableDLSS; //Field offset: 0x68

	[Address(RVA = "0x18E4948", Offset = "0x18E4948", Length = "0x104")]
	[Token(Token = "0x6000482")]
	public static GlobalDynamicResolutionSettings NewDefault() { }

}

