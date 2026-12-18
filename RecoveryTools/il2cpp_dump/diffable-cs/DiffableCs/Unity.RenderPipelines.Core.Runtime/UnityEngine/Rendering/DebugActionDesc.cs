namespace UnityEngine.Rendering;

[Token(Token = "0x200008F")]
internal class DebugActionDesc
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001E0")]
	public string axisTrigger; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001E1")]
	public List<String[]> buttonTriggerList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001E2")]
	public List<KeyCode[]> keyTriggerList; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001E3")]
	public DebugActionRepeatMode repeatMode; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40001E4")]
	public float repeatDelay; //Field offset: 0x2C

	[Address(RVA = "0x18EECA8", Offset = "0x18EECA8", Length = "0xE0")]
	[Token(Token = "0x60005C9")]
	public DebugActionDesc() { }

}

