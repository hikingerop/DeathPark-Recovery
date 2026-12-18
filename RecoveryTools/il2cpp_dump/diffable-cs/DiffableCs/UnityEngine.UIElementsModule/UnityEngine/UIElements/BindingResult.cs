namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x2000020")]
public struct BindingResult
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000043")]
	private readonly BindingStatus <status>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000044")]
	private readonly string <message>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000022")]
	public string message
	{
		[Address(RVA = "0x1B229FC", Offset = "0x1B229FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	public BindingStatus status
	{
		[Address(RVA = "0x1B229F4", Offset = "0x1B229F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B22A04", Offset = "0x1B22A04", Length = "0xC")]
	[Token(Token = "0x600008F")]
	public BindingResult(BindingStatus status, string message = null) { }

	[Address(RVA = "0x1B229FC", Offset = "0x1B229FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008E")]
	public string get_message() { }

	[Address(RVA = "0x1B229F4", Offset = "0x1B229F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008D")]
	public BindingStatus get_status() { }

}

