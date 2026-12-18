namespace UnityEngine.UIElements;

[Token(Token = "0x20001AA")]
public class DropdownMenuAction : DropdownMenuItem
{
	[Flags]
	[Token(Token = "0x20001AB")]
	internal enum Status
	{
		None = 0,
		Normal = 1,
		Disabled = 2,
		Checked = 4,
		Hidden = 8,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007E4")]
	private readonly string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007E5")]
	private Status <status>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007E6")]
	private DropdownMenuEventInfo <eventInfo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007E7")]
	private object <userData>k__BackingField; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007E8")]
	private readonly Action<DropdownMenuAction> actionCallback; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007E9")]
	private readonly Func<DropdownMenuAction, Status> actionStatusCallback; //Field offset: 0x38

	[Token(Token = "0x1700023E")]
	private DropdownMenuEventInfo eventInfo
	{
		[Address(RVA = "0x1C80578", Offset = "0x1C80578", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C7F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700023C")]
	public string name
	{
		[Address(RVA = "0x1C80568", Offset = "0x1C80568", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C7D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023D")]
	private Status status
	{
		[Address(RVA = "0x1C80570", Offset = "0x1C80570", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C7E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700023F")]
	private object userData
	{
		[Address(RVA = "0x1C80580", Offset = "0x1C80580", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C80")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C80598", Offset = "0x1C80598", Length = "0x44")]
	[Token(Token = "0x6000C83")]
	public DropdownMenuAction(string actionName, Action<DropdownMenuAction> actionCallback, Func<DropdownMenuAction, Status> actionStatusCallback, object userData = null) { }

	[Address(RVA = "0x1C80590", Offset = "0x1C80590", Length = "0x8")]
	[Token(Token = "0x6000C82")]
	public static Status AlwaysDisabled(DropdownMenuAction a) { }

	[Address(RVA = "0x1C80588", Offset = "0x1C80588", Length = "0x8")]
	[Token(Token = "0x6000C81")]
	public static Status AlwaysEnabled(DropdownMenuAction a) { }

	[Address(RVA = "0x1C80568", Offset = "0x1C80568", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C7D")]
	public string get_name() { }

	[Address(RVA = "0x1C80578", Offset = "0x1C80578", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C7F")]
	private void set_eventInfo(DropdownMenuEventInfo value) { }

	[Address(RVA = "0x1C80570", Offset = "0x1C80570", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C7E")]
	private void set_status(Status value) { }

	[Address(RVA = "0x1C80580", Offset = "0x1C80580", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C80")]
	private void set_userData(object value) { }

	[Address(RVA = "0x1C805DC", Offset = "0x1C805DC", Length = "0x4C")]
	[Token(Token = "0x6000C84")]
	public void UpdateActionStatus(DropdownMenuEventInfo eventInfo) { }

}

