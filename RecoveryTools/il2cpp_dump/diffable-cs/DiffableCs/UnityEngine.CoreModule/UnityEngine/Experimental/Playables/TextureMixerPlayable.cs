namespace UnityEngine.Experimental.Playables;

[NativeHeader("Runtime/Graphics/Director/TextureMixerPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Export/Director/TextureMixerPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("TextureMixerPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000380")]
public struct TextureMixerPlayable : IPlayable, IEquatable<TextureMixerPlayable>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BD4")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1A6F970", Offset = "0x1A6F970", Length = "0x78")]
	[Token(Token = "0x60012DF")]
	public override bool Equals(TextureMixerPlayable other) { }

	[Address(RVA = "0x1A6F964", Offset = "0x1A6F964", Length = "0xC")]
	[Token(Token = "0x60012DE")]
	public override PlayableHandle GetHandle() { }

}

