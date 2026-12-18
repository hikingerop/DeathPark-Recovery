namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Navigation (14))]
[Token(Token = "0x2000211")]
public abstract class NavigationEventBase : EventBase<T>, INavigationEvent
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400089A")]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400089B")]
	private NavigationDeviceType <deviceType>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700029A")]
	public override bool altKey
	{
		[Address(RVA = "0x1021760", Offset = "0x1021760", Length = "0xC")]
		[Token(Token = "0x6000EA9")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700029B")]
	internal NavigationDeviceType deviceType
	{
		[Address(RVA = "0x102176C", Offset = "0x102176C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EAA")]
		internal get { } //Length: 8
		[Address(RVA = "0x1021774", Offset = "0x1021774", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EAB")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000298")]
	public override EventModifiers modifiers
	{
		[Address(RVA = "0x1021744", Offset = "0x1021744", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EA6")]
		 get { } //Length: 8
		[Address(RVA = "0x102174C", Offset = "0x102174C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EA7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000299")]
	public override bool shiftKey
	{
		[Address(RVA = "0x1021754", Offset = "0x1021754", Length = "0xC")]
		[Token(Token = "0x6000EA8")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x102177C", Offset = "0x102177C", Length = "0x78")]
	[Token(Token = "0x6000EAC")]
	protected NavigationEventBase`1() { }

	[Address(RVA = "0x10219C8", Offset = "0x10219C8", Length = "0x8")]
	[Token(Token = "0x6000EB1")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1021760", Offset = "0x1021760", Length = "0xC")]
	[Token(Token = "0x6000EA9")]
	public override bool get_altKey() { }

	[Address(RVA = "0x102176C", Offset = "0x102176C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EAA")]
	internal NavigationDeviceType get_deviceType() { }

	[Address(RVA = "0x1021744", Offset = "0x1021744", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EA6")]
	public override EventModifiers get_modifiers() { }

	[Address(RVA = "0x1021754", Offset = "0x1021754", Length = "0xC")]
	[Token(Token = "0x6000EA8")]
	public override bool get_shiftKey() { }

	[Address(RVA = "0x1021844", Offset = "0x1021844", Length = "0xBC")]
	[Token(Token = "0x6000EAF")]
	public static T GetPooled(EventModifiers modifiers = 0) { }

	[Address(RVA = "0x1021900", Offset = "0x1021900", Length = "0xC8")]
	[Token(Token = "0x6000EB0")]
	internal static T GetPooled(NavigationDeviceType deviceType, EventModifiers modifiers = 0) { }

	[Address(RVA = "0x10217F4", Offset = "0x10217F4", Length = "0x34")]
	[Token(Token = "0x6000EAD")]
	protected virtual void Init() { }

	[Address(RVA = "0x1021828", Offset = "0x1021828", Length = "0x1C")]
	[Token(Token = "0x6000EAE")]
	private void LocalInit() { }

	[Address(RVA = "0x1021774", Offset = "0x1021774", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EAB")]
	private void set_deviceType(NavigationDeviceType value) { }

	[Address(RVA = "0x102174C", Offset = "0x102174C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EA7")]
	protected void set_modifiers(EventModifiers value) { }

}

