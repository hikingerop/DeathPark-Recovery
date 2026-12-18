namespace UnityEngine.UIElements;

[Token(Token = "0x2000080")]
public class TreeViewExpansionChangedArgs
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002C7")]
	private int <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002C8")]
	private bool <isExpanded>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x40002C9")]
	private bool <isAppliedToAllChildren>k__BackingField; //Field offset: 0x15

	[Token(Token = "0x170000B8")]
	public int id
	{
		[Address(RVA = "0x1C1A1E4", Offset = "0x1C1A1E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004CA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000BA")]
	public bool isAppliedToAllChildren
	{
		[Address(RVA = "0x1C1A1F4", Offset = "0x1C1A1F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004CC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000B9")]
	public bool isExpanded
	{
		[Address(RVA = "0x1C1A1EC", Offset = "0x1C1A1EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004CB")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C1A1FC", Offset = "0x1C1A1FC", Length = "0x8")]
	[Token(Token = "0x60004CD")]
	public TreeViewExpansionChangedArgs() { }

	[Address(RVA = "0x1C1A1E4", Offset = "0x1C1A1E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004CA")]
	public void set_id(int value) { }

	[Address(RVA = "0x1C1A1F4", Offset = "0x1C1A1F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004CC")]
	public void set_isAppliedToAllChildren(bool value) { }

	[Address(RVA = "0x1C1A1EC", Offset = "0x1C1A1EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004CB")]
	public void set_isExpanded(bool value) { }

}

