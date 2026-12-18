namespace UnityEngine.Rendering;

[CategoryInfo(Name = "H: RP Assets Inclusion", Order = 990)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
[Token(Token = "0x2000163")]
public class IncludeAdditionalRPAssets : IRenderPipelineGraphicsSettings
{
	[Token(Token = "0x2000164")]
	private enum Version
	{
		Initial = 0,
		Count = 1,
		Last = 0,
	}

	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40006C6")]
	private Version m_version; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	[Token(Token = "0x40006C7")]
	private bool m_IncludeReferencedInScenes; //Field offset: 0x14
	[FieldOffset(Offset = "0x15")]
	[SerializeField]
	[Token(Token = "0x40006C8")]
	private bool m_IncludeAssetsByLabel; //Field offset: 0x15
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40006C9")]
	private string m_LabelToInclude; //Field offset: 0x18

	[Token(Token = "0x17000149")]
	public bool includeAssetsByLabel
	{
		[Address(RVA = "0x192F80C", Offset = "0x192F80C", Length = "0x8")]
		[Token(Token = "0x6000AB0")]
		 get { } //Length: 8
		[Address(RVA = "0x192F814", Offset = "0x192F814", Length = "0x88")]
		[Token(Token = "0x6000AB1")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000148")]
	public bool includeReferencedInScenes
	{
		[Address(RVA = "0x192F77C", Offset = "0x192F77C", Length = "0x8")]
		[Token(Token = "0x6000AAE")]
		 get { } //Length: 8
		[Address(RVA = "0x192F784", Offset = "0x192F784", Length = "0x88")]
		[Token(Token = "0x6000AAF")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700014A")]
	public string labelToInclude
	{
		[Address(RVA = "0x192F89C", Offset = "0x192F89C", Length = "0x8")]
		[Token(Token = "0x6000AB2")]
		 get { } //Length: 8
		[Address(RVA = "0x192F8A4", Offset = "0x192F8A4", Length = "0x74")]
		[Token(Token = "0x6000AB3")]
		 set { } //Length: 116
	}

	[Token(Token = "0x17000147")]
	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		[Address(RVA = "0x192F774", Offset = "0x192F774", Length = "0x8")]
		[Token(Token = "0x6000AAD")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x192F918", Offset = "0x192F918", Length = "0x8")]
	[Token(Token = "0x6000AB4")]
	public IncludeAdditionalRPAssets() { }

	[Address(RVA = "0x192F80C", Offset = "0x192F80C", Length = "0x8")]
	[Token(Token = "0x6000AB0")]
	public bool get_includeAssetsByLabel() { }

	[Address(RVA = "0x192F77C", Offset = "0x192F77C", Length = "0x8")]
	[Token(Token = "0x6000AAE")]
	public bool get_includeReferencedInScenes() { }

	[Address(RVA = "0x192F89C", Offset = "0x192F89C", Length = "0x8")]
	[Token(Token = "0x6000AB2")]
	public string get_labelToInclude() { }

	[Address(RVA = "0x192F814", Offset = "0x192F814", Length = "0x88")]
	[Token(Token = "0x6000AB1")]
	public void set_includeAssetsByLabel(bool value) { }

	[Address(RVA = "0x192F784", Offset = "0x192F784", Length = "0x88")]
	[Token(Token = "0x6000AAF")]
	public void set_includeReferencedInScenes(bool value) { }

	[Address(RVA = "0x192F8A4", Offset = "0x192F8A4", Length = "0x74")]
	[Token(Token = "0x6000AB3")]
	public void set_labelToInclude(string value) { }

	[Address(RVA = "0x192F774", Offset = "0x192F774", Length = "0x8")]
	[Token(Token = "0x6000AAD")]
	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

