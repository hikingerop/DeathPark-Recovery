namespace System.Runtime.Serialization;

[Token(Token = "0x20003B7")]
internal sealed class SerializationEvents
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E8B")]
	private readonly List<MethodInfo> _onSerializingMethods; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E8C")]
	private readonly List<MethodInfo> _onSerializedMethods; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E8D")]
	private readonly List<MethodInfo> _onDeserializingMethods; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E8E")]
	private readonly List<MethodInfo> _onDeserializedMethods; //Field offset: 0x28

	[Token(Token = "0x170003A4")]
	internal bool HasOnSerializingEvents
	{
		[Address(RVA = "0x11B82A4", Offset = "0x11B82A4", Length = "0x20")]
		[Token(Token = "0x6001D00")]
		internal get { } //Length: 32
	}

	[Address(RVA = "0x11B7F94", Offset = "0x11B7F94", Length = "0x134")]
	[Token(Token = "0x6001CFE")]
	internal SerializationEvents(Type t) { }

	[Address(RVA = "0x11B8424", Offset = "0x11B8424", Length = "0x2B0")]
	[Token(Token = "0x6001D07")]
	private static SerializationEventHandler AddOnDelegate(object obj, SerializationEventHandler handler, List<MethodInfo> methods) { }

	[Address(RVA = "0x11B86D4", Offset = "0x11B86D4", Length = "0x14")]
	[Token(Token = "0x6001D05")]
	internal SerializationEventHandler AddOnDeserialized(object obj, SerializationEventHandler handler) { }

	[Address(RVA = "0x11B8410", Offset = "0x11B8410", Length = "0x14")]
	[Token(Token = "0x6001D04")]
	internal SerializationEventHandler AddOnSerialized(object obj, SerializationEventHandler handler) { }

	[Address(RVA = "0x11B82A4", Offset = "0x11B82A4", Length = "0x20")]
	[Token(Token = "0x6001D00")]
	internal bool get_HasOnSerializingEvents() { }

	[Address(RVA = "0x11B80C8", Offset = "0x11B80C8", Length = "0x1DC")]
	[Token(Token = "0x6001CFF")]
	private List<MethodInfo> GetMethodsWithAttribute(Type attribute, Type t) { }

	[Address(RVA = "0x11B8318", Offset = "0x11B8318", Length = "0x50")]
	[Token(Token = "0x6001D06")]
	private static void InvokeOnDelegate(object obj, StreamingContext context, List<MethodInfo> methods) { }

	[Address(RVA = "0x11B83BC", Offset = "0x11B83BC", Length = "0x54")]
	[Token(Token = "0x6001D03")]
	internal void InvokeOnDeserialized(object obj, StreamingContext context) { }

	[Address(RVA = "0x11B8368", Offset = "0x11B8368", Length = "0x54")]
	[Token(Token = "0x6001D02")]
	internal void InvokeOnDeserializing(object obj, StreamingContext context) { }

	[Address(RVA = "0x11B82C4", Offset = "0x11B82C4", Length = "0x54")]
	[Token(Token = "0x6001D01")]
	internal void InvokeOnSerializing(object obj, StreamingContext context) { }

}

