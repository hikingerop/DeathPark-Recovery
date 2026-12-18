namespace UnityEngine.UIElements;

[Token(Token = "0x20003C9")]
public struct Rotate : IEquatable<Rotate>
{
	[Token(Token = "0x20003CA")]
	public class PropertyBag : ContainerPropertyBag<Rotate>
	{
		[Token(Token = "0x20003CB")]
		private class AngleProperty : Property<Rotate, Angle>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000CA9")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000CAA")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x1700081C")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B81220", Offset = "0x1B81220", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CD9")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700081B")]
			public virtual string Name
			{
				[Address(RVA = "0x1B81218", Offset = "0x1B81218", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CD8")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B81138", Offset = "0x1B81138", Length = "0x70")]
			[Token(Token = "0x6001CDC")]
			public AngleProperty() { }

			[Address(RVA = "0x1B81220", Offset = "0x1B81220", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CD9")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B81218", Offset = "0x1B81218", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CD8")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B81228", Offset = "0x1B81228", Length = "0x8")]
			[Token(Token = "0x6001CDA")]
			public virtual Angle GetValue(ref Rotate container) { }

			[Address(RVA = "0x1B81230", Offset = "0x1B81230", Length = "0x8")]
			[Token(Token = "0x6001CDB")]
			public virtual void SetValue(ref Rotate container, Angle value) { }

		}

		[Token(Token = "0x20003CC")]
		private class AxisProperty : Property<Rotate, Vector3>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000CAB")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000CAC")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x1700081E")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B81240", Offset = "0x1B81240", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CDE")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700081D")]
			public virtual string Name
			{
				[Address(RVA = "0x1B81238", Offset = "0x1B81238", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CDD")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B811A8", Offset = "0x1B811A8", Length = "0x70")]
			[Token(Token = "0x6001CE1")]
			public AxisProperty() { }

			[Address(RVA = "0x1B81240", Offset = "0x1B81240", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CDE")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B81238", Offset = "0x1B81238", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CDD")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B81248", Offset = "0x1B81248", Length = "0xC")]
			[Token(Token = "0x6001CDF")]
			public virtual Vector3 GetValue(ref Rotate container) { }

			[Address(RVA = "0x1B81254", Offset = "0x1B81254", Length = "0xC")]
			[Token(Token = "0x6001CE0")]
			public virtual void SetValue(ref Rotate container, Vector3 value) { }

		}


		[Address(RVA = "0x1B8102C", Offset = "0x1B8102C", Length = "0x10C")]
		[Token(Token = "0x6001CD7")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CA6")]
	private Angle m_Angle; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000CA7")]
	private Vector3 m_Axis; //Field offset: 0x8
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000CA8")]
	private bool m_IsNone; //Field offset: 0x14

	[Token(Token = "0x17000819")]
	public Angle angle
	{
		[Address(RVA = "0x1B80E40", Offset = "0x1B80E40", Length = "0x8")]
		[Token(Token = "0x6001CCC")]
		 get { } //Length: 8
		[Address(RVA = "0x1B80E48", Offset = "0x1B80E48", Length = "0x8")]
		[Token(Token = "0x6001CCD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700081A")]
	internal Vector3 axis
	{
		[Address(RVA = "0x1B80E50", Offset = "0x1B80E50", Length = "0xC")]
		[Token(Token = "0x6001CCE")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B80E5C", Offset = "0x1B80E5C", Length = "0xC")]
		[Token(Token = "0x6001CCF")]
		internal set { } //Length: 12
	}

	[Address(RVA = "0x1B80CBC", Offset = "0x1B80CBC", Length = "0x60")]
	[Token(Token = "0x6001CC8")]
	public Rotate(Angle angle) { }

	[Address(RVA = "0x1B80D1C", Offset = "0x1B80D1C", Length = "0x5C")]
	[Token(Token = "0x6001CC9")]
	internal Rotate(Quaternion quaternion) { }

	[Address(RVA = "0x1B80EB0", Offset = "0x1B80EB0", Length = "0x44")]
	[Token(Token = "0x6001CD2")]
	public override bool Equals(Rotate other) { }

	[Address(RVA = "0x1B80EF4", Offset = "0x1B80EF4", Length = "0xA0")]
	[Token(Token = "0x6001CD3")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B80E40", Offset = "0x1B80E40", Length = "0x8")]
	[Token(Token = "0x6001CCC")]
	public Angle get_angle() { }

	[Address(RVA = "0x1B80E50", Offset = "0x1B80E50", Length = "0xC")]
	[Token(Token = "0x6001CCE")]
	internal Vector3 get_axis() { }

	[Address(RVA = "0x1B7EBC0", Offset = "0x1B7EBC0", Length = "0xAC")]
	[Token(Token = "0x6001CD4")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B80D78", Offset = "0x1B80D78", Length = "0x70")]
	[Token(Token = "0x6001CCA")]
	internal static Rotate Initial() { }

	[Address(RVA = "0x1B80DE8", Offset = "0x1B80DE8", Length = "0x58")]
	[Token(Token = "0x6001CCB")]
	public static Rotate None() { }

	[Address(RVA = "0x1B7E8C4", Offset = "0x1B7E8C4", Length = "0x84")]
	[Token(Token = "0x6001CD0")]
	public static bool op_Equality(Rotate lhs, Rotate rhs) { }

	[Address(RVA = "0x1B80E68", Offset = "0x1B80E68", Length = "0x48")]
	[Token(Token = "0x6001CD1")]
	public static bool op_Inequality(Rotate lhs, Rotate rhs) { }

	[Address(RVA = "0x1B80E48", Offset = "0x1B80E48", Length = "0x8")]
	[Token(Token = "0x6001CCD")]
	public void set_angle(Angle value) { }

	[Address(RVA = "0x1B80E5C", Offset = "0x1B80E5C", Length = "0xC")]
	[Token(Token = "0x6001CCF")]
	internal void set_axis(Vector3 value) { }

	[Address(RVA = "0x1B81008", Offset = "0x1B81008", Length = "0x24")]
	[Token(Token = "0x6001CD6")]
	internal Quaternion ToQuaternion() { }

	[Address(RVA = "0x1B80F94", Offset = "0x1B80F94", Length = "0x74")]
	[Token(Token = "0x6001CD5")]
	public virtual string ToString() { }

}

