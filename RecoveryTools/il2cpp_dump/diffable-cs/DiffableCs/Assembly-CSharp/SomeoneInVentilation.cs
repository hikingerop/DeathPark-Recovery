//Type is in global namespace

[Token(Token = "0x2000226")]
public class SomeoneInVentilation : Screamer
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008F5")]
	public PlayableDirector director; //Field offset: 0x28

	[Address(RVA = "0xE834EC", Offset = "0xE834EC", Length = "0x8")]
	[Token(Token = "0x6000B94")]
	public SomeoneInVentilation() { }

	[Address(RVA = "0xE83430", Offset = "0xE83430", Length = "0xBC")]
	[Token(Token = "0x6000B93")]
	private void OnTriggerEnter(Collider collider) { }

}

