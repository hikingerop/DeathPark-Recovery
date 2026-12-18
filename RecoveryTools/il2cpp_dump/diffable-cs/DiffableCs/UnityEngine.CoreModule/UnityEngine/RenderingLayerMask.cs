namespace UnityEngine;

[NativeClass("RenderingLayerMask", "struct RenderingLayerMask;")]
[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[NativeHeader("Runtime/Graphics/RenderingLayerMask.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x2000147")]
public struct RenderingLayerMask
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400057C")]
	private static readonly RenderingLayerMask <defaultRenderingLayerMask>k__BackingField; //Field offset: 0x0
	[Token(Token = "0x400057D")]
	internal const int maxRenderingLayerSize = 32; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[NativeName("m_Bits")]
	[Token(Token = "0x400057B")]
	private uint m_Bits; //Field offset: 0x0

	[Address(RVA = "0x1A2ABF8", Offset = "0x1A2ABF8", Length = "0x4C")]
	[Token(Token = "0x6000975")]
	private static RenderingLayerMask() { }

	[Address(RVA = "0x1A2ABA8", Offset = "0x1A2ABA8", Length = "0x28")]
	[StaticAccessor("GetTagManager()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000973")]
	public static int GetDefinedRenderingLayerCount() { }

	[Address(RVA = "0x1A2ABD0", Offset = "0x1A2ABD0", Length = "0x28")]
	[StaticAccessor("GetTagManager()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000974")]
	public static int GetRenderingLayerCount() { }

	[Address(RVA = "0x1A2AA54", Offset = "0x1A2AA54", Length = "0x4")]
	[Token(Token = "0x600096F")]
	public static uint op_Implicit(RenderingLayerMask mask) { }

	[Address(RVA = "0x1A2AA58", Offset = "0x1A2AA58", Length = "0x4")]
	[Token(Token = "0x6000970")]
	public static int op_Implicit(RenderingLayerMask mask) { }

	[Address(RVA = "0x1A2AA5C", Offset = "0x1A2AA5C", Length = "0x4")]
	[Token(Token = "0x6000971")]
	public static RenderingLayerMask op_Implicit(int intVal) { }

	[Address(RVA = "0x1A2AA60", Offset = "0x1A2AA60", Length = "0x104")]
	[NativeMethod("RenderingLayerToString")]
	[StaticAccessor("GetTagManager()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000972")]
	public static string RenderingLayerToName(int layer) { }

	[Address(RVA = "0x1A2AB64", Offset = "0x1A2AB64", Length = "0x44")]
	[Token(Token = "0x6000976")]
	private static void RenderingLayerToName_Injected(int layer, out ManagedSpanWrapper ret) { }

}

