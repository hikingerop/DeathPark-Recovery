namespace UnityEngine.UIElements;

[EventCategory(EventCategory::EnterLeave (4))]
[Token(Token = "0x2000205")]
public class MouseOutEvent : MouseEventBase<MouseOutEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x2000206")]
	private sealed class <>c
	{
		[Token(Token = "0x400088F")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8C508", Offset = "0x1C8C508", Length = "0x5C")]
		[Token(Token = "0x6000E7D")]
		private static <>c() { }

		[Address(RVA = "0x1C8C564", Offset = "0x1C8C564", Length = "0x8")]
		[Token(Token = "0x6000E7E")]
		public <>c() { }

		[Address(RVA = "0x1C8C56C", Offset = "0x1C8C56C", Length = "0x50")]
		[Token(Token = "0x6000E7F")]
		internal MouseOutEvent <.cctor>b__0_0() { }

	}


	[Address(RVA = "0x1C8C34C", Offset = "0x1C8C34C", Length = "0xEC")]
	[Token(Token = "0x6000E79")]
	private static MouseOutEvent() { }

	[Address(RVA = "0x1C8C4C0", Offset = "0x1C8C4C0", Length = "0x48")]
	[Token(Token = "0x6000E7C")]
	public MouseOutEvent() { }

	[Address(RVA = "0x1C8C438", Offset = "0x1C8C438", Length = "0x4")]
	[Token(Token = "0x6000E7A")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C8C43C", Offset = "0x1C8C43C", Length = "0x84")]
	[Token(Token = "0x6000E7B")]
	protected private virtual void PreDispatch(IPanel panel) { }

}

