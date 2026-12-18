namespace System.Runtime.Serialization;

[Token(Token = "0x20003C2")]
internal class FixupHolder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000EBA")]
	internal long m_id; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000EBB")]
	internal object m_fixupInfo; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000EBC")]
	internal int m_fixupType; //Field offset: 0x20

	[Address(RVA = "0x11BEEAC", Offset = "0x11BEEAC", Length = "0x3C")]
	[Token(Token = "0x6001D79")]
	internal FixupHolder(long id, object fixupInfo, int fixupType) { }

}

