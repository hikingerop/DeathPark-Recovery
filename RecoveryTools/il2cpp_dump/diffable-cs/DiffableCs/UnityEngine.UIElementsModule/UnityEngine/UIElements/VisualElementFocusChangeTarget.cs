namespace UnityEngine.UIElements;

[Token(Token = "0x20004EF")]
internal class VisualElementFocusChangeTarget : FocusChangeDirection
{
	[CompilerGenerated]
	[Token(Token = "0x20004F0")]
	private sealed class <>c
	{
		[Token(Token = "0x4001037")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1BBBD90", Offset = "0x1BBBD90", Length = "0x5C")]
		[Token(Token = "0x60023A8")]
		private static <>c() { }

		[Address(RVA = "0x1BBBDEC", Offset = "0x1BBBDEC", Length = "0x8")]
		[Token(Token = "0x60023A9")]
		public <>c() { }

		[Address(RVA = "0x1BBBDF4", Offset = "0x1BBBDF4", Length = "0x50")]
		[Token(Token = "0x60023AA")]
		internal VisualElementFocusChangeTarget <.cctor>b__9_0() { }

	}

	[Token(Token = "0x4001035")]
	private static readonly ObjectPool<VisualElementFocusChangeTarget> Pool; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001036")]
	private Focusable <target>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000960")]
	public private Focusable target
	{
		[Address(RVA = "0x1BBBC70", Offset = "0x1BBBC70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60023A5")]
		 get { } //Length: 8
		[Address(RVA = "0x1BBBC78", Offset = "0x1BBBC78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60023A6")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BBBC80", Offset = "0x1BBBC80", Length = "0x110")]
	[Token(Token = "0x60023A7")]
	private static VisualElementFocusChangeTarget() { }

	[Address(RVA = "0x1BBBBD0", Offset = "0x1BBBBD0", Length = "0xA0")]
	[Token(Token = "0x60023A4")]
	public VisualElementFocusChangeTarget() { }

	[Address(RVA = "0x1BBBB94", Offset = "0x1BBBB94", Length = "0x3C")]
	[Token(Token = "0x60023A3")]
	internal virtual void ApplyTo(FocusController focusController, Focusable f) { }

	[Address(RVA = "0x1BBBB10", Offset = "0x1BBBB10", Length = "0x84")]
	[Token(Token = "0x60023A2")]
	protected virtual void Dispose() { }

	[Address(RVA = "0x1BBBC70", Offset = "0x1BBBC70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60023A5")]
	public Focusable get_target() { }

	[Address(RVA = "0x1BBBA78", Offset = "0x1BBBA78", Length = "0x98")]
	[Token(Token = "0x60023A1")]
	public static VisualElementFocusChangeTarget GetPooled(Focusable target) { }

	[Address(RVA = "0x1BBBC78", Offset = "0x1BBBC78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60023A6")]
	private void set_target(Focusable value) { }

}

