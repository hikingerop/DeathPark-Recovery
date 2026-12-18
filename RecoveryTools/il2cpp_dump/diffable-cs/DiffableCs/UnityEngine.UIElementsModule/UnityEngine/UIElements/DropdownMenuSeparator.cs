namespace UnityEngine.UIElements;

[Token(Token = "0x20001A9")]
public class DropdownMenuSeparator : DropdownMenuItem
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007E3")]
	private readonly string <subMenuPath>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700023B")]
	public string subMenuPath
	{
		[Address(RVA = "0x1C80538", Offset = "0x1C80538", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C7B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C80540", Offset = "0x1C80540", Length = "0x28")]
	[Token(Token = "0x6000C7C")]
	public DropdownMenuSeparator(string subMenuPath) { }

	[Address(RVA = "0x1C80538", Offset = "0x1C80538", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C7B")]
	public string get_subMenuPath() { }

}

