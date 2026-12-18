namespace UnityEngine.Experimental.Playables;

[NativeHeader("Runtime/Graphics/RenderTexture.h")]
[NativeHeader("Runtime/Graphics/Director/TexturePlayableOutput.h")]
[NativeHeader("Runtime/Export/Director/TexturePlayableOutput.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("TexturePlayableOutputBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000381")]
public struct TexturePlayableOutput : IPlayableOutput
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BD5")]
	private PlayableOutputHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1A6F9E8", Offset = "0x1A6F9E8", Length = "0xC")]
	[Token(Token = "0x60012E0")]
	public override PlayableOutputHandle GetHandle() { }

}

