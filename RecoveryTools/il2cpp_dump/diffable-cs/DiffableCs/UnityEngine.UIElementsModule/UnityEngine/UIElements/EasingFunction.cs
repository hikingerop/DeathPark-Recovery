namespace UnityEngine.UIElements;

[Token(Token = "0x20002D2")]
public struct EasingFunction : IEquatable<EasingFunction>
{
	[Token(Token = "0x20002D3")]
	public class PropertyBag : ContainerPropertyBag<EasingFunction>
	{
		[Token(Token = "0x20002D4")]
		private class ModeProperty : Property<EasingFunction, EasingMode>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B5B")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B5C")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000413")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CCC4B4", Offset = "0x1CCC4B4", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600143C")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000412")]
			public virtual string Name
			{
				[Address(RVA = "0x1CCC4AC", Offset = "0x1CCC4AC", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600143B")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CCC43C", Offset = "0x1CCC43C", Length = "0x70")]
			[Token(Token = "0x600143F")]
			public ModeProperty() { }

			[Address(RVA = "0x1CCC4B4", Offset = "0x1CCC4B4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600143C")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CCC4AC", Offset = "0x1CCC4AC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600143B")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CCC4BC", Offset = "0x1CCC4BC", Length = "0x8")]
			[Token(Token = "0x600143D")]
			public virtual EasingMode GetValue(ref EasingFunction container) { }

			[Address(RVA = "0x1CCC4C4", Offset = "0x1CCC4C4", Length = "0x8")]
			[Token(Token = "0x600143E")]
			public virtual void SetValue(ref EasingFunction container, EasingMode value) { }

		}


		[Address(RVA = "0x1CCC380", Offset = "0x1CCC380", Length = "0xBC")]
		[Token(Token = "0x600143A")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B5A")]
	private EasingMode m_Mode; //Field offset: 0x0

	[Token(Token = "0x17000411")]
	public EasingMode mode
	{
		[Address(RVA = "0x1CCC26C", Offset = "0x1CCC26C", Length = "0x8")]
		[Token(Token = "0x6001431")]
		 get { } //Length: 8
		[Address(RVA = "0x1CCC274", Offset = "0x1CCC274", Length = "0x8")]
		[Token(Token = "0x6001432")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CCC27C", Offset = "0x1CCC27C", Length = "0x8")]
	[Token(Token = "0x6001433")]
	public EasingFunction(EasingMode mode) { }

	[Address(RVA = "0x1CCC290", Offset = "0x1CCC290", Length = "0x10")]
	[Token(Token = "0x6001436")]
	public override bool Equals(EasingFunction other) { }

	[Address(RVA = "0x1CCC2A0", Offset = "0x1CCC2A0", Length = "0x78")]
	[Token(Token = "0x6001437")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1CCC26C", Offset = "0x1CCC26C", Length = "0x8")]
	[Token(Token = "0x6001431")]
	public EasingMode get_mode() { }

	[Address(RVA = "0x1CCB128", Offset = "0x1CCB128", Length = "0x8")]
	[Token(Token = "0x6001439")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1CCC284", Offset = "0x1CCC284", Length = "0xC")]
	[Token(Token = "0x6001435")]
	public static bool op_Equality(EasingFunction lhs, EasingFunction rhs) { }

	[Address(RVA = "0x1CCB558", Offset = "0x1CCB558", Length = "0x4")]
	[Token(Token = "0x6001434")]
	public static EasingFunction op_Implicit(EasingMode easingMode) { }

	[Address(RVA = "0x1CCC274", Offset = "0x1CCC274", Length = "0x8")]
	[Token(Token = "0x6001432")]
	public void set_mode(EasingMode value) { }

	[Address(RVA = "0x1CCC318", Offset = "0x1CCC318", Length = "0x68")]
	[Token(Token = "0x6001438")]
	public virtual string ToString() { }

}

