namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
[Token(Token = "0x2000131")]
internal class ProbeVolumeBakingResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
{
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40005BB")]
	private int m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Header("Baking")]
	[ResourcePath("Editor/Lighting/ProbeVolume/ProbeVolumeCellDilation.compute", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005BC")]
	public ComputeShader dilationShader; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[ResourcePath("Editor/Lighting/ProbeVolume/ProbeVolumeSubdivide.compute", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005BD")]
	public ComputeShader subdivideSceneCS; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[ResourcePath("Editor/Lighting/ProbeVolume/VoxelizeScene.shader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005BE")]
	public Shader voxelizeSceneShader; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[ResourcePath("Editor/Lighting/ProbeVolume/VirtualOffset/TraceVirtualOffset.urtshader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005BF")]
	public ComputeShader traceVirtualOffsetCS; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[ResourcePath("Editor/Lighting/ProbeVolume/VirtualOffset/TraceVirtualOffset.urtshader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005C0")]
	public RayTracingShader traceVirtualOffsetRT; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[ResourcePath("Editor/Lighting/ProbeVolume/DynamicGI/DynamicGISkyOcclusion.urtshader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005C1")]
	public ComputeShader skyOcclusionCS; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[ResourcePath("Editor/Lighting/ProbeVolume/DynamicGI/DynamicGISkyOcclusion.urtshader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005C2")]
	public RayTracingShader skyOcclusionRT; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[ResourcePath("Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005C3")]
	public ComputeShader renderingLayerCS; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[ResourcePath("Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005C4")]
	public RayTracingShader renderingLayerRT; //Field offset: 0x58

	[Token(Token = "0x17000125")]
	public override int version
	{
		[Address(RVA = "0x1922C1C", Offset = "0x1922C1C", Length = "0x8")]
		[Token(Token = "0x60009E5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1922C24", Offset = "0x1922C24", Length = "0x10")]
	[Token(Token = "0x60009E6")]
	public ProbeVolumeBakingResources() { }

	[Address(RVA = "0x1922C1C", Offset = "0x1922C1C", Length = "0x8")]
	[Token(Token = "0x60009E5")]
	public override int get_version() { }

}

