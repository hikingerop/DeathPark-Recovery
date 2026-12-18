namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000004")]
public sealed class ActionResult
{
	[Token(Token = "0x2000005")]
	internal enum Status
	{
		Success = 0,
		Failure = 1,
		Canceled = 2,
		NoChange = 3,
	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000006")]
	private Status <status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000007")]
	private string <notification>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000004")]
	public static ActionResult NoSelection
	{
		[Address(RVA = "0x17F0530", Offset = "0x17F0530", Length = "0x78")]
		[Token(Token = "0x600000C")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000002")]
	public private string notification
	{
		[Address(RVA = "0x17F03C0", Offset = "0x17F03C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000005")]
		 get { } //Length: 8
		[Address(RVA = "0x17F03C8", Offset = "0x17F03C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000006")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000001")]
	public private Status status
	{
		[Address(RVA = "0x17F03B0", Offset = "0x17F03B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000003")]
		 get { } //Length: 8
		[Address(RVA = "0x17F03B8", Offset = "0x17F03B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public static ActionResult Success
	{
		[Address(RVA = "0x17F04BC", Offset = "0x17F04BC", Length = "0x74")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000005")]
	public static ActionResult UserCanceled
	{
		[Address(RVA = "0x17F05A8", Offset = "0x17F05A8", Length = "0x78")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x17F03D0", Offset = "0x17F03D0", Length = "0x30")]
	[Token(Token = "0x6000007")]
	public ActionResult(Status status, string notification) { }

	[Address(RVA = "0x17F0424", Offset = "0x17F0424", Length = "0x98")]
	[Token(Token = "0x600000A")]
	public static bool FromBool(bool success) { }

	[Address(RVA = "0x17F0530", Offset = "0x17F0530", Length = "0x78")]
	[Token(Token = "0x600000C")]
	public static ActionResult get_NoSelection() { }

	[Address(RVA = "0x17F03C0", Offset = "0x17F03C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000005")]
	public string get_notification() { }

	[Address(RVA = "0x17F03B0", Offset = "0x17F03B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000003")]
	public Status get_status() { }

	[Address(RVA = "0x17F04BC", Offset = "0x17F04BC", Length = "0x74")]
	[Token(Token = "0x600000B")]
	public static ActionResult get_Success() { }

	[Address(RVA = "0x17F05A8", Offset = "0x17F05A8", Length = "0x78")]
	[Token(Token = "0x600000D")]
	public static ActionResult get_UserCanceled() { }

	[Address(RVA = "0x17F0400", Offset = "0x17F0400", Length = "0x14")]
	[Token(Token = "0x6000008")]
	public static bool op_Implicit(ActionResult res) { }

	[Address(RVA = "0x17F03C8", Offset = "0x17F03C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000006")]
	private void set_notification(string value) { }

	[Address(RVA = "0x17F03B8", Offset = "0x17F03B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000004")]
	private void set_status(Status value) { }

	[Address(RVA = "0x17F0414", Offset = "0x17F0414", Length = "0x10")]
	[Token(Token = "0x6000009")]
	public bool ToBool() { }

}

