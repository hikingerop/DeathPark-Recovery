namespace UnityEngine.UIElements;

[Token(Token = "0x20003CD")]
public struct Scale : IEquatable<Scale>
{
	[Token(Token = "0x20003CE")]
	public class PropertyBag : ContainerPropertyBag<Scale>
	{
		[Token(Token = "0x20003CF")]
		private class ValueProperty : Property<Scale, Vector3>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000CAF")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000CB0")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000821")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B81578", Offset = "0x1B81578", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CEF")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000820")]
			public virtual string Name
			{
				[Address(RVA = "0x1B81570", Offset = "0x1B81570", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001CEE")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B81500", Offset = "0x1B81500", Length = "0x70")]
			[Token(Token = "0x6001CF2")]
			public ValueProperty() { }

			[Address(RVA = "0x1B81578", Offset = "0x1B81578", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CEF")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B81570", Offset = "0x1B81570", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001CEE")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B81580", Offset = "0x1B81580", Length = "0xC")]
			[Token(Token = "0x6001CF0")]
			public virtual Vector3 GetValue(ref Scale container) { }

			[Address(RVA = "0x1B8158C", Offset = "0x1B8158C", Length = "0xC")]
			[Token(Token = "0x6001CF1")]
			public virtual void SetValue(ref Scale container, Vector3 value) { }

		}


		[Address(RVA = "0x1B81444", Offset = "0x1B81444", Length = "0xBC")]
		[Token(Token = "0x6001CED")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CAD")]
	private Vector3 m_Scale; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000CAE")]
	private bool m_IsNone; //Field offset: 0xC

	[Token(Token = "0x1700081F")]
	public Vector3 value
	{
		[Address(RVA = "0x1B812CC", Offset = "0x1B812CC", Length = "0xC")]
		[Token(Token = "0x6001CE5")]
		 get { } //Length: 12
		[Address(RVA = "0x1B812D8", Offset = "0x1B812D8", Length = "0xC")]
		[Token(Token = "0x6001CE6")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B81260", Offset = "0x1B81260", Length = "0x10")]
	[Token(Token = "0x6001CE2")]
	public Scale(Vector3 scale) { }

	[Address(RVA = "0x1B81338", Offset = "0x1B81338", Length = "0x4C")]
	[Token(Token = "0x6001CE9")]
	public override bool Equals(Scale other) { }

	[Address(RVA = "0x1B81384", Offset = "0x1B81384", Length = "0xB0")]
	[Token(Token = "0x6001CEA")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B812CC", Offset = "0x1B812CC", Length = "0xC")]
	[Token(Token = "0x6001CE5")]
	public Vector3 get_value() { }

	[Address(RVA = "0x1B7EC6C", Offset = "0x1B7EC6C", Length = "0x50")]
	[Token(Token = "0x6001CEB")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B81270", Offset = "0x1B81270", Length = "0x44")]
	[Token(Token = "0x6001CE3")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static Scale Initial() { }

	[Address(RVA = "0x1B812B4", Offset = "0x1B812B4", Length = "0x18")]
	[Token(Token = "0x6001CE4")]
	public static Scale None() { }

	[Address(RVA = "0x1B7E948", Offset = "0x1B7E948", Length = "0x54")]
	[Token(Token = "0x6001CE7")]
	public static bool op_Equality(Scale lhs, Scale rhs) { }

	[Address(RVA = "0x1B812E4", Offset = "0x1B812E4", Length = "0x54")]
	[Token(Token = "0x6001CE8")]
	public static bool op_Inequality(Scale lhs, Scale rhs) { }

	[Address(RVA = "0x1B812D8", Offset = "0x1B812D8", Length = "0xC")]
	[Token(Token = "0x6001CE6")]
	public void set_value(Vector3 value) { }

	[Address(RVA = "0x1B81434", Offset = "0x1B81434", Length = "0x10")]
	[Token(Token = "0x6001CEC")]
	public virtual string ToString() { }

}

