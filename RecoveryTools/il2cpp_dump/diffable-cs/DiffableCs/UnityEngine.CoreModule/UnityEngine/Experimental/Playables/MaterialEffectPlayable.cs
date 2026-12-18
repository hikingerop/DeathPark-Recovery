namespace UnityEngine.Experimental.Playables;

[NativeHeader("Runtime/Export/Director/MaterialEffectPlayable.bindings.h")]
[NativeHeader("Runtime/Shaders/Director/MaterialEffectPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("MaterialEffectPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200037F")]
public struct MaterialEffectPlayable : IPlayable, IEquatable<MaterialEffectPlayable>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BD3")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1A6F8EC", Offset = "0x1A6F8EC", Length = "0x78")]
	[Token(Token = "0x60012DD")]
	public override bool Equals(MaterialEffectPlayable other) { }

	[Address(RVA = "0x1A6F8E0", Offset = "0x1A6F8E0", Length = "0xC")]
	[Token(Token = "0x60012DC")]
	public override PlayableHandle GetHandle() { }

}

