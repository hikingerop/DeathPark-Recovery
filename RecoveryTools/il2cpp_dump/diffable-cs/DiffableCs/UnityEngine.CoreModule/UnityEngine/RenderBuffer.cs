namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[Token(Token = "0x20000BC")]
public struct RenderBuffer
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000224")]
	internal int m_RenderTextureInstanceID; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000225")]
	internal IntPtr m_BufferPtr; //Field offset: 0x8

}

