namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
[Token(Token = "0x200012F")]
internal class ProbeVolumeRuntimeResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
{
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40005B0")]
	private int m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Header("Runtime")]
	[ResourcePath("Runtime/Lighting/ProbeVolume/ProbeVolumeBlendStates.compute", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005B1")]
	public ComputeShader probeVolumeBlendStatesCS; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[ResourcePath("Runtime/Lighting/ProbeVolume/ProbeVolumeUploadData.compute", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005B2")]
	public ComputeShader probeVolumeUploadDataCS; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[ResourcePath("Runtime/Lighting/ProbeVolume/ProbeVolumeUploadDataL2.compute", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005B3")]
	public ComputeShader probeVolumeUploadDataL2CS; //Field offset: 0x28

	[Token(Token = "0x17000123")]
	public override int version
	{
		[Address(RVA = "0x1922BEC", Offset = "0x1922BEC", Length = "0x8")]
		[Token(Token = "0x60009E1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1922BF4", Offset = "0x1922BF4", Length = "0x10")]
	[Token(Token = "0x60009E2")]
	public ProbeVolumeRuntimeResources() { }

	[Address(RVA = "0x1922BEC", Offset = "0x1922BEC", Length = "0x8")]
	[Token(Token = "0x60009E1")]
	public override int get_version() { }

}

