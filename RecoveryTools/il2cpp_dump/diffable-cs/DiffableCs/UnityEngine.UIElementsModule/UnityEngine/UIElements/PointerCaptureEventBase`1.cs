namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Pointer (1))]
[Token(Token = "0x20001B6")]
public abstract class PointerCaptureEventBase : EventBase<T>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400080D")]
	private IEventHandler <relatedTarget>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400080E")]
	private int <pointerId>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000245")]
	public private override int pointerId
	{
		[Address(RVA = "0x102CEC0", Offset = "0x102CEC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CA7")]
		 get { } //Length: 8
		[Address(RVA = "0x102CEC8", Offset = "0x102CEC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CA8")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000244")]
	private IEventHandler relatedTarget
	{
		[Address(RVA = "0x102CEB8", Offset = "0x102CEB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CA6")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x102D098", Offset = "0x102D098", Length = "0x68")]
	[Token(Token = "0x6000CAC")]
	protected PointerCaptureEventBase`1() { }

	[Address(RVA = "0x102CEC0", Offset = "0x102CEC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CA7")]
	public override int get_pointerId() { }

	[Address(RVA = "0x102CF70", Offset = "0x102CF70", Length = "0x128")]
	[Token(Token = "0x6000CAB")]
	public static T GetPooled(IEventHandler target, IEventHandler relatedTarget, int pointerId) { }

	[Address(RVA = "0x102CED0", Offset = "0x102CED0", Length = "0x2C")]
	[Token(Token = "0x6000CA9")]
	protected virtual void Init() { }

	[Address(RVA = "0x102CEFC", Offset = "0x102CEFC", Length = "0x74")]
	[Token(Token = "0x6000CAA")]
	private void LocalInit() { }

	[Address(RVA = "0x102CEC8", Offset = "0x102CEC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CA8")]
	private void set_pointerId(int value) { }

	[Address(RVA = "0x102CEB8", Offset = "0x102CEB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CA6")]
	private void set_relatedTarget(IEventHandler value) { }

}

