namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200051B")]
internal abstract class BaseElementBuilder
{

	[Address(RVA = "0x1BC75F8", Offset = "0x1BC75F8", Length = "0x8")]
	[Token(Token = "0x600249F")]
	protected BaseElementBuilder() { }

	[Address(RVA = "0x1BC6AA0", Offset = "0x1BC6AA0", Length = "0x688")]
	[Token(Token = "0x6002497")]
	public void Build(MeshGenerationContext mgc) { }

	[Token(Token = "0x6002498")]
	protected abstract void DrawVisualElementBackground(MeshGenerationContext mgc) { }

	[Token(Token = "0x6002499")]
	protected abstract void DrawVisualElementBorder(MeshGenerationContext mgc) { }

	[Token(Token = "0x600249A")]
	protected abstract void DrawVisualElementStencilMask(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BC736C", Offset = "0x1BC736C", Length = "0xF0")]
	[Token(Token = "0x600249E")]
	private static void InvokeGenerateVisualContent(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BC745C", Offset = "0x1BC745C", Length = "0x19C")]
	[Token(Token = "0x600249D")]
	private static void PopVisualElementClipping(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BC7128", Offset = "0x1BC7128", Length = "0x244")]
	[Token(Token = "0x600249C")]
	private void PushVisualElementClipping(MeshGenerationContext mgc) { }

	[Token(Token = "0x6002496")]
	public abstract bool RequiresStencilMask(VisualElement ve) { }

	[Token(Token = "0x600249B")]
	public abstract void ScheduleMeshGenerationJobs(MeshGenerationContext mgc) { }

}

