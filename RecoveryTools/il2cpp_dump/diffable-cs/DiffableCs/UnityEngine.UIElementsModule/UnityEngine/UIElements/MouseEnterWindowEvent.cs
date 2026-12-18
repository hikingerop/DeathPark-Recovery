namespace UnityEngine.UIElements;

[EventCategory(EventCategory::EnterLeaveWindow (5))]
[Token(Token = "0x2000207")]
public class MouseEnterWindowEvent : MouseEventBase<MouseEnterWindowEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x2000208")]
	private sealed class <>c
	{
		[Token(Token = "0x4000890")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8C938", Offset = "0x1C8C938", Length = "0x5C")]
		[Token(Token = "0x6000E86")]
		private static <>c() { }

		[Address(RVA = "0x1C8C994", Offset = "0x1C8C994", Length = "0x8")]
		[Token(Token = "0x6000E87")]
		public <>c() { }

		[Address(RVA = "0x1C8C99C", Offset = "0x1C8C99C", Length = "0x50")]
		[Token(Token = "0x6000E88")]
		internal MouseEnterWindowEvent <.cctor>b__0_0() { }

	}


	[Address(RVA = "0x1C8C5BC", Offset = "0x1C8C5BC", Length = "0xEC")]
	[Token(Token = "0x6000E80")]
	private static MouseEnterWindowEvent() { }

	[Address(RVA = "0x1C8C708", Offset = "0x1C8C708", Length = "0x54")]
	[Token(Token = "0x6000E83")]
	public MouseEnterWindowEvent() { }

	[Address(RVA = "0x1C8C8B8", Offset = "0x1C8C8B8", Length = "0x80")]
	[Token(Token = "0x6000E85")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C8C6A8", Offset = "0x1C8C6A8", Length = "0x54")]
	[Token(Token = "0x6000E81")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C8C6FC", Offset = "0x1C8C6FC", Length = "0xC")]
	[Token(Token = "0x6000E82")]
	private void LocalInit() { }

	[Address(RVA = "0x1C8C75C", Offset = "0x1C8C75C", Length = "0x15C")]
	[Token(Token = "0x6000E84")]
	protected private virtual void PostDispatch(IPanel panel) { }

}

