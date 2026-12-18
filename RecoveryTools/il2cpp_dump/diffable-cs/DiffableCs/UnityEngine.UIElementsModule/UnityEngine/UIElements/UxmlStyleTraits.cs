namespace UnityEngine.UIElements;

[Obsolete("UxmlStyleTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x2000487")]
public class UxmlStyleTraits : UxmlTraits
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F23")]
	private UxmlStringAttributeDescription m_Name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F24")]
	private UxmlStringAttributeDescription m_Path; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F25")]
	private UxmlStringAttributeDescription m_Src; //Field offset: 0x28

	[Address(RVA = "0x1BAB5CC", Offset = "0x1BAB5CC", Length = "0xF4")]
	[Token(Token = "0x6002231")]
	public UxmlStyleTraits() { }

}

