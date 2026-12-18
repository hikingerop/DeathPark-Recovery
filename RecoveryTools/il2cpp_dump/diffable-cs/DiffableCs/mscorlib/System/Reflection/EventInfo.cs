namespace System.Reflection;

[Token(Token = "0x20004B1")]
public abstract class EventInfo : MemberInfo
{
	[Token(Token = "0x20004B2")]
	private sealed class AddEventAdapter : MulticastDelegate
	{

		[Address(RVA = "0x11E40B0", Offset = "0x11E40B0", Length = "0x104")]
		[Token(Token = "0x600215D")]
		public AddEventAdapter(object object, IntPtr method) { }

		[Address(RVA = "0x11E41B4", Offset = "0x11E41B4", Length = "0x14")]
		[Token(Token = "0x600215E")]
		public override void Invoke(object _this, Delegate dele) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400127D")]
	private AddEventAdapter cached_add_event; //Field offset: 0x10

	[Token(Token = "0x1700041C")]
	public override Type EventHandlerType
	{
		[Address(RVA = "0x11E3B84", Offset = "0x11E3B84", Length = "0x11C")]
		[Token(Token = "0x6002154")]
		 get { } //Length: 284
	}

	[Token(Token = "0x1700041B")]
	public virtual MemberTypes MemberType
	{
		[Address(RVA = "0x11E3B68", Offset = "0x11E3B68", Length = "0x8")]
		[Token(Token = "0x600214F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11E3B58", Offset = "0x11E3B58", Length = "0x8")]
	[Token(Token = "0x600214E")]
	protected EventInfo() { }

	[Address(RVA = "0x11E3E70", Offset = "0x11E3E70", Length = "0x174")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x600215A")]
	public override void AddEventHandler(object target, Delegate handler) { }

	[Address(RVA = "0x11E3DE8", Offset = "0x11E3DE8", Length = "0x8")]
	[Token(Token = "0x6002156")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11E3B84", Offset = "0x11E3B84", Length = "0x11C")]
	[Token(Token = "0x6002154")]
	public override Type get_EventHandlerType() { }

	[Address(RVA = "0x11E3B68", Offset = "0x11E3B68", Length = "0x8")]
	[Token(Token = "0x600214F")]
	public virtual MemberTypes get_MemberType() { }

	[Address(RVA = "0x11E3B70", Offset = "0x11E3B70", Length = "0x14")]
	[Token(Token = "0x6002150")]
	public override MethodInfo GetAddMethod() { }

	[Token(Token = "0x6002151")]
	public abstract MethodInfo GetAddMethod(bool nonPublic) { }

	[Address(RVA = "0x11E4030", Offset = "0x11E4030", Length = "0x80")]
	[Token(Token = "0x600215C")]
	internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle, RuntimeTypeHandle reflectedType) { }

	[Address(RVA = "0x11E3DF8", Offset = "0x11E3DF8", Length = "0x8")]
	[Token(Token = "0x6002157")]
	public virtual int GetHashCode() { }

	[Token(Token = "0x6002153")]
	public abstract MethodInfo GetRaiseMethod(bool nonPublic) { }

	[Token(Token = "0x6002152")]
	public abstract MethodInfo GetRemoveMethod(bool nonPublic) { }

	[Address(RVA = "0x11E402C", Offset = "0x11E402C", Length = "0x4")]
	[Token(Token = "0x600215B")]
	private static EventInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle) { }

	[Address(RVA = "0x11E3E08", Offset = "0x11E3E08", Length = "0x2C")]
	[Token(Token = "0x6002158")]
	public static bool op_Equality(EventInfo left, EventInfo right) { }

	[Address(RVA = "0x11E3E34", Offset = "0x11E3E34", Length = "0x3C")]
	[Token(Token = "0x6002159")]
	public static bool op_Inequality(EventInfo left, EventInfo right) { }

	[Address(RVA = "0x11E3CA0", Offset = "0x11E3CA0", Length = "0x128")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x6002155")]
	public override void RemoveEventHandler(object target, Delegate handler) { }

}

