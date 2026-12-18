namespace System.Reflection;

[Token(Token = "0x20004E0")]
internal class MemberInfoSerializationHolder : ISerializable, IObjectReference
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400138F")]
	private string m_memberName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001390")]
	private RuntimeType m_reflectedType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001391")]
	private string m_signature; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001392")]
	private string m_signature2; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001393")]
	private MemberTypes m_memberType; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001394")]
	private SerializationInfo m_info; //Field offset: 0x38

	[Address(RVA = "0x11EB9CC", Offset = "0x11EB9CC", Length = "0x2D8")]
	[Token(Token = "0x60022FD")]
	internal MemberInfoSerializationHolder(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11EBCA4", Offset = "0x11EBCA4", Length = "0x58")]
	[Token(Token = "0x60022FE")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11EBCFC", Offset = "0x11EBCFC", Length = "0x864")]
	[Token(Token = "0x60022FF")]
	public override object GetRealObject(StreamingContext context) { }

	[Address(RVA = "0x11EB6C4", Offset = "0x11EB6C4", Length = "0x10")]
	[Token(Token = "0x60022FB")]
	public static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, MemberTypes type) { }

	[Address(RVA = "0x11EB6D4", Offset = "0x11EB6D4", Length = "0x2F8")]
	[Token(Token = "0x60022FC")]
	public static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, string signature2, MemberTypes type, Type[] genericArguments) { }

}

