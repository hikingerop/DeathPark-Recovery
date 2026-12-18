namespace UnityEngine.Rendering;

[Token(Token = "0x2000196")]
public struct RTHandleProperties
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40007C8")]
	public Vector2Int previousViewportSize; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40007C9")]
	public Vector2Int previousRenderTargetSize; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007CA")]
	public Vector2Int currentViewportSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007CB")]
	public Vector2Int currentRenderTargetSize; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007CC")]
	public Vector4 rtHandleScale; //Field offset: 0x20

}

