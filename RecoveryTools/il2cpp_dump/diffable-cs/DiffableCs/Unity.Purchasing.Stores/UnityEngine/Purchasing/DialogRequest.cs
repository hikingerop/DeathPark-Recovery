namespace UnityEngine.Purchasing;

[Token(Token = "0x200006D")]
internal class DialogRequest
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000152")]
	public string QueryText; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000153")]
	public string OkayButtonText; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000154")]
	public string CancelButtonText; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000155")]
	public List<String> Options; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000156")]
	public Action<Boolean, Int32> Callback; //Field offset: 0x30

	[Address(RVA = "0x18C68E0", Offset = "0x18C68E0", Length = "0x8")]
	[Token(Token = "0x60001DC")]
	public DialogRequest() { }

}

