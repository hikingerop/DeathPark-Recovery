namespace UnityEngine.UIElements;

[Token(Token = "0x20002C0")]
public struct Angle : IEquatable<Angle>
{
	[Token(Token = "0x20002C1")]
	public class PropertyBag : ContainerPropertyBag<Angle>
	{
		[Token(Token = "0x20002C3")]
		private class UnitProperty : Property<Angle, AngleUnit>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B19")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B1A")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170003AD")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CC9604", Offset = "0x1CC9604", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001346")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170003AC")]
			public virtual string Name
			{
				[Address(RVA = "0x1CC95FC", Offset = "0x1CC95FC", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001345")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CC956C", Offset = "0x1CC956C", Length = "0x70")]
			[Token(Token = "0x6001349")]
			public UnitProperty() { }

			[Address(RVA = "0x1CC9604", Offset = "0x1CC9604", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001346")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CC95FC", Offset = "0x1CC95FC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001345")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CC960C", Offset = "0x1CC960C", Length = "0x8")]
			[Token(Token = "0x6001347")]
			public virtual AngleUnit GetValue(ref Angle container) { }

			[Address(RVA = "0x1CC9614", Offset = "0x1CC9614", Length = "0x8")]
			[Token(Token = "0x6001348")]
			public virtual void SetValue(ref Angle container, AngleUnit value) { }

		}

		[Token(Token = "0x20002C2")]
		private class ValueProperty : Property<Angle, Single>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B17")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B18")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170003AB")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CC95E4", Offset = "0x1CC95E4", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001341")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170003AA")]
			public virtual string Name
			{
				[Address(RVA = "0x1CC95DC", Offset = "0x1CC95DC", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001340")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CC94FC", Offset = "0x1CC94FC", Length = "0x70")]
			[Token(Token = "0x6001344")]
			public ValueProperty() { }

			[Address(RVA = "0x1CC95E4", Offset = "0x1CC95E4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001341")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CC95DC", Offset = "0x1CC95DC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001340")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CC95EC", Offset = "0x1CC95EC", Length = "0x8")]
			[Token(Token = "0x6001342")]
			public virtual float GetValue(ref Angle container) { }

			[Address(RVA = "0x1CC95F4", Offset = "0x1CC95F4", Length = "0x8")]
			[Token(Token = "0x6001343")]
			public virtual void SetValue(ref Angle container, float value) { }

		}


		[Address(RVA = "0x1CC93F0", Offset = "0x1CC93F0", Length = "0x10C")]
		[Token(Token = "0x600133F")]
		public PropertyBag() { }

	}

	[Token(Token = "0x20002C4")]
	private enum Unit
	{
		Degree = 0,
		Gradian = 1,
		Radian = 2,
		Turn = 3,
		None = 4,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B15")]
	private float m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000B16")]
	private Unit m_Unit; //Field offset: 0x4

	[Token(Token = "0x170003A9")]
	public AngleUnit unit
	{
		[Address(RVA = "0x1CC9054", Offset = "0x1CC9054", Length = "0x8")]
		[Token(Token = "0x6001333")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC905C", Offset = "0x1CC905C", Length = "0x8")]
		[Token(Token = "0x6001334")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003A8")]
	public float value
	{
		[Address(RVA = "0x1CC9044", Offset = "0x1CC9044", Length = "0x8")]
		[Token(Token = "0x6001331")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC904C", Offset = "0x1CC904C", Length = "0x8")]
		[Token(Token = "0x6001332")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CC9064", Offset = "0x1CC9064", Length = "0xC")]
	[Token(Token = "0x6001335")]
	public Angle(float value, AngleUnit unit) { }

	[Address(RVA = "0x1CC9038", Offset = "0x1CC9038", Length = "0xC")]
	[Token(Token = "0x6001336")]
	private Angle(float value, Unit unit) { }

	[Address(RVA = "0x1CC913C", Offset = "0x1CC913C", Length = "0x24")]
	[Token(Token = "0x600133B")]
	public override bool Equals(Angle other) { }

	[Address(RVA = "0x1CC9160", Offset = "0x1CC9160", Length = "0x90")]
	[Token(Token = "0x600133C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1CC9054", Offset = "0x1CC9054", Length = "0x8")]
	[Token(Token = "0x6001333")]
	public AngleUnit get_unit() { }

	[Address(RVA = "0x1CC9044", Offset = "0x1CC9044", Length = "0x8")]
	[Token(Token = "0x6001331")]
	public float get_value() { }

	[Address(RVA = "0x1CC91F0", Offset = "0x1CC91F0", Length = "0x28")]
	[Token(Token = "0x600133D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1CC9030", Offset = "0x1CC9030", Length = "0x8")]
	[Token(Token = "0x6001330")]
	internal static Angle None() { }

	[Address(RVA = "0x1CC90FC", Offset = "0x1CC90FC", Length = "0x20")]
	[Token(Token = "0x6001339")]
	public static bool op_Equality(Angle lhs, Angle rhs) { }

	[Address(RVA = "0x1CC90F4", Offset = "0x1CC90F4", Length = "0x8")]
	[Token(Token = "0x6001338")]
	public static Angle op_Implicit(float value) { }

	[Address(RVA = "0x1CC911C", Offset = "0x1CC911C", Length = "0x20")]
	[Token(Token = "0x600133A")]
	public static bool op_Inequality(Angle lhs, Angle rhs) { }

	[Address(RVA = "0x1CC905C", Offset = "0x1CC905C", Length = "0x8")]
	[Token(Token = "0x6001334")]
	public void set_unit(AngleUnit value) { }

	[Address(RVA = "0x1CC904C", Offset = "0x1CC904C", Length = "0x8")]
	[Token(Token = "0x6001332")]
	public void set_value(float value) { }

	[Address(RVA = "0x1CC9070", Offset = "0x1CC9070", Length = "0x84")]
	[Token(Token = "0x6001337")]
	public float ToDegrees() { }

	[Address(RVA = "0x1CC9218", Offset = "0x1CC9218", Length = "0x1D8")]
	[Token(Token = "0x600133E")]
	public virtual string ToString() { }

}

