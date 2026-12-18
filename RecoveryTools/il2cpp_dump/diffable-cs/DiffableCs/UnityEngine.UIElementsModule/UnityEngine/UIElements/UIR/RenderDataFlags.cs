namespace UnityEngine.UIElements.UIR;

[Flags]
[Token(Token = "0x200054E")]
internal enum RenderDataFlags
{
	IsInChain = 1,
	IsGroupTransform = 2,
	IsIgnoringDynamicColorHint = 4,
	HasExtraData = 8,
	HasExtraMeshes = 16,
}

