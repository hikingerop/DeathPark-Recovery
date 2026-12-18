namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200008B")]
internal class TargetPool
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002FA")]
	private readonly List<Int32> m_Pool; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002FB")]
	private int m_Current; //Field offset: 0x18

	[Address(RVA = "0x17D43C8", Offset = "0x17D43C8", Length = "0x98")]
	[Token(Token = "0x6000252")]
	internal TargetPool() { }

	[Address(RVA = "0x17D4460", Offset = "0x17D4460", Length = "0x24")]
	[Token(Token = "0x6000253")]
	internal int Get() { }

	[Address(RVA = "0x17D4484", Offset = "0x17D4484", Length = "0x11C")]
	[Token(Token = "0x6000254")]
	private int Get(int i) { }

	[Address(RVA = "0x17D45A0", Offset = "0x17D45A0", Length = "0x8")]
	[Token(Token = "0x6000255")]
	internal void Reset() { }

}

