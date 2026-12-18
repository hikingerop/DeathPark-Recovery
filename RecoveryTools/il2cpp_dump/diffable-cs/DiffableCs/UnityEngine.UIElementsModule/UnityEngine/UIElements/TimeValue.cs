namespace UnityEngine.UIElements;

[Token(Token = "0x20003EA")]
public struct TimeValue : IEquatable<TimeValue>
{
	[Token(Token = "0x20003EB")]
	public class PropertyBag : ContainerPropertyBag<TimeValue>
	{
		[Token(Token = "0x20003ED")]
		private class UnitProperty : Property<TimeValue, TimeUnit>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000CE8")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000CE9")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000852")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B84B10", Offset = "0x1B84B10", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E2A")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000851")]
			public virtual string Name
			{
				[Address(RVA = "0x1B84B08", Offset = "0x1B84B08", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E29")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B84A78", Offset = "0x1B84A78", Length = "0x70")]
			[Token(Token = "0x6001E2D")]
			public UnitProperty() { }

			[Address(RVA = "0x1B84B10", Offset = "0x1B84B10", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E2A")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B84B08", Offset = "0x1B84B08", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E29")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B84B18", Offset = "0x1B84B18", Length = "0x8")]
			[Token(Token = "0x6001E2B")]
			public virtual TimeUnit GetValue(ref TimeValue container) { }

			[Address(RVA = "0x1B84B20", Offset = "0x1B84B20", Length = "0x8")]
			[Token(Token = "0x6001E2C")]
			public virtual void SetValue(ref TimeValue container, TimeUnit value) { }

		}

		[Token(Token = "0x20003EC")]
		private class ValueProperty : Property<TimeValue, Single>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000CE6")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000CE7")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000850")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B84AF0", Offset = "0x1B84AF0", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E25")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700084F")]
			public virtual string Name
			{
				[Address(RVA = "0x1B84AE8", Offset = "0x1B84AE8", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E24")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B84A08", Offset = "0x1B84A08", Length = "0x70")]
			[Token(Token = "0x6001E28")]
			public ValueProperty() { }

			[Address(RVA = "0x1B84AF0", Offset = "0x1B84AF0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E25")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B84AE8", Offset = "0x1B84AE8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E24")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B84AF8", Offset = "0x1B84AF8", Length = "0x8")]
			[Token(Token = "0x6001E26")]
			public virtual float GetValue(ref TimeValue container) { }

			[Address(RVA = "0x1B84B00", Offset = "0x1B84B00", Length = "0x8")]
			[Token(Token = "0x6001E27")]
			public virtual void SetValue(ref TimeValue container, float value) { }

		}


		[Address(RVA = "0x1B848FC", Offset = "0x1B848FC", Length = "0x10C")]
		[Token(Token = "0x6001E23")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CE4")]
	private float m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000CE5")]
	private TimeUnit m_Unit; //Field offset: 0x4

	[Token(Token = "0x1700084E")]
	public TimeUnit unit
	{
		[Address(RVA = "0x1B846C4", Offset = "0x1B846C4", Length = "0x8")]
		[Token(Token = "0x6001E18")]
		 get { } //Length: 8
		[Address(RVA = "0x1B846CC", Offset = "0x1B846CC", Length = "0x8")]
		[Token(Token = "0x6001E19")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700084D")]
	public float value
	{
		[Address(RVA = "0x1B846B4", Offset = "0x1B846B4", Length = "0x8")]
		[Token(Token = "0x6001E16")]
		 get { } //Length: 8
		[Address(RVA = "0x1B846BC", Offset = "0x1B846BC", Length = "0x8")]
		[Token(Token = "0x6001E17")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B846D4", Offset = "0x1B846D4", Length = "0xC")]
	[Token(Token = "0x6001E1A")]
	public TimeValue(float value) { }

	[Address(RVA = "0x1B846E0", Offset = "0x1B846E0", Length = "0xC")]
	[Token(Token = "0x6001E1B")]
	public TimeValue(float value, TimeUnit unit) { }

	[Address(RVA = "0x1B84734", Offset = "0x1B84734", Length = "0x24")]
	[Token(Token = "0x6001E1F")]
	public override bool Equals(TimeValue other) { }

	[Address(RVA = "0x1B84758", Offset = "0x1B84758", Length = "0x90")]
	[Token(Token = "0x6001E20")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B846C4", Offset = "0x1B846C4", Length = "0x8")]
	[Token(Token = "0x6001E18")]
	public TimeUnit get_unit() { }

	[Address(RVA = "0x1B846B4", Offset = "0x1B846B4", Length = "0x8")]
	[Token(Token = "0x6001E16")]
	public float get_value() { }

	[Address(RVA = "0x1B847E8", Offset = "0x1B847E8", Length = "0x28")]
	[Token(Token = "0x6001E21")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B846F4", Offset = "0x1B846F4", Length = "0x20")]
	[Token(Token = "0x6001E1D")]
	public static bool op_Equality(TimeValue lhs, TimeValue rhs) { }

	[Address(RVA = "0x1B846EC", Offset = "0x1B846EC", Length = "0x8")]
	[Token(Token = "0x6001E1C")]
	public static TimeValue op_Implicit(float value) { }

	[Address(RVA = "0x1B84714", Offset = "0x1B84714", Length = "0x20")]
	[Token(Token = "0x6001E1E")]
	public static bool op_Inequality(TimeValue lhs, TimeValue rhs) { }

	[Address(RVA = "0x1B846CC", Offset = "0x1B846CC", Length = "0x8")]
	[Token(Token = "0x6001E19")]
	public void set_unit(TimeUnit value) { }

	[Address(RVA = "0x1B846BC", Offset = "0x1B846BC", Length = "0x8")]
	[Token(Token = "0x6001E17")]
	public void set_value(float value) { }

	[Address(RVA = "0x1B84810", Offset = "0x1B84810", Length = "0xEC")]
	[Token(Token = "0x6001E22")]
	public virtual string ToString() { }

}

