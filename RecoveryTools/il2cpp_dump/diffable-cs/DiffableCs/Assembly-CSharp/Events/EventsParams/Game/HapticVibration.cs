namespace Events.EventsParams.Game;

[Token(Token = "0x20002E0")]
public class HapticVibration
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C10")]
	public HapticTypes hapticType; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C11")]
	public float delay; //Field offset: 0x14

	[Address(RVA = "0xEA85D8", Offset = "0xEA85D8", Length = "0x38")]
	[Token(Token = "0x6000FDE")]
	public HapticVibration(HapticTypes hapticType, float delay = 0) { }

}

