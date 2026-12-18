namespace UnityEngine.UIElements;

[Token(Token = "0x20004C1")]
public class UxmlEnumeration : UxmlTypeRestriction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F79")]
	private List<String> m_Values; //Field offset: 0x10

	[Token(Token = "0x17000934")]
	public IEnumerable<String> values
	{
		[Address(RVA = "0x1BB19EC", Offset = "0x1BB19EC", Length = "0x8")]
		[Token(Token = "0x60022DD")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB19F4", Offset = "0x1BB19F4", Length = "0x5C")]
		[Token(Token = "0x60022DE")]
		 set { } //Length: 92
	}

	[Address(RVA = "0x1BB1B84", Offset = "0x1BB1B84", Length = "0x7C")]
	[Token(Token = "0x60022E0")]
	public UxmlEnumeration() { }

	[Address(RVA = "0x1BB1A50", Offset = "0x1BB1A50", Length = "0x134")]
	[Token(Token = "0x60022DF")]
	public virtual bool Equals(UxmlTypeRestriction other) { }

	[Address(RVA = "0x1BB19EC", Offset = "0x1BB19EC", Length = "0x8")]
	[Token(Token = "0x60022DD")]
	public IEnumerable<String> get_values() { }

	[Address(RVA = "0x1BB19F4", Offset = "0x1BB19F4", Length = "0x5C")]
	[Token(Token = "0x60022DE")]
	public void set_values(IEnumerable<String> value) { }

}

