namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableCulling.h")]
[NativeHeader("Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
[Token(Token = "0x2000316")]
public struct CullingResults : IEquatable<CullingResults>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000943")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.VFXModule"})]
	internal IntPtr ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000944")]
	private CullingAllocationInfo* m_AllocationInfo; //Field offset: 0x8

	[Address(RVA = "0x1A635D4", Offset = "0x1A635D4", Length = "0x5C")]
	[Token(Token = "0x6001175")]
	public override bool Equals(CullingResults other) { }

	[Address(RVA = "0x1A63630", Offset = "0x1A63630", Length = "0x7C")]
	[Token(Token = "0x6001176")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A636AC", Offset = "0x1A636AC", Length = "0x28")]
	[Token(Token = "0x6001177")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A636D4", Offset = "0x1A636D4", Length = "0x2C")]
	[Token(Token = "0x6001178")]
	public static bool op_Equality(CullingResults left, CullingResults right) { }

}

