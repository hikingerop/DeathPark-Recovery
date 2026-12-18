namespace UnityEngine.UIElements;

[EventCategory(EventCategory::EnterLeaveWindow (5))]
[Token(Token = "0x2000209")]
public class MouseLeaveWindowEvent : MouseEventBase<MouseLeaveWindowEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x200020A")]
	private sealed class <>c
	{
		[Token(Token = "0x4000891")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8CF1C", Offset = "0x1C8CF1C", Length = "0x5C")]
		[Token(Token = "0x6000E90")]
		private static <>c() { }

		[Address(RVA = "0x1C8CF78", Offset = "0x1C8CF78", Length = "0x8")]
		[Token(Token = "0x6000E91")]
		public <>c() { }

		[Address(RVA = "0x1C8CF80", Offset = "0x1C8CF80", Length = "0x50")]
		[Token(Token = "0x6000E92")]
		internal MouseLeaveWindowEvent <.cctor>b__0_0() { }

	}


	[Address(RVA = "0x1C8C9EC", Offset = "0x1C8C9EC", Length = "0xEC")]
	[Token(Token = "0x6000E89")]
	private static MouseLeaveWindowEvent() { }

	[Address(RVA = "0x1C8CB38", Offset = "0x1C8CB38", Length = "0x54")]
	[Token(Token = "0x6000E8C")]
	public MouseLeaveWindowEvent() { }

	[Address(RVA = "0x1C8CEA0", Offset = "0x1C8CEA0", Length = "0x7C")]
	[Token(Token = "0x6000E8F")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C8CB8C", Offset = "0x1C8CB8C", Length = "0xB4")]
	[Token(Token = "0x6000E8D")]
	public static MouseLeaveWindowEvent GetPooled(Event systemEvent) { }

	[Address(RVA = "0x1C8CAD8", Offset = "0x1C8CAD8", Length = "0x54")]
	[Token(Token = "0x6000E8A")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C8CB2C", Offset = "0x1C8CB2C", Length = "0xC")]
	[Token(Token = "0x6000E8B")]
	private void LocalInit() { }

	[Address(RVA = "0x1C8CCBC", Offset = "0x1C8CCBC", Length = "0x1E4")]
	[Token(Token = "0x6000E8E")]
	protected private virtual void PostDispatch(IPanel panel) { }

}

