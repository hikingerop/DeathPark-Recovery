namespace System;

[Token(Token = "0x200016E")]
internal class UnitySerializationHolder : ISerializable, IObjectReference
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005B7")]
	private Type[] m_instantiation; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005B8")]
	private Int32[] m_elementTypes; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005B9")]
	private int m_genericParameterPosition; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005BA")]
	private Type m_declaringType; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005BB")]
	private MethodBase m_declaringMethod; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005BC")]
	private string m_data; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005BD")]
	private string m_assemblyName; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005BE")]
	private int m_unityType; //Field offset: 0x48

	[Address(RVA = "0x12D9EF0", Offset = "0x12D9EF0", Length = "0x3D8")]
	[Token(Token = "0x6000E6F")]
	internal UnitySerializationHolder(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12D9598", Offset = "0x12D9598", Length = "0x288")]
	[Token(Token = "0x6000E6A")]
	internal static RuntimeType AddElementTypes(SerializationInfo info, RuntimeType type) { }

	[Address(RVA = "0x12DA3CC", Offset = "0x12DA3CC", Length = "0x50")]
	[Token(Token = "0x6000E71")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12DA41C", Offset = "0x12DA41C", Length = "0x52C")]
	[Token(Token = "0x6000E72")]
	public override object GetRealObject(StreamingContext context) { }

	[Address(RVA = "0x12D9910", Offset = "0x12D9910", Length = "0x124")]
	[Token(Token = "0x6000E6C")]
	internal static void GetUnitySerializationInfo(SerializationInfo info, int unityType) { }

	[Address(RVA = "0x12D9A34", Offset = "0x12D9A34", Length = "0x360")]
	[Token(Token = "0x6000E6D")]
	internal static void GetUnitySerializationInfo(SerializationInfo info, RuntimeType type) { }

	[Address(RVA = "0x12D9D94", Offset = "0x12D9D94", Length = "0x15C")]
	[Token(Token = "0x6000E6E")]
	internal static void GetUnitySerializationInfo(SerializationInfo info, int unityType, string data, RuntimeAssembly assembly) { }

	[Address(RVA = "0x12D9820", Offset = "0x12D9820", Length = "0xF0")]
	[Token(Token = "0x6000E6B")]
	internal Type MakeElementTypes(Type type) { }

	[Address(RVA = "0x12DA2C8", Offset = "0x12DA2C8", Length = "0x94")]
	[Token(Token = "0x6000E70")]
	private void ThrowInsufficientInformation(string field) { }

}

