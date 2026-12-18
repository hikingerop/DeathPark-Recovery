namespace UnityEngine;

[NativeHeader("Runtime/Export/Graphics/Graphics.bindings.h")]
[Token(Token = "0x20000C4")]
public sealed class LightProbes : object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400023A")]
	private static Action lightProbesUpdated; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400023B")]
	private static Action tetrahedralizationCompleted; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400023C")]
	private static Action needsRetetrahedralization; //Field offset: 0x10

	[Address(RVA = "0x1A03EC0", Offset = "0x1A03EC0", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x60003BB")]
	private static void Internal_CallLightProbesUpdatedFunction() { }

	[Address(RVA = "0x1A03F88", Offset = "0x1A03F88", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x60003BD")]
	private static void Internal_CallNeedsRetetrahedralizationFunction() { }

	[Address(RVA = "0x1A03F24", Offset = "0x1A03F24", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x60003BC")]
	private static void Internal_CallTetrahedralizationCompletedFunction() { }

}

