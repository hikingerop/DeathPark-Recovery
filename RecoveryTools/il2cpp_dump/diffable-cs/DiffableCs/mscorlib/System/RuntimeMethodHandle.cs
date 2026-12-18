namespace System;

[ComVisible(True)]
[Token(Token = "0x2000199")]
public struct RuntimeMethodHandle : ISerializable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000678")]
	private IntPtr value; //Field offset: 0x0

	[Token(Token = "0x1700015F")]
	public IntPtr Value
	{
		[Address(RVA = "0x12E6010", Offset = "0x12E6010", Length = "0x8")]
		[Token(Token = "0x6000F6A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12E5E8C", Offset = "0x12E5E8C", Length = "0x8")]
	[Token(Token = "0x6000F68")]
	internal RuntimeMethodHandle(IntPtr v) { }

	[Address(RVA = "0x12E5E94", Offset = "0x12E5E94", Length = "0x17C")]
	[Token(Token = "0x6000F69")]
	private RuntimeMethodHandle(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E6294", Offset = "0x12E6294", Length = "0x158")]
	[Token(Token = "0x6000F6E")]
	internal static string ConstructInstantiation(RuntimeMethodInfo method, TypeNameFormatFlags format) { }

	[Address(RVA = "0x12E619C", Offset = "0x12E619C", Length = "0xF0")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F6C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12E6010", Offset = "0x12E6010", Length = "0x8")]
	[Token(Token = "0x6000F6A")]
	public IntPtr get_Value() { }

	[Address(RVA = "0x12E628C", Offset = "0x12E628C", Length = "0x8")]
	[Token(Token = "0x6000F6D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12E6018", Offset = "0x12E6018", Length = "0x184")]
	[Token(Token = "0x6000F6B")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E63EC", Offset = "0x12E63EC", Length = "0x10")]
	[Token(Token = "0x6000F6F")]
	internal bool IsNullHandle() { }

}

