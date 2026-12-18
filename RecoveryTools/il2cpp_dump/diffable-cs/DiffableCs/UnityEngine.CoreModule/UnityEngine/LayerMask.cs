namespace UnityEngine;

[NativeClass("BitField", "struct BitField;")]
[NativeHeader("Runtime/BaseClasses/BitField.h")]
[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x200017D")]
public struct LayerMask
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("m_Bits")]
	[Token(Token = "0x40005E0")]
	private int m_Mask; //Field offset: 0x0

	[Token(Token = "0x170001BC")]
	public int value
	{
		[Address(RVA = "0x1A32ED8", Offset = "0x1A32ED8", Length = "0x8")]
		[Token(Token = "0x6000A7B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A32ED8", Offset = "0x1A32ED8", Length = "0x8")]
	[Token(Token = "0x6000A7B")]
	public int get_value() { }

	[Address(RVA = "0x1A32ED4", Offset = "0x1A32ED4", Length = "0x4")]
	[Token(Token = "0x6000A7A")]
	public static LayerMask op_Implicit(int intVal) { }

	[Address(RVA = "0x1A32ED0", Offset = "0x1A32ED0", Length = "0x4")]
	[Token(Token = "0x6000A79")]
	public static int op_Implicit(LayerMask mask) { }

}

