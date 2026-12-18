namespace UnityEngine.UIElements;

[Token(Token = "0x20004E3")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class PropertyChangedEvent : EventBase<PropertyChangedEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20004E4")]
	private sealed class <>c
	{
		[Token(Token = "0x400100B")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1BBAEF8", Offset = "0x1BBAEF8", Length = "0x5C")]
		[Token(Token = "0x6002391")]
		private static <>c() { }

		[Address(RVA = "0x1BBAF54", Offset = "0x1BBAF54", Length = "0x8")]
		[Token(Token = "0x6002392")]
		public <>c() { }

		[Address(RVA = "0x1BBAF5C", Offset = "0x1BBAF5C", Length = "0x50")]
		[Token(Token = "0x6002393")]
		internal PropertyChangedEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400100A")]
	private BindingId <property>k__BackingField; //Field offset: 0x68

	[Token(Token = "0x1700095C")]
	public BindingId property
	{
		[Address(RVA = "0x1BBADC4", Offset = "0x1BBADC4", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x600238D")]
		 get { } //Length: 16
		[Address(RVA = "0x1BBADD4", Offset = "0x1BBADD4", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600238E")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1BBACD8", Offset = "0x1BBACD8", Length = "0xEC")]
	[Token(Token = "0x600238C")]
	private static PropertyChangedEvent() { }

	[Address(RVA = "0x1BBADE0", Offset = "0x1BBADE0", Length = "0x8C")]
	[Token(Token = "0x600238F")]
	public PropertyChangedEvent() { }

	[Address(RVA = "0x1BBADC4", Offset = "0x1BBADC4", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x600238D")]
	public BindingId get_property() { }

	[Address(RVA = "0x1BBAE6C", Offset = "0x1BBAE6C", Length = "0x8C")]
	[Token(Token = "0x6002390")]
	public static PropertyChangedEvent GetPooled(in BindingId property) { }

	[Address(RVA = "0x1BBADD4", Offset = "0x1BBADD4", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600238E")]
	public void set_property(BindingId value) { }

}

