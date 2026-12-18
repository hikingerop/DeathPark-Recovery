namespace UnityEngine.UIElements;

[Token(Token = "0x20003C3")]
public struct Length : IEquatable<Length>
{
	[Token(Token = "0x20003C4")]
	public class PropertyBag : ContainerPropertyBag<Length>
	{
		[Token(Token = "0x20003C6")]
		private class UnitProperty : Property<Length, LengthUnit>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000C9C")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000C9D")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000818")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B80CA4", Offset = "0x1B80CA4", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CC4")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000817")]
			public virtual string Name
			{
				[Address(RVA = "0x1B80C9C", Offset = "0x1B80C9C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CC3")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B80BF4", Offset = "0x1B80BF4", Length = "0x70")]
			[Token(Token = "0x6001CC7")]
			public UnitProperty() { }

			[Address(RVA = "0x1B80CA4", Offset = "0x1B80CA4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CC4")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B80C9C", Offset = "0x1B80C9C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CC3")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B80CAC", Offset = "0x1B80CAC", Length = "0x8")]
			[Token(Token = "0x6001CC5")]
			public virtual LengthUnit GetValue(ref Length container) { }

			[Address(RVA = "0x1B80CB4", Offset = "0x1B80CB4", Length = "0x8")]
			[Token(Token = "0x6001CC6")]
			public virtual void SetValue(ref Length container, LengthUnit value) { }

		}

		[Token(Token = "0x20003C5")]
		private class ValueProperty : Property<Length, Single>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000C9A")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000C9B")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000816")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B80C6C", Offset = "0x1B80C6C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CBF")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000815")]
			public virtual string Name
			{
				[Address(RVA = "0x1B80C64", Offset = "0x1B80C64", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CBE")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B80B84", Offset = "0x1B80B84", Length = "0x70")]
			[Token(Token = "0x6001CC2")]
			public ValueProperty() { }

			[Address(RVA = "0x1B80C6C", Offset = "0x1B80C6C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CBF")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B80C64", Offset = "0x1B80C64", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CBE")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B80C74", Offset = "0x1B80C74", Length = "0x8")]
			[Token(Token = "0x6001CC0")]
			public virtual float GetValue(ref Length container) { }

			[Address(RVA = "0x1B80C7C", Offset = "0x1B80C7C", Length = "0x20")]
			[Token(Token = "0x6001CC1")]
			public virtual void SetValue(ref Length container, float value) { }

		}


		[Address(RVA = "0x1B80A78", Offset = "0x1B80A78", Length = "0x10C")]
		[Token(Token = "0x6001CBD")]
		public PropertyBag() { }

	}

	[Token(Token = "0x20003C7")]
	private enum Unit
	{
		Pixel = 0,
		Percent = 1,
		Auto = 2,
		None = 3,
	}

	[Token(Token = "0x4000C97")]
	internal const float k_MaxValue = 8388608; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000C98")]
	private float m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[SerializeField]
	[Token(Token = "0x4000C99")]
	private Unit m_Unit; //Field offset: 0x4

	[Token(Token = "0x17000814")]
	public LengthUnit unit
	{
		[Address(RVA = "0x1B80774", Offset = "0x1B80774", Length = "0x8")]
		[Token(Token = "0x6001CAF")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8077C", Offset = "0x1B8077C", Length = "0x8")]
		[Token(Token = "0x6001CB0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000813")]
	public float value
	{
		[Address(RVA = "0x1B8074C", Offset = "0x1B8074C", Length = "0x8")]
		[Token(Token = "0x6001CAD")]
		 get { } //Length: 8
		[Address(RVA = "0x1B80754", Offset = "0x1B80754", Length = "0x20")]
		[Token(Token = "0x6001CAE")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1B807A4", Offset = "0x1B807A4", Length = "0x28")]
	[Token(Token = "0x6001CB3")]
	public Length(float value) { }

	[Address(RVA = "0x1B806EC", Offset = "0x1B806EC", Length = "0x28")]
	[Token(Token = "0x6001CB4")]
	public Length(float value, LengthUnit unit) { }

	[Address(RVA = "0x1B8071C", Offset = "0x1B8071C", Length = "0x28")]
	[Token(Token = "0x6001CB5")]
	private Length(float value, Unit unit) { }

	[Address(RVA = "0x1B80714", Offset = "0x1B80714", Length = "0x8")]
	[Token(Token = "0x6001CAB")]
	public static Length Auto() { }

	[Address(RVA = "0x1B80830", Offset = "0x1B80830", Length = "0x90")]
	[Token(Token = "0x6001CBA")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B8080C", Offset = "0x1B8080C", Length = "0x24")]
	[Token(Token = "0x6001CB9")]
	public override bool Equals(Length other) { }

	[Address(RVA = "0x1B80774", Offset = "0x1B80774", Length = "0x8")]
	[Token(Token = "0x6001CAF")]
	public LengthUnit get_unit() { }

	[Address(RVA = "0x1B8074C", Offset = "0x1B8074C", Length = "0x8")]
	[Token(Token = "0x6001CAD")]
	public float get_value() { }

	[Address(RVA = "0x1B7DBB0", Offset = "0x1B7DBB0", Length = "0x28")]
	[Token(Token = "0x6001CBB")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B80784", Offset = "0x1B80784", Length = "0x10")]
	[Token(Token = "0x6001CB1")]
	public bool IsAuto() { }

	[Address(RVA = "0x1B80794", Offset = "0x1B80794", Length = "0x10")]
	[Token(Token = "0x6001CB2")]
	public bool IsNone() { }

	[Address(RVA = "0x1B80744", Offset = "0x1B80744", Length = "0x8")]
	[Token(Token = "0x6001CAC")]
	public static Length None() { }

	[Address(RVA = "0x1B7D814", Offset = "0x1B7D814", Length = "0x20")]
	[Token(Token = "0x6001CB7")]
	public static bool op_Equality(Length lhs, Length rhs) { }

	[Address(RVA = "0x1B807CC", Offset = "0x1B807CC", Length = "0x20")]
	[Token(Token = "0x6001CB6")]
	public static Length op_Implicit(float value) { }

	[Address(RVA = "0x1B807EC", Offset = "0x1B807EC", Length = "0x20")]
	[Token(Token = "0x6001CB8")]
	public static bool op_Inequality(Length lhs, Length rhs) { }

	[Address(RVA = "0x1B806C8", Offset = "0x1B806C8", Length = "0x24")]
	[Token(Token = "0x6001CAA")]
	public static Length Percent(float value) { }

	[Address(RVA = "0x1B8077C", Offset = "0x1B8077C", Length = "0x8")]
	[Token(Token = "0x6001CB0")]
	public void set_unit(LengthUnit value) { }

	[Address(RVA = "0x1B80754", Offset = "0x1B80754", Length = "0x20")]
	[Token(Token = "0x6001CAE")]
	public void set_value(float value) { }

	[Address(RVA = "0x1B808C0", Offset = "0x1B808C0", Length = "0x1B8")]
	[Token(Token = "0x6001CBC")]
	public virtual string ToString() { }

}

