namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200052D")]
internal struct CopyMeshJobData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400116E")]
	public IntPtr vertSrc; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400116F")]
	public IntPtr vertDst; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001170")]
	public int vertCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001171")]
	public IntPtr indexSrc; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001172")]
	public IntPtr indexDst; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001173")]
	public int indexCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001174")]
	public int indexOffset; //Field offset: 0x2C

}

