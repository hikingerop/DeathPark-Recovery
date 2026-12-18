namespace UnityEngine.UIElements;

[Token(Token = "0x2000273")]
public class KeyboardNavigationManipulator : Manipulator
{
	[CompilerGenerated]
	[Token(Token = "0x2000274")]
	private struct <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009B3")]
		public KeyDownEvent evt; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009B2")]
	private readonly Action<KeyboardNavigationOperation, EventBase> m_Action; //Field offset: 0x18

	[Address(RVA = "0x1CA1B90", Offset = "0x1CA1B90", Length = "0x28")]
	[Token(Token = "0x6001122")]
	public KeyboardNavigationManipulator(Action<KeyboardNavigationOperation, EventBase> action) { }

	[Address(RVA = "0x1CA2028", Offset = "0x1CA2028", Length = "0xE0")]
	[CompilerGenerated]
	[Token(Token = "0x600112A")]
	internal static KeyboardNavigationOperation <OnKeyDown>g__GetOperation|4_0(ref <>c__DisplayClass4_0 unnamed_param_0) { }

	[Address(RVA = "0x1CA2108", Offset = "0x1CA2108", Length = "0x2C")]
	[Token(Token = "0x6001129")]
	private void Invoke(KeyboardNavigationOperation operation, EventBase evt) { }

	[Address(RVA = "0x1CA1FD0", Offset = "0x1CA1FD0", Length = "0x58")]
	[Token(Token = "0x6001125")]
	internal void OnKeyDown(KeyDownEvent evt) { }

	[Address(RVA = "0x1CA2134", Offset = "0x1CA2134", Length = "0x34")]
	[Token(Token = "0x6001126")]
	private void OnNavigationCancel(NavigationCancelEvent evt) { }

	[Address(RVA = "0x1CA219C", Offset = "0x1CA219C", Length = "0x98")]
	[Token(Token = "0x6001128")]
	private void OnNavigationMove(NavigationMoveEvent evt) { }

	[Address(RVA = "0x1CA2168", Offset = "0x1CA2168", Length = "0x34")]
	[Token(Token = "0x6001127")]
	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	[Address(RVA = "0x1CA1BC0", Offset = "0x1CA1BC0", Length = "0x204")]
	[Token(Token = "0x6001123")]
	protected virtual void RegisterCallbacksOnTarget() { }

	[Address(RVA = "0x1CA1DCC", Offset = "0x1CA1DCC", Length = "0x204")]
	[Token(Token = "0x6001124")]
	protected virtual void UnregisterCallbacksFromTarget() { }

}

