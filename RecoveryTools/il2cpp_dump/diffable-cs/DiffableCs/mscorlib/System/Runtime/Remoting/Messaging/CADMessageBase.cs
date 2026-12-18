namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000382")]
internal class CADMessageBase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E19")]
	protected Object[] _args; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E1A")]
	protected Byte[] _serializedArgs; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E1B")]
	protected int _propertyCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E1C")]
	protected CADArgHolder _callContext; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E1D")]
	internal Byte[] serializedMethod; //Field offset: 0x30

	[Address(RVA = "0x11AC170", Offset = "0x11AC170", Length = "0x94")]
	[Token(Token = "0x6001BD4")]
	public CADMessageBase(IMethodMessage msg) { }

	[Address(RVA = "0x11ADBD0", Offset = "0x11ADBD0", Length = "0x88")]
	[Token(Token = "0x6001BDF")]
	internal LogicalCallContext GetLogicalCallContext(ArrayList args) { }

	[Address(RVA = "0x11AC204", Offset = "0x11AC204", Length = "0x84")]
	[Token(Token = "0x6001BD5")]
	internal MethodBase GetMethod() { }

	[Address(RVA = "0x11AC288", Offset = "0x11AC288", Length = "0x1B8")]
	[Token(Token = "0x6001BD6")]
	protected static Type[] GetSignature(MethodBase methodBase, bool load) { }

	[Address(RVA = "0x11ACDB8", Offset = "0x11ACDB8", Length = "0x170")]
	[Token(Token = "0x6001BD9")]
	private static bool IsPossibleToIgnoreMarshal(object obj) { }

	[Address(RVA = "0x11ACF28", Offset = "0x11ACF28", Length = "0x1BC")]
	[Token(Token = "0x6001BDA")]
	protected object MarshalArgument(object arg, ref ArrayList args) { }

	[Address(RVA = "0x11AD7B8", Offset = "0x11AD7B8", Length = "0xF0")]
	[Token(Token = "0x6001BDC")]
	internal Object[] MarshalArguments(Object[] arguments, ref ArrayList args) { }

	[Address(RVA = "0x11AC440", Offset = "0x11AC440", Length = "0x6C8")]
	[Token(Token = "0x6001BD7")]
	internal static int MarshalProperties(IDictionary dict, ref ArrayList args) { }

	[Address(RVA = "0x11AD998", Offset = "0x11AD998", Length = "0x238")]
	[Token(Token = "0x6001BDE")]
	protected void SaveLogicalCallContext(IMethodMessage msg, ref ArrayList serializeList) { }

	[Address(RVA = "0x11AD0E4", Offset = "0x11AD0E4", Length = "0x6D4")]
	[Token(Token = "0x6001BDB")]
	protected object UnmarshalArgument(object arg, ArrayList args) { }

	[Address(RVA = "0x11AD8A8", Offset = "0x11AD8A8", Length = "0xF0")]
	[Token(Token = "0x6001BDD")]
	internal Object[] UnmarshalArguments(Object[] arguments, ArrayList args) { }

	[Address(RVA = "0x11ACC7C", Offset = "0x11ACC7C", Length = "0x13C")]
	[Token(Token = "0x6001BD8")]
	internal static void UnmarshalProperties(IDictionary dict, int count, ArrayList args) { }

}

