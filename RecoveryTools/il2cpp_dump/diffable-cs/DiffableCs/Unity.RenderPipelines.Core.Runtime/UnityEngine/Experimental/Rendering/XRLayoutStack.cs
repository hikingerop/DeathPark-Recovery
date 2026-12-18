namespace UnityEngine.Experimental.Rendering;

[Token(Token = "0x200000E")]
internal class XRLayoutStack : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000036")]
	private readonly Stack<XRLayout> m_Stack; //Field offset: 0x10

	[Token(Token = "0x17000009")]
	public XRLayout top
	{
		[Address(RVA = "0x18D8F5C", Offset = "0x18D8F5C", Length = "0x5C")]
		[Token(Token = "0x6000033")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x18D9148", Offset = "0x18D9148", Length = "0x7C")]
	[Token(Token = "0x6000036")]
	public XRLayoutStack() { }

	[Address(RVA = "0x18D90B4", Offset = "0x18D90B4", Length = "0x94")]
	[Token(Token = "0x6000035")]
	public override void Dispose() { }

	[Address(RVA = "0x18D8F5C", Offset = "0x18D8F5C", Length = "0x5C")]
	[Token(Token = "0x6000033")]
	public XRLayout get_top() { }

	[Address(RVA = "0x18D8EB0", Offset = "0x18D8EB0", Length = "0xAC")]
	[Token(Token = "0x6000032")]
	public XRLayout New() { }

	[Address(RVA = "0x18D8FB8", Offset = "0x18D8FB8", Length = "0xFC")]
	[Token(Token = "0x6000034")]
	public void Release() { }

}

