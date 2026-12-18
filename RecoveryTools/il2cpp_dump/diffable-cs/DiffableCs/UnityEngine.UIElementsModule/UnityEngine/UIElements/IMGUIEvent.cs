namespace UnityEngine.UIElements;

[EventCategory(EventCategory::IMGUI (18))]
[Token(Token = "0x200024B")]
public class IMGUIEvent : EventBase<IMGUIEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x200024C")]
	private sealed class <>c
	{
		[Token(Token = "0x40008F7")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C93FCC", Offset = "0x1C93FCC", Length = "0x5C")]
		[Token(Token = "0x6000FEC")]
		private static <>c() { }

		[Address(RVA = "0x1C94028", Offset = "0x1C94028", Length = "0x8")]
		[Token(Token = "0x6000FED")]
		public <>c() { }

		[Address(RVA = "0x1C94030", Offset = "0x1C94030", Length = "0x50")]
		[Token(Token = "0x6000FEE")]
		internal IMGUIEvent <.cctor>b__0_0() { }

	}


	[Address(RVA = "0x1C93D78", Offset = "0x1C93D78", Length = "0xEC")]
	[Token(Token = "0x6000FE6")]
	private static IMGUIEvent() { }

	[Address(RVA = "0x1C93F4C", Offset = "0x1C93F4C", Length = "0x78")]
	[Token(Token = "0x6000FEA")]
	public IMGUIEvent() { }

	[Address(RVA = "0x1C93FC4", Offset = "0x1C93FC4", Length = "0x8")]
	[Token(Token = "0x6000FEB")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C93E64", Offset = "0x1C93E64", Length = "0x88")]
	[Token(Token = "0x6000FE7")]
	public static IMGUIEvent GetPooled(Event systemEvent) { }

	[Address(RVA = "0x1C93EEC", Offset = "0x1C93EEC", Length = "0x54")]
	[Token(Token = "0x6000FE8")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C93F40", Offset = "0x1C93F40", Length = "0xC")]
	[Token(Token = "0x6000FE9")]
	private void LocalInit() { }

}

