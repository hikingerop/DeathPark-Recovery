namespace UnityEngine.UIElements;

[Token(Token = "0x20001AC")]
public class DropdownMenu
{
	[CompilerGenerated]
	[Token(Token = "0x20001AD")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007F2")]
		public Status status; //Field offset: 0x10

		[Address(RVA = "0x1C80844", Offset = "0x1C80844", Length = "0x8")]
		[Token(Token = "0x6000C8D")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x1C80F7C", Offset = "0x1C80F7C", Length = "0x8")]
		[Token(Token = "0x6000C8E")]
		internal Status <AppendAction>b__0(DropdownMenuAction e) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001AE")]
	private sealed class <>c__DisplayClass13_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007F3")]
		public string subMenuPath; //Field offset: 0x10

		[Address(RVA = "0x1C80A9C", Offset = "0x1C80A9C", Length = "0x8")]
		[Token(Token = "0x6000C8F")]
		public <>c__DisplayClass13_0() { }

		[Address(RVA = "0x1C80F84", Offset = "0x1C80F84", Length = "0x98")]
		[Token(Token = "0x6000C90")]
		internal bool <AppendSeparator>b__0(DropdownMenuItem item) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007F0")]
	private List<DropdownMenuItem> m_MenuItems; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007F1")]
	private DropdownMenuEventInfo m_DropdownMenuEventInfo; //Field offset: 0x18

	[Token(Token = "0x17000240")]
	internal int Count
	{
		[Address(RVA = "0x1C80628", Offset = "0x1C80628", Length = "0x48")]
		[Token(Token = "0x6000C85")]
		internal get { } //Length: 72
	}

	[Address(RVA = "0x1C80F00", Offset = "0x1C80F00", Length = "0x7C")]
	[Token(Token = "0x6000C8C")]
	public DropdownMenu() { }

	[Address(RVA = "0x1C80678", Offset = "0x1C80678", Length = "0xA8")]
	[Token(Token = "0x6000C87")]
	public void AppendAction(string actionName, Action<DropdownMenuAction> action, Func<DropdownMenuAction, Status> actionStatusCallback, object userData = null) { }

	[Address(RVA = "0x1C80720", Offset = "0x1C80720", Length = "0x124")]
	[Token(Token = "0x6000C88")]
	public void AppendAction(string actionName, Action<DropdownMenuAction> action, Status status = 1) { }

	[Address(RVA = "0x1C8084C", Offset = "0x1C8084C", Length = "0x250")]
	[Token(Token = "0x6000C89")]
	public void AppendSeparator(string subMenuPath = null) { }

	[Address(RVA = "0x1C80628", Offset = "0x1C80628", Length = "0x48")]
	[Token(Token = "0x6000C85")]
	internal int get_Count() { }

	[Address(RVA = "0x1C80AA4", Offset = "0x1C80AA4", Length = "0x128")]
	[Token(Token = "0x6000C8A")]
	public void InsertSeparator(string subMenuPath, int atIndex) { }

	[Address(RVA = "0x1C80670", Offset = "0x1C80670", Length = "0x8")]
	[Token(Token = "0x6000C86")]
	public List<DropdownMenuItem> MenuItems() { }

	[Address(RVA = "0x1C80BCC", Offset = "0x1C80BCC", Length = "0x334")]
	[Token(Token = "0x6000C8B")]
	public void PrepareForDisplay(EventBase e) { }

}

