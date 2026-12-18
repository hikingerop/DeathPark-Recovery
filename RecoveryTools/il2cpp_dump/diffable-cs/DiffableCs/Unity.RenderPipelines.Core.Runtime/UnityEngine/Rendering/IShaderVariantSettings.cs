namespace UnityEngine.Rendering;

[Obsolete("Use GraphicsSettings.GetRenderPipelineSettings<ShaderStrippingSetting>(). #from(23.3)")]
[Token(Token = "0x20000DF")]
public interface IShaderVariantSettings
{

	[Token(Token = "0x170000CD")]
	public bool exportShaderVariants
	{
		[Token(Token = "0x600075A")]
		 get { } //Length: 0
		[Token(Token = "0x600075B")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170000CC")]
	public ShaderVariantLogLevel shaderVariantLogLevel
	{
		[Token(Token = "0x6000758")]
		 get { } //Length: 0
		[Token(Token = "0x6000759")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170000CE")]
	public bool stripDebugVariants
	{
		[Address(RVA = "0x18FB054", Offset = "0x18FB054", Length = "0x8")]
		[Token(Token = "0x600075C")]
		 get { } //Length: 8
		[Address(RVA = "0x18FB05C", Offset = "0x18FB05C", Length = "0x4")]
		[Token(Token = "0x600075D")]
		 set { } //Length: 4
	}

	[Token(Token = "0x600075A")]
	public bool get_exportShaderVariants() { }

	[Token(Token = "0x6000758")]
	public ShaderVariantLogLevel get_shaderVariantLogLevel() { }

	[Address(RVA = "0x18FB054", Offset = "0x18FB054", Length = "0x8")]
	[Token(Token = "0x600075C")]
	public bool get_stripDebugVariants() { }

	[Token(Token = "0x600075B")]
	public void set_exportShaderVariants(bool value) { }

	[Token(Token = "0x6000759")]
	public void set_shaderVariantLogLevel(ShaderVariantLogLevel value) { }

	[Address(RVA = "0x18FB05C", Offset = "0x18FB05C", Length = "0x4")]
	[Token(Token = "0x600075D")]
	public void set_stripDebugVariants(bool value) { }

}

