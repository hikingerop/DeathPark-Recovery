namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200051C")]
internal class DefaultElementBuilder : BaseElementBuilder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010D4")]
	private RenderChain m_RenderChain; //Field offset: 0x10

	[Address(RVA = "0x1BC7600", Offset = "0x1BC7600", Length = "0x28")]
	[Token(Token = "0x60024A0")]
	public DefaultElementBuilder(RenderChain renderChain) { }

	[Address(RVA = "0x1BC76B0", Offset = "0x1BC76B0", Length = "0x12F8")]
	[Token(Token = "0x60024A2")]
	protected virtual void DrawVisualElementBackground(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BC89A8", Offset = "0x1BC89A8", Length = "0x990")]
	[Token(Token = "0x60024A3")]
	protected virtual void DrawVisualElementBorder(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BC9338", Offset = "0x1BC9338", Length = "0x90")]
	[Token(Token = "0x60024A4")]
	protected virtual void DrawVisualElementStencilMask(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BC93C8", Offset = "0x1BC93C8", Length = "0x714")]
	[Token(Token = "0x60024A5")]
	private static void GenerateStencilClipEntryForRoundedRectBackground(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BC7628", Offset = "0x1BC7628", Length = "0x88")]
	[Token(Token = "0x60024A1")]
	public virtual bool RequiresStencilMask(VisualElement ve) { }

	[Address(RVA = "0x1BC9ADC", Offset = "0x1BC9ADC", Length = "0xE4")]
	[Token(Token = "0x60024A6")]
	public virtual void ScheduleMeshGenerationJobs(MeshGenerationContext mgc) { }

}

