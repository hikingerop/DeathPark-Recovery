namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000006")]
public class MMNVAHAPEvent
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000A")]
	public int Time; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000B")]
	public string EventType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000C")]
	public double EventDuration; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000D")]
	public List<MMNVAHAPEventParameter> EventParameters; //Field offset: 0x28

	[Address(RVA = "0x1123C88", Offset = "0x1123C88", Length = "0x8")]
	[Token(Token = "0x6000005")]
	public MMNVAHAPEvent() { }

}

