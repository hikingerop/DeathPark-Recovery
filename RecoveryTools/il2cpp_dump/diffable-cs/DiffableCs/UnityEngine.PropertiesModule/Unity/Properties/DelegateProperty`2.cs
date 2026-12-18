namespace Unity.Properties;

[Token(Token = "0x2000012")]
public class DelegateProperty : Property<TContainer, TValue>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000020")]
	private readonly PropertyGetter<TContainer, TValue> m_Getter; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000021")]
	private readonly PropertySetter<TContainer, TValue> m_Setter; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000022")]
	private readonly string <Name>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000004")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0xFBC89C", Offset = "0xFBC89C", Length = "0x10")]
		[Token(Token = "0x6000028")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000003")]
	public virtual string Name
	{
		[Address(RVA = "0xFBC894", Offset = "0xFBC894", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000027")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xFBC8AC", Offset = "0xFBC8AC", Length = "0x88")]
	[Token(Token = "0x6000029")]
	public DelegateProperty`2(string name, PropertyGetter<TContainer, TValue> getter, PropertySetter<TContainer, TValue> setter = null) { }

	[Address(RVA = "0xFBC89C", Offset = "0xFBC89C", Length = "0x10")]
	[Token(Token = "0x6000028")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0xFBC894", Offset = "0xFBC894", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000027")]
	public virtual string get_Name() { }

	[Address(RVA = "0xFBC934", Offset = "0xFBC934", Length = "0xB0")]
	[Token(Token = "0x600002A")]
	public virtual TValue GetValue(ref TContainer container) { }

	[Address(RVA = "0xFBC9E4", Offset = "0xFBC9E4", Length = "0x158")]
	[Token(Token = "0x600002B")]
	public virtual void SetValue(ref TContainer container, TValue value) { }

}

