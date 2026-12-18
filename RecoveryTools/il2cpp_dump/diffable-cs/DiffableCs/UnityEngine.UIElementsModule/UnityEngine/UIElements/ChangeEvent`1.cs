namespace UnityEngine.UIElements;

[EventCategory(EventCategory::ChangeValue (9))]
[Token(Token = "0x20001C0")]
public class ChangeEvent : EventBase<ChangeEvent`1<T>>
{
	[CompilerGenerated]
	[Token(Token = "0x20001C1")]
	private sealed class <>c
	{
		[Token(Token = "0x4000815")]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		[Address(RVA = "0xF671A4", Offset = "0xF671A4", Length = "0xD8")]
		[Token(Token = "0x6000CCE")]
		private static <>c() { }

		[Address(RVA = "0xF6727C", Offset = "0xF6727C", Length = "0x8")]
		[Token(Token = "0x6000CCF")]
		public <>c() { }

		[Address(RVA = "0xF67284", Offset = "0xF67284", Length = "0x48")]
		[Token(Token = "0x6000CD0")]
		internal ChangeEvent<T> <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000813")]
	private T <previousValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000814")]
	private T <newValue>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000247")]
	public T newValue
	{
		[Address(RVA = "0xFA3F34", Offset = "0xFA3F34", Length = "0x40")]
		[CompilerGenerated]
		[Token(Token = "0x6000CC8")]
		 get { } //Length: 64
		[Address(RVA = "0xFA3F74", Offset = "0xFA3F74", Length = "0xB4")]
		[CompilerGenerated]
		[Token(Token = "0x6000CC9")]
		 set { } //Length: 180
	}

	[Token(Token = "0x17000246")]
	public T previousValue
	{
		[Address(RVA = "0xFA3E48", Offset = "0xFA3E48", Length = "0x3C")]
		[CompilerGenerated]
		[Token(Token = "0x6000CC6")]
		 get { } //Length: 60
		[Address(RVA = "0xFA3E84", Offset = "0xFA3E84", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000CC7")]
		 set { } //Length: 176
	}

	[Address(RVA = "0xFA3CCC", Offset = "0xFA3CCC", Length = "0x17C")]
	[Token(Token = "0x6000CC5")]
	private static ChangeEvent`1() { }

	[Address(RVA = "0xFA442C", Offset = "0xFA442C", Length = "0x74")]
	[Token(Token = "0x6000CCD")]
	public ChangeEvent`1() { }

	[Address(RVA = "0xFA3F34", Offset = "0xFA3F34", Length = "0x40")]
	[CompilerGenerated]
	[Token(Token = "0x6000CC8")]
	public T get_newValue() { }

	[Address(RVA = "0xFA3E48", Offset = "0xFA3E48", Length = "0x3C")]
	[CompilerGenerated]
	[Token(Token = "0x6000CC6")]
	public T get_previousValue() { }

	[Address(RVA = "0xFA41CC", Offset = "0xFA41CC", Length = "0x260")]
	[Token(Token = "0x6000CCC")]
	public static ChangeEvent<T> GetPooled(T previousValue, T newValue) { }

	[Address(RVA = "0xFA4028", Offset = "0xFA4028", Length = "0x44")]
	[Token(Token = "0x6000CCA")]
	protected virtual void Init() { }

	[Address(RVA = "0xFA406C", Offset = "0xFA406C", Length = "0x160")]
	[Token(Token = "0x6000CCB")]
	private void LocalInit() { }

	[Address(RVA = "0xFA3F74", Offset = "0xFA3F74", Length = "0xB4")]
	[CompilerGenerated]
	[Token(Token = "0x6000CC9")]
	protected void set_newValue(T value) { }

	[Address(RVA = "0xFA3E84", Offset = "0xFA3E84", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000CC7")]
	protected void set_previousValue(T value) { }

}

