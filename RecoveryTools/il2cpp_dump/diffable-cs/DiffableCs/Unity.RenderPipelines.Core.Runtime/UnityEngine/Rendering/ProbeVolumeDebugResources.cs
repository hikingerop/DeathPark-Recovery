namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
[Token(Token = "0x2000130")]
internal class ProbeVolumeDebugResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
{
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40005B4")]
	private int m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Header("Debug")]
	[ResourcePath("Runtime/Debug/ProbeVolumeDebug.shader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005B5")]
	public Shader probeVolumeDebugShader; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[ResourcePath("Runtime/Debug/ProbeVolumeFragmentationDebug.shader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005B6")]
	public Shader probeVolumeFragmentationDebugShader; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[ResourcePath("Runtime/Debug/ProbeVolumeSamplingDebug.shader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005B7")]
	public Shader probeVolumeSamplingDebugShader; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[ResourcePath("Runtime/Debug/ProbeVolumeOffsetDebug.shader", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005B8")]
	public Shader probeVolumeOffsetDebugShader; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[ResourcePath("Runtime/Debug/ProbeSamplingDebugMesh.fbx", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005B9")]
	public Mesh probeSamplingDebugMesh; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[ResourcePath("Runtime/Debug/ProbeVolumeNumbersDisplayTex.png", SearchType::ProjectPath (0))]
	[Token(Token = "0x40005BA")]
	public Texture2D numbersDisplayTex; //Field offset: 0x40

	[Token(Token = "0x17000124")]
	public override int version
	{
		[Address(RVA = "0x1922C04", Offset = "0x1922C04", Length = "0x8")]
		[Token(Token = "0x60009E3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1922C0C", Offset = "0x1922C0C", Length = "0x10")]
	[Token(Token = "0x60009E4")]
	public ProbeVolumeDebugResources() { }

	[Address(RVA = "0x1922C04", Offset = "0x1922C04", Length = "0x8")]
	[Token(Token = "0x60009E3")]
	public override int get_version() { }

}

