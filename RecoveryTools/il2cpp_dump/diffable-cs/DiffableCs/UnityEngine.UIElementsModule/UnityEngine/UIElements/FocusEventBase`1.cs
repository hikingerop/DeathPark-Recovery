namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Focus (11))]
[Token(Token = "0x20001DC")]
public abstract class FocusEventBase : EventBase<T>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000867")]
	private Focusable <relatedTarget>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000868")]
	private FocusChangeDirection <direction>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000869")]
	private FocusController <focusController>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400086A")]
	private bool <IsFocusDelegated>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000267")]
	public private override FocusChangeDirection direction
	{
		[Address(RVA = "0xFEEF54", Offset = "0xFEEF54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D9D")]
		 get { } //Length: 8
		[Address(RVA = "0xFEEF5C", Offset = "0xFEEF5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D9E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000268")]
	protected private FocusController focusController
	{
		[Address(RVA = "0xFEEF64", Offset = "0xFEEF64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D9F")]
		 get { } //Length: 8
		[Address(RVA = "0xFEEF6C", Offset = "0xFEEF6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DA0")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000269")]
	internal bool IsFocusDelegated
	{
		[Address(RVA = "0xFEEF74", Offset = "0xFEEF74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DA1")]
		internal get { } //Length: 8
		[Address(RVA = "0xFEEF7C", Offset = "0xFEEF7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DA2")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000266")]
	public private override Focusable relatedTarget
	{
		[Address(RVA = "0xFEEF44", Offset = "0xFEEF44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D9B")]
		 get { } //Length: 8
		[Address(RVA = "0xFEEF4C", Offset = "0xFEEF4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D9C")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xFEF1B4", Offset = "0xFEF1B4", Length = "0x68")]
	[Token(Token = "0x6000DA6")]
	protected FocusEventBase`1() { }

	[Address(RVA = "0xFEEF54", Offset = "0xFEEF54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D9D")]
	public override FocusChangeDirection get_direction() { }

	[Address(RVA = "0xFEEF64", Offset = "0xFEEF64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D9F")]
	protected FocusController get_focusController() { }

	[Address(RVA = "0xFEEF74", Offset = "0xFEEF74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DA1")]
	internal bool get_IsFocusDelegated() { }

	[Address(RVA = "0xFEEF44", Offset = "0xFEEF44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D9B")]
	public override Focusable get_relatedTarget() { }

	[Address(RVA = "0xFEF048", Offset = "0xFEF048", Length = "0x16C")]
	[Token(Token = "0x6000DA5")]
	public static T GetPooled(IEventHandler target, Focusable relatedTarget, FocusChangeDirection direction, FocusController focusController, bool bIsFocusDelegated = false) { }

	[Address(RVA = "0xFEEF84", Offset = "0xFEEF84", Length = "0x20")]
	[Token(Token = "0x6000DA3")]
	protected virtual void Init() { }

	[Address(RVA = "0xFEEFA4", Offset = "0xFEEFA4", Length = "0xA4")]
	[Token(Token = "0x6000DA4")]
	private void LocalInit() { }

	[Address(RVA = "0xFEEF5C", Offset = "0xFEEF5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D9E")]
	private void set_direction(FocusChangeDirection value) { }

	[Address(RVA = "0xFEEF6C", Offset = "0xFEEF6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DA0")]
	private void set_focusController(FocusController value) { }

	[Address(RVA = "0xFEEF7C", Offset = "0xFEEF7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DA2")]
	private void set_IsFocusDelegated(bool value) { }

	[Address(RVA = "0xFEEF4C", Offset = "0xFEEF4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D9C")]
	private void set_relatedTarget(Focusable value) { }

}

