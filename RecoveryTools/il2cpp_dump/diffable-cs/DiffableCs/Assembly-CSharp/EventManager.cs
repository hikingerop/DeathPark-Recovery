//Type is in global namespace

[Token(Token = "0x20001AB")]
public class EventManager
{
	[CompilerGenerated]
	[Token(Token = "0x40006D2")]
	private static readonly EventManager <Instance>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006D3")]
	private Dictionary<String, Action> eventDictionary; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006D4")]
	private Dictionary<String, List`1<Delegate>> eventDictionaryWithParam; //Field offset: 0x18

	[Token(Token = "0x17000164")]
	public static EventManager Instance
	{
		[Address(RVA = "0xE5BDAC", Offset = "0xE5BDAC", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000837")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xE5BF20", Offset = "0xE5BF20", Length = "0x64")]
	[Token(Token = "0x6000840")]
	private static EventManager() { }

	[Address(RVA = "0xE5BE04", Offset = "0xE5BE04", Length = "0x1C")]
	[Token(Token = "0x6000838")]
	private EventManager() { }

	[Address(RVA = "0xE5BDAC", Offset = "0xE5BDAC", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000837")]
	public static EventManager get_Instance() { }

	[Address(RVA = "0xE5BE20", Offset = "0xE5BE20", Length = "0x100")]
	[Token(Token = "0x6000839")]
	private void Init() { }

	[Address(RVA = "0xE4FD18", Offset = "0xE4FD18", Length = "0x88")]
	[Token(Token = "0x600083C")]
	public void SendEvent(string eventName) { }

	[Address(RVA = "0xF21B98", Offset = "0xF21B98", Length = "0x33C")]
	[Token(Token = "0x600083F")]
	public void SendEvent(string eventName, T eventParam) { }

	[Address(RVA = "0xE50544", Offset = "0xE50544", Length = "0x134")]
	[Token(Token = "0x600083A")]
	public void StartListening(string eventName, Action listener) { }

	[Address(RVA = "0xF21ED4", Offset = "0xF21ED4", Length = "0x108")]
	[Token(Token = "0x600083D")]
	public void StartListening(string eventName, Action<T> listener) { }

	[Address(RVA = "0xE52074", Offset = "0xE52074", Length = "0xE4")]
	[Token(Token = "0x600083B")]
	public void StopListening(string eventName, Action listener) { }

	[Address(RVA = "0xF21FDC", Offset = "0xF21FDC", Length = "0xC8")]
	[Token(Token = "0x600083E")]
	public void StopListening(string eventName, Action<T> listener) { }

}

