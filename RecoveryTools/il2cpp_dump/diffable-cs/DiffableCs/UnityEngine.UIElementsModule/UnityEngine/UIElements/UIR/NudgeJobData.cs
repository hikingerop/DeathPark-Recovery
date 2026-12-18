namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200052B")]
internal struct NudgeJobData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001152")]
	public IntPtr headSrc; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001153")]
	public IntPtr headDst; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001154")]
	public int headCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001155")]
	public IntPtr tailSrc; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001156")]
	public IntPtr tailDst; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001157")]
	public int tailCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001158")]
	public Matrix4x4 transform; //Field offset: 0x2C

}

