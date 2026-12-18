namespace System.Runtime.Serialization;

[Token(Token = "0x20003C8")]
public sealed class SafeSerializationEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ECA")]
	private StreamingContext m_streamingContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ECB")]
	private List<Object> m_serializedStates; //Field offset: 0x20

	[Token(Token = "0x170003C5")]
	internal IList<Object> SerializedStates
	{
		[Address(RVA = "0x11BFB3C", Offset = "0x11BFB3C", Length = "0x8")]
		[Token(Token = "0x6001D94")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11BFA84", Offset = "0x11BFA84", Length = "0xB8")]
	[Token(Token = "0x6001D93")]
	internal SafeSerializationEventArgs(StreamingContext streamingContext) { }

	[Address(RVA = "0x11BFB3C", Offset = "0x11BFB3C", Length = "0x8")]
	[Token(Token = "0x6001D94")]
	internal IList<Object> get_SerializedStates() { }

}

