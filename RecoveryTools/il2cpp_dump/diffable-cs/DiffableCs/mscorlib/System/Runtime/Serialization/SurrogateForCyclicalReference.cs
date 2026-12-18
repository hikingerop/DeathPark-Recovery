namespace System.Runtime.Serialization;

[Token(Token = "0x20003BE")]
internal sealed class SurrogateForCyclicalReference : ISerializationSurrogate
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E9E")]
	private ISerializationSurrogate innerSurrogate; //Field offset: 0x10

	[Address(RVA = "0x11BB244", Offset = "0x11BB244", Length = "0xD0")]
	[Token(Token = "0x6001D2B")]
	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11BB314", Offset = "0x11BB314", Length = "0xDC")]
	[Token(Token = "0x6001D2C")]
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector) { }

}

