namespace System.Diagnostics.Tracing;

[AttributeUsage(AttributeTargets::Method (64))]
[Token(Token = "0x2000567")]
public sealed class EventAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016E9")]
	private int <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40016EA")]
	private EventLevel <Level>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40016EB")]
	private EventKeywords <Keywords>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40016EC")]
	private string <Message>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170005FD")]
	private int EventId
	{
		[Address(RVA = "0x1244378", Offset = "0x1244378", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002833")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170005FF")]
	public EventKeywords Keywords
	{
		[Address(RVA = "0x1244388", Offset = "0x1244388", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002835")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005FE")]
	public EventLevel Level
	{
		[Address(RVA = "0x1244380", Offset = "0x1244380", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002834")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000600")]
	public string Message
	{
		[Address(RVA = "0x1244390", Offset = "0x1244390", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002836")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1244350", Offset = "0x1244350", Length = "0x28")]
	[Token(Token = "0x6002832")]
	public EventAttribute(int eventId) { }

	[Address(RVA = "0x1244378", Offset = "0x1244378", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002833")]
	private void set_EventId(int value) { }

	[Address(RVA = "0x1244388", Offset = "0x1244388", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002835")]
	public void set_Keywords(EventKeywords value) { }

	[Address(RVA = "0x1244380", Offset = "0x1244380", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002834")]
	public void set_Level(EventLevel value) { }

	[Address(RVA = "0x1244390", Offset = "0x1244390", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002836")]
	public void set_Message(string value) { }

}

