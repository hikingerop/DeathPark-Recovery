namespace UnityEngine.UIElements;

[Token(Token = "0x2000175")]
internal class SetValueVisitor : PathVisitor
{
	[CompilerGenerated]
	[Token(Token = "0x2000176")]
	private sealed class <>c
	{
		[Token(Token = "0x4000740")]
		public static readonly <>c<TSrcValue> <>9; //Field offset: 0x0

		[Address(RVA = "0xF67E3C", Offset = "0xF67E3C", Length = "0xD8")]
		[Token(Token = "0x6000B32")]
		private static <>c() { }

		[Address(RVA = "0xF67F14", Offset = "0xF67F14", Length = "0x8")]
		[Token(Token = "0x6000B33")]
		public <>c() { }

		[Address(RVA = "0xF67F1C", Offset = "0xF67F1C", Length = "0x48")]
		[Token(Token = "0x6000B34")]
		internal SetValueVisitor<TSrcValue> <.cctor>b__9_0() { }

		[Address(RVA = "0xF67F64", Offset = "0xF67F64", Length = "0x20")]
		[Token(Token = "0x6000B35")]
		internal void <.cctor>b__9_1(SetValueVisitor<TSrcValue> v) { }

	}

	[Token(Token = "0x400073D")]
	public static readonly ObjectPool<SetValueVisitor`1<TSrcValue>> Pool; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400073E")]
	public TSrcValue Value; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400073F")]
	private ConverterGroup <group>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170001F2")]
	public ConverterGroup group
	{
		[Address(RVA = "0x104B998", Offset = "0x104B998", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000B2C")]
		 get { } //Length: 40
		[Address(RVA = "0x104B9C0", Offset = "0x104B9C0", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000B2D")]
		 set { } //Length: 72
	}

	[Address(RVA = "0x104BAAC", Offset = "0x104BAAC", Length = "0x2E8")]
	[Token(Token = "0x6000B31")]
	private static SetValueVisitor`1() { }

	[Address(RVA = "0x104BAA4", Offset = "0x104BAA4", Length = "0x8")]
	[Token(Token = "0x6000B30")]
	public SetValueVisitor`1() { }

	[Address(RVA = "0x104B998", Offset = "0x104B998", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6000B2C")]
	public ConverterGroup get_group() { }

	[Address(RVA = "0x104BA08", Offset = "0x104BA08", Length = "0x9C")]
	[Token(Token = "0x6000B2E")]
	public virtual void Reset() { }

	[Address(RVA = "0x104B9C0", Offset = "0x104B9C0", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000B2D")]
	public void set_group(ConverterGroup value) { }

	[Address(RVA = "0xEEE170", Offset = "0xEEE170", Length = "0x268")]
	[Token(Token = "0x6000B2F")]
	protected virtual void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

}

