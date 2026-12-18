namespace UnityEngine.Rendering;

[Token(Token = "0x200034F")]
public struct BatchCullingOutputDrawCommands
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AA2")]
	public BatchDrawCommand* drawCommands; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000AA3")]
	public BatchDrawCommandIndirect* indirectDrawCommands; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AA4")]
	public BatchDrawCommandProcedural* proceduralDrawCommands; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AA5")]
	public BatchDrawCommandProceduralIndirect* proceduralIndirectDrawCommands; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AA6")]
	public Int32* visibleInstances; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AA7")]
	public BatchDrawRange* drawRanges; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AA8")]
	public Single* instanceSortingPositions; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AA9")]
	public Int32* drawCommandPickingInstanceIDs; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AAA")]
	public int drawCommandCount; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000AAB")]
	public int indirectDrawCommandCount; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AAC")]
	public int proceduralDrawCommandCount; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000AAD")]
	public int proceduralIndirectDrawCommandCount; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000AAE")]
	public int visibleInstanceCount; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000AAF")]
	public int drawRangeCount; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000AB0")]
	public int instanceSortingPositionFloatCount; //Field offset: 0x58

}

