namespace UnityEngine.UIElements;

[EventCategory(EventCategory::EnterLeave (4))]
[Token(Token = "0x2000203")]
public class MouseOverEvent : MouseEventBase<MouseOverEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x2000204")]
	private sealed class <>c
	{
		[Token(Token = "0x400088E")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8C298", Offset = "0x1C8C298", Length = "0x5C")]
		[Token(Token = "0x6000E76")]
		private static <>c() { }

		[Address(RVA = "0x1C8C2F4", Offset = "0x1C8C2F4", Length = "0x8")]
		[Token(Token = "0x6000E77")]
		public <>c() { }

		[Address(RVA = "0x1C8C2FC", Offset = "0x1C8C2FC", Length = "0x50")]
		[Token(Token = "0x6000E78")]
		internal MouseOverEvent <.cctor>b__0_0() { }

	}


	[Address(RVA = "0x1C8C0DC", Offset = "0x1C8C0DC", Length = "0xEC")]
	[Token(Token = "0x6000E72")]
	private static MouseOverEvent() { }

	[Address(RVA = "0x1C8C250", Offset = "0x1C8C250", Length = "0x48")]
	[Token(Token = "0x6000E75")]
	public MouseOverEvent() { }

	[Address(RVA = "0x1C8C1C8", Offset = "0x1C8C1C8", Length = "0x4")]
	[Token(Token = "0x6000E73")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C8C1CC", Offset = "0x1C8C1CC", Length = "0x84")]
	[Token(Token = "0x6000E74")]
	protected private virtual void PreDispatch(IPanel panel) { }

}

