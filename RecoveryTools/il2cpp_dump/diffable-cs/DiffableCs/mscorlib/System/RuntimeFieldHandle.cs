namespace System;

[ComVisible(True)]
[Token(Token = "0x2000198")]
public struct RuntimeFieldHandle : ISerializable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000677")]
	private IntPtr value; //Field offset: 0x0

	[Token(Token = "0x1700015E")]
	public IntPtr Value
	{
		[Address(RVA = "0x12E5BFC", Offset = "0x12E5BFC", Length = "0x8")]
		[Token(Token = "0x6000F61")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12E5A78", Offset = "0x12E5A78", Length = "0x8")]
	[Token(Token = "0x6000F5F")]
	internal RuntimeFieldHandle(IntPtr v) { }

	[Address(RVA = "0x12E5A80", Offset = "0x12E5A80", Length = "0x17C")]
	[Token(Token = "0x6000F60")]
	private RuntimeFieldHandle(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E5D88", Offset = "0x12E5D88", Length = "0xF0")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F63")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12E5BFC", Offset = "0x12E5BFC", Length = "0x8")]
	[Token(Token = "0x6000F61")]
	public IntPtr get_Value() { }

	[Address(RVA = "0x12E5E78", Offset = "0x12E5E78", Length = "0x8")]
	[Token(Token = "0x6000F64")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12E5C04", Offset = "0x12E5C04", Length = "0x184")]
	[Token(Token = "0x6000F62")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E5E84", Offset = "0x12E5E84", Length = "0x4")]
	[Token(Token = "0x6000F66")]
	internal static void SetValue(RuntimeFieldInfo field, object obj, object value, RuntimeType fieldType, FieldAttributes fieldAttr, RuntimeType declaringType, ref bool domainInitialized) { }

	[Address(RVA = "0x12E5E88", Offset = "0x12E5E88", Length = "0x4")]
	[Token(Token = "0x6000F67")]
	internal static void SetValueDirect(RuntimeFieldInfo field, RuntimeType fieldType, Void* pTypedRef, object value, RuntimeType contextType) { }

	[Address(RVA = "0x12E5E80", Offset = "0x12E5E80", Length = "0x4")]
	[Token(Token = "0x6000F65")]
	private static void SetValueInternal(FieldInfo fi, object obj, object value) { }

}

