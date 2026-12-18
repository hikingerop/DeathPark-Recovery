namespace System.Runtime.Serialization;

[Token(Token = "0x20003BA")]
public sealed class SerializationObjectManager
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E92")]
	private readonly Dictionary<Object, Object> _objectSeenTable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E93")]
	private readonly StreamingContext _context; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E94")]
	private SerializationEventHandler _onSerializedHandler; //Field offset: 0x28

	[Address(RVA = "0x11B8974", Offset = "0x11B8974", Length = "0x94")]
	[Token(Token = "0x6001D0D")]
	public SerializationObjectManager(StreamingContext context) { }

	[Address(RVA = "0x11B8B0C", Offset = "0x11B8B0C", Length = "0x90")]
	[Token(Token = "0x6001D10")]
	private void AddOnSerialized(object obj) { }

	[Address(RVA = "0x11B8B9C", Offset = "0x11B8B9C", Length = "0x24")]
	[Token(Token = "0x6001D0F")]
	public void RaiseOnSerializedEvent() { }

	[Address(RVA = "0x11B8A08", Offset = "0x11B8A08", Length = "0x104")]
	[Token(Token = "0x6001D0E")]
	public void RegisterObject(object obj) { }

}

