namespace UnityEngine;

[AttributeUsage(AttributeTargets::Method (64), AllowMultiple = False)]
[RequiredByNativeCode]
[Token(Token = "0x2000185")]
public class RuntimeInitializeOnLoadMethodAttribute : PreserveAttribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005EF")]
	private RuntimeInitializeLoadType m_LoadType; //Field offset: 0x10

	[Token(Token = "0x170001C4")]
	private RuntimeInitializeLoadType loadType
	{
		[Address(RVA = "0x1A34D9C", Offset = "0x1A34D9C", Length = "0x8")]
		[Token(Token = "0x6000AC1")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1A34D74", Offset = "0x1A34D74", Length = "0x28")]
	[Token(Token = "0x6000AC0")]
	public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType loadType) { }

	[Address(RVA = "0x1A34D9C", Offset = "0x1A34D9C", Length = "0x8")]
	[Token(Token = "0x6000AC1")]
	private void set_loadType(RuntimeInitializeLoadType value) { }

}

