namespace UnityEngine.UIElements;

[EventCategory(EventCategory::PointerDown (3))]
[Token(Token = "0x20001F5")]
public class MouseDownEvent : MouseEventBase<MouseDownEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20001F6")]
	private sealed class <>c
	{
		[Token(Token = "0x4000886")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8AE70", Offset = "0x1C8AE70", Length = "0x5C")]
		[Token(Token = "0x6000E3A")]
		private static <>c() { }

		[Address(RVA = "0x1C8AECC", Offset = "0x1C8AECC", Length = "0x8")]
		[Token(Token = "0x6000E3B")]
		public <>c() { }

		[Address(RVA = "0x1C8AED4", Offset = "0x1C8AED4", Length = "0x50")]
		[Token(Token = "0x6000E3C")]
		internal MouseDownEvent <.cctor>b__0_0() { }

	}


	[Address(RVA = "0x1C8ABE0", Offset = "0x1C8ABE0", Length = "0xEC")]
	[Token(Token = "0x6000E33")]
	private static MouseDownEvent() { }

	[Address(RVA = "0x1C8AD2C", Offset = "0x1C8AD2C", Length = "0x54")]
	[Token(Token = "0x6000E36")]
	public MouseDownEvent() { }

	[Address(RVA = "0x1C8ADC8", Offset = "0x1C8ADC8", Length = "0x54")]
	[Token(Token = "0x6000E38")]
	internal static MouseDownEvent GetPooled(PointerDownEvent pointerEvent) { }

	[Address(RVA = "0x1C8AE1C", Offset = "0x1C8AE1C", Length = "0x54")]
	[Token(Token = "0x6000E39")]
	internal static MouseDownEvent GetPooled(PointerMoveEvent pointerEvent) { }

	[Address(RVA = "0x1C8ACCC", Offset = "0x1C8ACCC", Length = "0x54")]
	[Token(Token = "0x6000E34")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C8AD20", Offset = "0x1C8AD20", Length = "0xC")]
	[Token(Token = "0x6000E35")]
	private void LocalInit() { }

	[Address(RVA = "0x1C8AD80", Offset = "0x1C8AD80", Length = "0x48")]
	[Token(Token = "0x6000E37")]
	private static MouseDownEvent MakeFromPointerEvent(IPointerEvent pointerEvent) { }

}

