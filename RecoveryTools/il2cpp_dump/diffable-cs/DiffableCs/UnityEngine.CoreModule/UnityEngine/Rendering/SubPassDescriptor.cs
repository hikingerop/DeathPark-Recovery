namespace UnityEngine.Rendering;

[Token(Token = "0x200030A")]
public struct SubPassDescriptor
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008E7")]
	public AttachmentIndexArray inputs; //Field offset: 0x0
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40008E8")]
	public AttachmentIndexArray colorOutputs; //Field offset: 0x24
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40008E9")]
	public SubPassFlags flags; //Field offset: 0x48

}

