namespace System.Reflection;

[Token(Token = "0x20004C2")]
public sealed class Missing : ISerializable
{
	[Token(Token = "0x40012D5")]
	public static readonly Missing Value; //Field offset: 0x0

	[Address(RVA = "0x11E6088", Offset = "0x11E6088", Length = "0x5C")]
	[Token(Token = "0x60021C4")]
	private static Missing() { }

	[Address(RVA = "0x11E6048", Offset = "0x11E6048", Length = "0x8")]
	[Token(Token = "0x60021C2")]
	private Missing() { }

	[Address(RVA = "0x11E6050", Offset = "0x11E6050", Length = "0x38")]
	[Token(Token = "0x60021C3")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

