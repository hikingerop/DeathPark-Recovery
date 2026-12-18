namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200004C")]
public abstract class Monitor
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400014B")]
	private RenderTexture <output>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400014C")]
	internal bool requested; //Field offset: 0x18

	[Token(Token = "0x17000003")]
	public RenderTexture output
	{
		[Address(RVA = "0x17BE7F8", Offset = "0x17BE7F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A8")]
		 get { } //Length: 8
		[Address(RVA = "0x17BE800", Offset = "0x17BE800", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A9")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17BE2F0", Offset = "0x17BE2F0", Length = "0x8")]
	[Token(Token = "0x60000B1")]
	protected Monitor() { }

	[Address(RVA = "0x17BDE34", Offset = "0x17BDE34", Length = "0x178")]
	[Token(Token = "0x60000AD")]
	protected void CheckOutput(int width, int height) { }

	[Address(RVA = "0x17BE7F8", Offset = "0x17BE7F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A8")]
	public RenderTexture get_output() { }

	[Address(RVA = "0x17BE808", Offset = "0x17BE808", Length = "0xB0")]
	[Token(Token = "0x60000AA")]
	public bool IsRequestedAndSupported(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BE948", Offset = "0x17BE948", Length = "0x8")]
	[Token(Token = "0x60000AC")]
	internal override bool NeedsHalfRes() { }

	[Address(RVA = "0x17BD830", Offset = "0x17BD830", Length = "0x58")]
	[Token(Token = "0x60000AF")]
	internal override void OnDisable() { }

	[Address(RVA = "0x17BE9D8", Offset = "0x17BE9D8", Length = "0x4")]
	[Token(Token = "0x60000AE")]
	internal override void OnEnable() { }

	[Token(Token = "0x60000B0")]
	internal abstract void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BE800", Offset = "0x17BE800", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A9")]
	protected void set_output(RenderTexture value) { }

	[Token(Token = "0x60000AB")]
	internal abstract bool ShaderResourcesAvailable(PostProcessRenderContext context) { }

}

