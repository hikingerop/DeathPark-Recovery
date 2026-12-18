namespace UnityEngine.UIElements;

[EventCategory(EventCategory::StyleTransition (13))]
[Token(Token = "0x2000242")]
public abstract class TransitionEventBase : EventBase<T>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008F1")]
	private readonly StylePropertyNameCollection <stylePropertyNames>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008F2")]
	private double <elapsedTime>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170002E7")]
	protected double elapsedTime
	{
		[Address(RVA = "0x107471C", Offset = "0x107471C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FCD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002E6")]
	public override StylePropertyNameCollection stylePropertyNames
	{
		[Address(RVA = "0x1074714", Offset = "0x1074714", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FCC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1074724", Offset = "0x1074724", Length = "0xD4")]
	[Token(Token = "0x6000FCE")]
	protected TransitionEventBase`1() { }

	[Address(RVA = "0x1074714", Offset = "0x1074714", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000FCC")]
	public override StylePropertyNameCollection get_stylePropertyNames() { }

	[Address(RVA = "0x10748CC", Offset = "0x10748CC", Length = "0x110")]
	[Token(Token = "0x6000FD1")]
	public static T GetPooled(StylePropertyName stylePropertyName, double elapsedTime) { }

	[Address(RVA = "0x10747F8", Offset = "0x10747F8", Length = "0x2C")]
	[Token(Token = "0x6000FCF")]
	protected virtual void Init() { }

	[Address(RVA = "0x1074824", Offset = "0x1074824", Length = "0xA8")]
	[Token(Token = "0x6000FD0")]
	private void LocalInit() { }

	[Address(RVA = "0x107471C", Offset = "0x107471C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000FCD")]
	protected void set_elapsedTime(double value) { }

}

