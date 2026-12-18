//Type is in global namespace

[Token(Token = "0x2000020")]
public static class EventsNames
{
	[Token(Token = "0x4000098")]
	public static PlayerEventsNames Player; //Field offset: 0x0
	[Token(Token = "0x4000099")]
	public static UIEventsNames UI; //Field offset: 0x8
	[Token(Token = "0x400009A")]
	public static GameEventsNames Game; //Field offset: 0x10

	[Address(RVA = "0xE11C68", Offset = "0xE11C68", Length = "0xD4")]
	[Token(Token = "0x600008D")]
	private static EventsNames() { }

}

