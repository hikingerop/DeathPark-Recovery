namespace UnityEngine.UIElements;

[Token(Token = "0x20001EB")]
public class KeyDownEvent : KeyboardEventBase<KeyDownEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20001EC")]
	private sealed class <>c
	{
		[Token(Token = "0x4000877")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8A568", Offset = "0x1C8A568", Length = "0x5C")]
		[Token(Token = "0x6000DEE")]
		private static <>c() { }

		[Address(RVA = "0x1C8A5C4", Offset = "0x1C8A5C4", Length = "0x8")]
		[Token(Token = "0x6000DEF")]
		public <>c() { }

		[Address(RVA = "0x1C8A5CC", Offset = "0x1C8A5CC", Length = "0x50")]
		[Token(Token = "0x6000DF0")]
		internal KeyDownEvent <.cctor>b__0_0() { }

	}


	[Address(RVA = "0x1C89904", Offset = "0x1C89904", Length = "0xEC")]
	[Token(Token = "0x6000DE9")]
	private static KeyDownEvent() { }

	[Address(RVA = "0x1C8A520", Offset = "0x1C8A520", Length = "0x48")]
	[Token(Token = "0x6000DED")]
	public KeyDownEvent() { }

	[Address(RVA = "0x1C899F0", Offset = "0x1C899F0", Length = "0xC0")]
	[Token(Token = "0x6000DEA")]
	internal void GetEquivalentImguiEvent(Event outImguiEvent) { }

	[Address(RVA = "0x1C89AB0", Offset = "0x1C89AB0", Length = "0x100")]
	[Token(Token = "0x6000DEB")]
	protected private virtual void PostDispatch(IPanel panel) { }

	[Address(RVA = "0x1C89BB0", Offset = "0x1C89BB0", Length = "0x6DC")]
	[Token(Token = "0x6000DEC")]
	private void SendEquivalentNavigationEventIfAny(IPanel panel) { }

}

