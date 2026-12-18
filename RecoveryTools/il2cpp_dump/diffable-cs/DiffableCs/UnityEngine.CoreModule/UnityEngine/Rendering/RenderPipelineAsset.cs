namespace UnityEngine.Rendering;

[Token(Token = "0x2000324")]
public abstract class RenderPipelineAsset : ScriptableObject
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000988")]
	private readonly bool <requiresCompatibleRenderPipelineGlobalSettings>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170002A6")]
	public override Shader autodeskInteractiveMaskedShader
	{
		[Address(RVA = "0x1A64A80", Offset = "0x1A64A80", Length = "0x8")]
		[Token(Token = "0x60011A5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A4")]
	public override Shader autodeskInteractiveShader
	{
		[Address(RVA = "0x1A64A70", Offset = "0x1A64A70", Length = "0x8")]
		[Token(Token = "0x60011A3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A5")]
	public override Shader autodeskInteractiveTransparentShader
	{
		[Address(RVA = "0x1A64A78", Offset = "0x1A64A78", Length = "0x8")]
		[Token(Token = "0x60011A4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B1")]
	public override Material default2DMaskMaterial
	{
		[Address(RVA = "0x1A64AD8", Offset = "0x1A64AD8", Length = "0x8")]
		[Token(Token = "0x60011B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B0")]
	public override Material default2DMaterial
	{
		[Address(RVA = "0x1A64AD0", Offset = "0x1A64AD0", Length = "0x8")]
		[Token(Token = "0x60011AF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002AB")]
	public override Material defaultLineMaterial
	{
		[Address(RVA = "0x1A64AA8", Offset = "0x1A64AA8", Length = "0x8")]
		[Token(Token = "0x60011AA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A3")]
	public override Material defaultMaterial
	{
		[Address(RVA = "0x1A64A68", Offset = "0x1A64A68", Length = "0x8")]
		[Token(Token = "0x60011A2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002AA")]
	public override Material defaultParticleMaterial
	{
		[Address(RVA = "0x1A64AA0", Offset = "0x1A64AA0", Length = "0x8")]
		[Token(Token = "0x60011A9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B2")]
	public override Shader defaultShader
	{
		[Address(RVA = "0x1A64AE0", Offset = "0x1A64AE0", Length = "0x8")]
		[Token(Token = "0x60011B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B3")]
	public override Shader defaultSpeedTree7Shader
	{
		[Address(RVA = "0x1A64AE8", Offset = "0x1A64AE8", Length = "0x8")]
		[Token(Token = "0x60011B2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B4")]
	public override Shader defaultSpeedTree8Shader
	{
		[Address(RVA = "0x1A64AF0", Offset = "0x1A64AF0", Length = "0x8")]
		[Token(Token = "0x60011B3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B5")]
	public override Shader defaultSpeedTree9Shader
	{
		[Address(RVA = "0x1A64AF8", Offset = "0x1A64AF8", Length = "0x8")]
		[Token(Token = "0x60011B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002AC")]
	public override Material defaultTerrainMaterial
	{
		[Address(RVA = "0x1A64AB0", Offset = "0x1A64AB0", Length = "0x8")]
		[Token(Token = "0x60011AB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002AF")]
	public override Material defaultUIETC1SupportedMaterial
	{
		[Address(RVA = "0x1A64AC8", Offset = "0x1A64AC8", Length = "0x8")]
		[Token(Token = "0x60011AE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002AD")]
	public override Material defaultUIMaterial
	{
		[Address(RVA = "0x1A64AB8", Offset = "0x1A64AB8", Length = "0x8")]
		[Token(Token = "0x60011AC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002AE")]
	public override Material defaultUIOverdrawMaterial
	{
		[Address(RVA = "0x1A64AC0", Offset = "0x1A64AC0", Length = "0x8")]
		[Token(Token = "0x60011AD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B7")]
	public override Type pipelineType
	{
		[Address(RVA = "0x1A64B80", Offset = "0x1A64B80", Length = "0x70")]
		[Token(Token = "0x60011B7")]
		 get { } //Length: 112
	}

	[Token(Token = "0x170002B8")]
	internal string pipelineTypeFullName
	{
		[Address(RVA = "0x1A64BF0", Offset = "0x1A64BF0", Length = "0x48")]
		[Token(Token = "0x60011B8")]
		internal get { } //Length: 72
	}

	[Obsolete("This property is obsolete. Use RenderingLayerMask API and Tags & Layers project settings instead. #from(23.3)", False)]
	[Token(Token = "0x170002BC")]
	public override String[] prefixedRenderingLayerMaskNames
	{
		[Address(RVA = "0x1A64FC4", Offset = "0x1A64FC4", Length = "0x8")]
		[Token(Token = "0x60011BF")]
		 get { } //Length: 8
	}

	[Obsolete("This property is obsolete. Use RenderingLayerMask API and Tags & Layers project settings instead. #from(23.3)", False)]
	[Token(Token = "0x170002BB")]
	public override String[] renderingLayerMaskNames
	{
		[Address(RVA = "0x1A64FBC", Offset = "0x1A64FBC", Length = "0x8")]
		[Token(Token = "0x60011BE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B6")]
	public override string renderPipelineShaderTag
	{
		[Address(RVA = "0x1A64B00", Offset = "0x1A64B00", Length = "0x80")]
		[Token(Token = "0x60011B5")]
		 get { } //Length: 128
	}

	[Obsolete("This property is obsolete. Use pipelineType instead. #from(23.2)", False)]
	[Token(Token = "0x170002BA")]
	protected private override Type renderPipelineType
	{
		[Address(RVA = "0x1A64F4C", Offset = "0x1A64F4C", Length = "0x70")]
		[Token(Token = "0x60011BD")]
		private get { } //Length: 112
	}

	[Token(Token = "0x170002B9")]
	protected private override bool requiresCompatibleRenderPipelineGlobalSettings
	{
		[Address(RVA = "0x1A64F44", Offset = "0x1A64F44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011BC")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170002A9")]
	public override Shader terrainDetailGrassBillboardShader
	{
		[Address(RVA = "0x1A64A98", Offset = "0x1A64A98", Length = "0x8")]
		[Token(Token = "0x60011A8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A8")]
	public override Shader terrainDetailGrassShader
	{
		[Address(RVA = "0x1A64A90", Offset = "0x1A64A90", Length = "0x8")]
		[Token(Token = "0x60011A7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A7")]
	public override Shader terrainDetailLitShader
	{
		[Address(RVA = "0x1A64A88", Offset = "0x1A64A88", Length = "0x8")]
		[Token(Token = "0x60011A6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A64FCC", Offset = "0x1A64FCC", Length = "0xC")]
	[Token(Token = "0x60011C0")]
	protected RenderPipelineAsset() { }

	[Token(Token = "0x60011B6")]
	protected abstract RenderPipeline CreatePipeline() { }

	[Address(RVA = "0x1A64C38", Offset = "0x1A64C38", Length = "0x4")]
	[Token(Token = "0x60011B9")]
	protected override void EnsureGlobalSettings() { }

	[Address(RVA = "0x1A64A80", Offset = "0x1A64A80", Length = "0x8")]
	[Token(Token = "0x60011A5")]
	public override Shader get_autodeskInteractiveMaskedShader() { }

	[Address(RVA = "0x1A64A70", Offset = "0x1A64A70", Length = "0x8")]
	[Token(Token = "0x60011A3")]
	public override Shader get_autodeskInteractiveShader() { }

	[Address(RVA = "0x1A64A78", Offset = "0x1A64A78", Length = "0x8")]
	[Token(Token = "0x60011A4")]
	public override Shader get_autodeskInteractiveTransparentShader() { }

	[Address(RVA = "0x1A64AD8", Offset = "0x1A64AD8", Length = "0x8")]
	[Token(Token = "0x60011B0")]
	public override Material get_default2DMaskMaterial() { }

	[Address(RVA = "0x1A64AD0", Offset = "0x1A64AD0", Length = "0x8")]
	[Token(Token = "0x60011AF")]
	public override Material get_default2DMaterial() { }

	[Address(RVA = "0x1A64AA8", Offset = "0x1A64AA8", Length = "0x8")]
	[Token(Token = "0x60011AA")]
	public override Material get_defaultLineMaterial() { }

	[Address(RVA = "0x1A64A68", Offset = "0x1A64A68", Length = "0x8")]
	[Token(Token = "0x60011A2")]
	public override Material get_defaultMaterial() { }

	[Address(RVA = "0x1A64AA0", Offset = "0x1A64AA0", Length = "0x8")]
	[Token(Token = "0x60011A9")]
	public override Material get_defaultParticleMaterial() { }

	[Address(RVA = "0x1A64AE0", Offset = "0x1A64AE0", Length = "0x8")]
	[Token(Token = "0x60011B1")]
	public override Shader get_defaultShader() { }

	[Address(RVA = "0x1A64AE8", Offset = "0x1A64AE8", Length = "0x8")]
	[Token(Token = "0x60011B2")]
	public override Shader get_defaultSpeedTree7Shader() { }

	[Address(RVA = "0x1A64AF0", Offset = "0x1A64AF0", Length = "0x8")]
	[Token(Token = "0x60011B3")]
	public override Shader get_defaultSpeedTree8Shader() { }

	[Address(RVA = "0x1A64AF8", Offset = "0x1A64AF8", Length = "0x8")]
	[Token(Token = "0x60011B4")]
	public override Shader get_defaultSpeedTree9Shader() { }

	[Address(RVA = "0x1A64AB0", Offset = "0x1A64AB0", Length = "0x8")]
	[Token(Token = "0x60011AB")]
	public override Material get_defaultTerrainMaterial() { }

	[Address(RVA = "0x1A64AC8", Offset = "0x1A64AC8", Length = "0x8")]
	[Token(Token = "0x60011AE")]
	public override Material get_defaultUIETC1SupportedMaterial() { }

	[Address(RVA = "0x1A64AB8", Offset = "0x1A64AB8", Length = "0x8")]
	[Token(Token = "0x60011AC")]
	public override Material get_defaultUIMaterial() { }

	[Address(RVA = "0x1A64AC0", Offset = "0x1A64AC0", Length = "0x8")]
	[Token(Token = "0x60011AD")]
	public override Material get_defaultUIOverdrawMaterial() { }

	[Address(RVA = "0x1A64B80", Offset = "0x1A64B80", Length = "0x70")]
	[Token(Token = "0x60011B7")]
	public override Type get_pipelineType() { }

	[Address(RVA = "0x1A64BF0", Offset = "0x1A64BF0", Length = "0x48")]
	[Token(Token = "0x60011B8")]
	internal string get_pipelineTypeFullName() { }

	[Address(RVA = "0x1A64FC4", Offset = "0x1A64FC4", Length = "0x8")]
	[Token(Token = "0x60011BF")]
	public override String[] get_prefixedRenderingLayerMaskNames() { }

	[Address(RVA = "0x1A64FBC", Offset = "0x1A64FBC", Length = "0x8")]
	[Token(Token = "0x60011BE")]
	public override String[] get_renderingLayerMaskNames() { }

	[Address(RVA = "0x1A64B00", Offset = "0x1A64B00", Length = "0x80")]
	[Token(Token = "0x60011B5")]
	public override string get_renderPipelineShaderTag() { }

	[Address(RVA = "0x1A64F4C", Offset = "0x1A64F4C", Length = "0x70")]
	[Token(Token = "0x60011BD")]
	protected private override Type get_renderPipelineType() { }

	[Address(RVA = "0x1A64F44", Offset = "0x1A64F44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011BC")]
	protected private override bool get_requiresCompatibleRenderPipelineGlobalSettings() { }

	[Address(RVA = "0x1A64A98", Offset = "0x1A64A98", Length = "0x8")]
	[Token(Token = "0x60011A8")]
	public override Shader get_terrainDetailGrassBillboardShader() { }

	[Address(RVA = "0x1A64A90", Offset = "0x1A64A90", Length = "0x8")]
	[Token(Token = "0x60011A7")]
	public override Shader get_terrainDetailGrassShader() { }

	[Address(RVA = "0x1A64A88", Offset = "0x1A64A88", Length = "0x8")]
	[Token(Token = "0x60011A6")]
	public override Shader get_terrainDetailLitShader() { }

	[Address(RVA = "0x1A6498C", Offset = "0x1A6498C", Length = "0xDC")]
	[Token(Token = "0x60011A1")]
	internal RenderPipeline InternalCreatePipeline() { }

	[Address(RVA = "0x1A64D48", Offset = "0x1A64D48", Length = "0x4C")]
	[Token(Token = "0x60011BB")]
	protected override void OnDisable() { }

	[Address(RVA = "0x1A64C3C", Offset = "0x1A64C3C", Length = "0x54")]
	[Token(Token = "0x60011BA")]
	protected override void OnValidate() { }

}

