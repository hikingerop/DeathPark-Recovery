namespace System.Runtime.Serialization;

[ComVisible(True)]
[Token(Token = "0x20003BF")]
public class ObjectIDGenerator
{
	[Token(Token = "0x4000EA3")]
	private static readonly Int32[] sizes; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E9F")]
	internal int m_currentCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000EA0")]
	internal int m_currentSize; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000EA1")]
	internal Int64[] m_ids; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000EA2")]
	internal Object[] m_objs; //Field offset: 0x20

	[Address(RVA = "0x11BBA88", Offset = "0x11BBA88", Length = "0x94")]
	[Token(Token = "0x6001D32")]
	private static ObjectIDGenerator() { }

	[Address(RVA = "0x11BB3F0", Offset = "0x11BB3F0", Length = "0xDC")]
	[Token(Token = "0x6001D2D")]
	public ObjectIDGenerator() { }

	[Address(RVA = "0x11BB4CC", Offset = "0x11BB4CC", Length = "0xCC")]
	[Token(Token = "0x6001D2E")]
	private int FindElement(object obj, out bool found) { }

	[Address(RVA = "0x11BB598", Offset = "0x11BB598", Length = "0x170")]
	[Token(Token = "0x6001D2F")]
	public override long GetId(object obj, out bool firstTime) { }

	[Address(RVA = "0x11BB9B8", Offset = "0x11BB9B8", Length = "0xD0")]
	[Token(Token = "0x6001D30")]
	public override long HasId(object obj, out bool firstTime) { }

	[Address(RVA = "0x11BB708", Offset = "0x11BB708", Length = "0x2B0")]
	[Token(Token = "0x6001D31")]
	private void Rehash() { }

}

