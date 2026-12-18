namespace Unity.Properties;

[Token(Token = "0x2000020")]
public class ReflectedMemberProperty : Property<TContainer, TValue>
{
	[Token(Token = "0x2000023")]
	private sealed class GetClassValueAction : MulticastDelegate
	{

		[Address(RVA = "0xFF3248", Offset = "0xFF3248", Length = "0x104")]
		[Token(Token = "0x6000087")]
		public GetClassValueAction(object object, IntPtr method) { }

		[Address(RVA = "0xFF334C", Offset = "0xFF334C", Length = "0x14")]
		[Token(Token = "0x6000088")]
		public override TValue Invoke(TContainer container) { }

	}

	[Token(Token = "0x2000021")]
	private sealed class GetStructValueAction : MulticastDelegate
	{

		[Address(RVA = "0xFF3360", Offset = "0xFF3360", Length = "0xA0")]
		[Token(Token = "0x6000083")]
		public GetStructValueAction(object object, IntPtr method) { }

		[Address(RVA = "0xFF3400", Offset = "0xFF3400", Length = "0x14")]
		[Token(Token = "0x6000084")]
		public override TValue Invoke(ref TContainer container) { }

	}

	[Token(Token = "0x2000024")]
	private sealed class SetClassValueAction : MulticastDelegate
	{

		[Address(RVA = "0x104AE44", Offset = "0x104AE44", Length = "0x108")]
		[Token(Token = "0x6000089")]
		public SetClassValueAction(object object, IntPtr method) { }

		[Address(RVA = "0x104AF4C", Offset = "0x104AF4C", Length = "0x14")]
		[Token(Token = "0x600008A")]
		public override void Invoke(TContainer container, TValue value) { }

	}

	[Token(Token = "0x2000022")]
	private sealed class SetStructValueAction : MulticastDelegate
	{

		[Address(RVA = "0x104B8E0", Offset = "0x104B8E0", Length = "0xA4")]
		[Token(Token = "0x6000085")]
		public SetStructValueAction(object object, IntPtr method) { }

		[Address(RVA = "0x104B984", Offset = "0x104B984", Length = "0x14")]
		[Token(Token = "0x6000086")]
		public override void Invoke(ref TContainer container, TValue value) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003B")]
	private readonly IMemberInfo m_Info; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003C")]
	private readonly bool m_IsStructContainerType; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003D")]
	private GetStructValueAction<TContainer, TValue> m_GetStructValueAction; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003E")]
	private SetStructValueAction<TContainer, TValue> m_SetStructValueAction; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003F")]
	private GetClassValueAction<TContainer, TValue> m_GetClassValueAction; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000040")]
	private SetClassValueAction<TContainer, TValue> m_SetClassValueAction; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000041")]
	private readonly string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000042")]
	private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700001F")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x10448B8", Offset = "0x10448B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public virtual string Name
	{
		[Address(RVA = "0x10448B0", Offset = "0x10448B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10448C0", Offset = "0x10448C0", Length = "0x610")]
	[Token(Token = "0x6000080")]
	internal ReflectedMemberProperty`2(IMemberInfo info, string name) { }

	[Address(RVA = "0x10448B8", Offset = "0x10448B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007F")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x10448B0", Offset = "0x10448B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007E")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1044ED0", Offset = "0x1044ED0", Length = "0x3D8")]
	[Token(Token = "0x6000081")]
	public virtual TValue GetValue(ref TContainer container) { }

	[Address(RVA = "0x10452A8", Offset = "0x10452A8", Length = "0x464")]
	[Token(Token = "0x6000082")]
	public virtual void SetValue(ref TContainer container, TValue value) { }

}

