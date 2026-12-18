namespace UnityEngine.UIElements.UIR;

[Extension]
[Token(Token = "0x2000519")]
internal static class CommandManipulator
{

	[Address(RVA = "0x1BC62E0", Offset = "0x1BC62E0", Length = "0x23C")]
	[Token(Token = "0x6002491")]
	public static void DisableElementRendering(RenderChain renderChain, VisualElement ve, bool renderingDisabled) { }

	[Address(RVA = "0x1BC5FA8", Offset = "0x1BC5FA8", Length = "0x194")]
	[Token(Token = "0x600248C")]
	private static void FindHeadCommandInsertionPoint(VisualElement ve, out RenderChainCommand prev, out RenderChainCommand next) { }

	[Address(RVA = "0x1BC613C", Offset = "0x1BC613C", Length = "0x108")]
	[Token(Token = "0x600248D")]
	private static void FindTailCommandInsertionPoint(VisualElement ve, out RenderChainCommand prev, out RenderChainCommand next) { }

	[Address(RVA = "0x1BC6244", Offset = "0x1BC6244", Length = "0x9C")]
	[Token(Token = "0x6002490")]
	private static void InjectCommandInBetween(RenderChain renderChain, RenderChainCommand cmd, RenderChainCommand prev, RenderChainCommand next) { }

	[Address(RVA = "0x1BC59CC", Offset = "0x1BC59CC", Length = "0x8C")]
	[Extension]
	[Token(Token = "0x600248A")]
	private static bool IsParentOrAncestorOf(VisualElement ve, VisualElement child) { }

	[Address(RVA = "0x1BC5EB8", Offset = "0x1BC5EB8", Length = "0xF0")]
	[Token(Token = "0x600248E")]
	private static void RemoveChain(RenderChain renderChain, RenderChainCommand first, RenderChainCommand last) { }

	[Address(RVA = "0x1BC651C", Offset = "0x1BC651C", Length = "0x360")]
	[Token(Token = "0x6002492")]
	private static void RemoveSingleCommand(RenderChain renderChain, VisualElement ve, RenderChainCommand cmd) { }

	[Address(RVA = "0x1BC5A58", Offset = "0x1BC5A58", Length = "0x1D0")]
	[Token(Token = "0x600248B")]
	public static void ReplaceCommands(RenderChain renderChain, VisualElement ve, EntryProcessor processor) { }

	[Address(RVA = "0x1BC5C28", Offset = "0x1BC5C28", Length = "0x290")]
	[Token(Token = "0x600248F")]
	public static void ResetCommands(RenderChain renderChain, VisualElement ve) { }

}

