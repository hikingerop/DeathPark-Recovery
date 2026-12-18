namespace System.Reflection;

[CLSCompliant(False)]
[Token(Token = "0x20004C7")]
public sealed class Pointer : ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40012ED")]
	private readonly Void* _ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40012EE")]
	private readonly Type _ptrType; //Field offset: 0x18

	[Address(RVA = "0x11E6C80", Offset = "0x11E6C80", Length = "0x2C")]
	[Token(Token = "0x60021E5")]
	private Pointer(Void* ptr, Type ptrType) { }

	[Address(RVA = "0x11E6CAC", Offset = "0x11E6CAC", Length = "0x164")]
	[Token(Token = "0x60021E6")]
	public static object Box(Void* ptr, Type type) { }

	[Address(RVA = "0x11E6E10", Offset = "0x11E6E10", Length = "0x38")]
	[Token(Token = "0x60021E7")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

