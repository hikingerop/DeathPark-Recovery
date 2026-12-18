namespace UnityEngine.Rendering;

[CategoryInfo(Name = "Adaptive Probe Volumes", Order = 20)]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
[Token(Token = "0x2000132")]
internal class ProbeVolumeGlobalSettings : IRenderPipelineGraphicsSettings
{
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40005C5")]
	private int m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	[Token(Token = "0x40005C6")]
	[Tooltip("Enabling this will make APV baked data assets compatible with Addressables and Asset Bundles. This will also make Disk Streaming unavailable. After changing this setting, a clean rebuild may be required for data assets to be included in Adressables and Asset Bundles.")]
	private bool m_ProbeVolumeDisableStreamingAssets; //Field offset: 0x14

	[Token(Token = "0x17000127")]
	public bool probeVolumeDisableStreamingAssets
	{
		[Address(RVA = "0x1922C3C", Offset = "0x1922C3C", Length = "0x8")]
		[Token(Token = "0x60009E8")]
		 get { } //Length: 8
		[Address(RVA = "0x1922C44", Offset = "0x1922C44", Length = "0x88")]
		[Token(Token = "0x60009E9")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000126")]
	public override int version
	{
		[Address(RVA = "0x1922C34", Offset = "0x1922C34", Length = "0x8")]
		[Token(Token = "0x60009E7")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1922CCC", Offset = "0x1922CCC", Length = "0x10")]
	[Token(Token = "0x60009EA")]
	public ProbeVolumeGlobalSettings() { }

	[Address(RVA = "0x1922C3C", Offset = "0x1922C3C", Length = "0x8")]
	[Token(Token = "0x60009E8")]
	public bool get_probeVolumeDisableStreamingAssets() { }

	[Address(RVA = "0x1922C34", Offset = "0x1922C34", Length = "0x8")]
	[Token(Token = "0x60009E7")]
	public override int get_version() { }

	[Address(RVA = "0x1922C44", Offset = "0x1922C44", Length = "0x88")]
	[Token(Token = "0x60009E9")]
	public void set_probeVolumeDisableStreamingAssets(bool value) { }

}

