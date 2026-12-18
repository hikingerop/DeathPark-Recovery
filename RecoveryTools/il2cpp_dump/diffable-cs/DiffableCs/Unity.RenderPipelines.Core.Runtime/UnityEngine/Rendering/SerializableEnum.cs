namespace UnityEngine.Rendering;

[Token(Token = "0x2000063")]
public class SerializableEnum
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000141")]
	private string m_EnumValueAsString; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000142")]
	private string m_EnumTypeAsString; //Field offset: 0x18

	[Token(Token = "0x17000043")]
	public Enum value
	{
		[Address(RVA = "0x18E5DF4", Offset = "0x18E5DF4", Length = "0x120")]
		[Token(Token = "0x60004DD")]
		 get { } //Length: 288
		[Address(RVA = "0x18E5F14", Offset = "0x18E5F14", Length = "0x30")]
		[Token(Token = "0x60004DE")]
		 set { } //Length: 48
	}

	[Address(RVA = "0x18E5F44", Offset = "0x18E5F44", Length = "0x84")]
	[Token(Token = "0x60004DF")]
	public SerializableEnum(Type enumType) { }

	[Address(RVA = "0x18E5DF4", Offset = "0x18E5DF4", Length = "0x120")]
	[Token(Token = "0x60004DD")]
	public Enum get_value() { }

	[Address(RVA = "0x18E5F14", Offset = "0x18E5F14", Length = "0x30")]
	[Token(Token = "0x60004DE")]
	public void set_value(Enum value) { }

}

