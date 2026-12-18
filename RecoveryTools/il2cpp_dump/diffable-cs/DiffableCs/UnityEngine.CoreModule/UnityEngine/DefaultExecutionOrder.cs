namespace UnityEngine;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x200015B")]
[UsedByNativeCode]
public class DefaultExecutionOrder : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000597")]
	private int m_Order; //Field offset: 0x10

	[Token(Token = "0x170001A3")]
	public int order
	{
		[Address(RVA = "0x1A2C67C", Offset = "0x1A2C67C", Length = "0x8")]
		[Token(Token = "0x60009C0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A2C964", Offset = "0x1A2C964", Length = "0x28")]
	[Token(Token = "0x60009BF")]
	public DefaultExecutionOrder(int order) { }

	[Address(RVA = "0x1A2C67C", Offset = "0x1A2C67C", Length = "0x8")]
	[Token(Token = "0x60009C0")]
	public int get_order() { }

}

