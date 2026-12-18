namespace UnityEngine.UIElements;

[Token(Token = "0x20003EF")]
public struct TransformOrigin : IEquatable<TransformOrigin>
{
	[Token(Token = "0x20003F0")]
	public class PropertyBag : ContainerPropertyBag<TransformOrigin>
	{
		[Token(Token = "0x20003F1")]
		private class XProperty : Property<TransformOrigin, Length>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000CF0")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000CF1")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000857")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B850FC", Offset = "0x1B850FC", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E3F")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000856")]
			public virtual string Name
			{
				[Address(RVA = "0x1B850F4", Offset = "0x1B850F4", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E3E")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B84FA4", Offset = "0x1B84FA4", Length = "0x70")]
			[Token(Token = "0x6001E42")]
			public XProperty() { }

			[Address(RVA = "0x1B850FC", Offset = "0x1B850FC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E3F")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B850F4", Offset = "0x1B850F4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E3E")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B85104", Offset = "0x1B85104", Length = "0x8")]
			[Token(Token = "0x6001E40")]
			public virtual Length GetValue(ref TransformOrigin container) { }

			[Address(RVA = "0x1B8510C", Offset = "0x1B8510C", Length = "0x8")]
			[Token(Token = "0x6001E41")]
			public virtual void SetValue(ref TransformOrigin container, Length value) { }

		}

		[Token(Token = "0x20003F2")]
		private class YProperty : Property<TransformOrigin, Length>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000CF2")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000CF3")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000859")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B8511C", Offset = "0x1B8511C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E44")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000858")]
			public virtual string Name
			{
				[Address(RVA = "0x1B85114", Offset = "0x1B85114", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E43")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B85014", Offset = "0x1B85014", Length = "0x70")]
			[Token(Token = "0x6001E47")]
			public YProperty() { }

			[Address(RVA = "0x1B8511C", Offset = "0x1B8511C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E44")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B85114", Offset = "0x1B85114", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E43")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B85124", Offset = "0x1B85124", Length = "0x8")]
			[Token(Token = "0x6001E45")]
			public virtual Length GetValue(ref TransformOrigin container) { }

			[Address(RVA = "0x1B8512C", Offset = "0x1B8512C", Length = "0x8")]
			[Token(Token = "0x6001E46")]
			public virtual void SetValue(ref TransformOrigin container, Length value) { }

		}

		[Token(Token = "0x20003F3")]
		private class ZProperty : Property<TransformOrigin, Single>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000CF4")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000CF5")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x1700085B")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B8513C", Offset = "0x1B8513C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E49")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700085A")]
			public virtual string Name
			{
				[Address(RVA = "0x1B85134", Offset = "0x1B85134", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001E48")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B85084", Offset = "0x1B85084", Length = "0x70")]
			[Token(Token = "0x6001E4C")]
			public ZProperty() { }

			[Address(RVA = "0x1B8513C", Offset = "0x1B8513C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E49")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B85134", Offset = "0x1B85134", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E48")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B85144", Offset = "0x1B85144", Length = "0x8")]
			[Token(Token = "0x6001E4A")]
			public virtual float GetValue(ref TransformOrigin container) { }

			[Address(RVA = "0x1B8514C", Offset = "0x1B8514C", Length = "0x8")]
			[Token(Token = "0x6001E4B")]
			public virtual void SetValue(ref TransformOrigin container, float value) { }

		}


		[Address(RVA = "0x1B84E5C", Offset = "0x1B84E5C", Length = "0x148")]
		[Token(Token = "0x6001E3D")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CED")]
	private Length m_X; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000CEE")]
	private Length m_Y; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CEF")]
	private float m_Z; //Field offset: 0x10

	[Token(Token = "0x17000853")]
	public Length x
	{
		[Address(RVA = "0x1B84B60", Offset = "0x1B84B60", Length = "0x8")]
		[Token(Token = "0x6001E31")]
		 get { } //Length: 8
		[Address(RVA = "0x1B84B68", Offset = "0x1B84B68", Length = "0x8")]
		[Token(Token = "0x6001E32")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000854")]
	public Length y
	{
		[Address(RVA = "0x1B84B70", Offset = "0x1B84B70", Length = "0x8")]
		[Token(Token = "0x6001E33")]
		 get { } //Length: 8
		[Address(RVA = "0x1B84B78", Offset = "0x1B84B78", Length = "0x8")]
		[Token(Token = "0x6001E34")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000855")]
	public float z
	{
		[Address(RVA = "0x1B84B80", Offset = "0x1B84B80", Length = "0x8")]
		[Token(Token = "0x6001E35")]
		 get { } //Length: 8
		[Address(RVA = "0x1B84B88", Offset = "0x1B84B88", Length = "0x8")]
		[Token(Token = "0x6001E36")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B84B28", Offset = "0x1B84B28", Length = "0xC")]
	[Token(Token = "0x6001E2E")]
	public TransformOrigin(Length x, Length y, float z) { }

	[Address(RVA = "0x1B84B34", Offset = "0x1B84B34", Length = "0x2C")]
	[Token(Token = "0x6001E2F")]
	internal TransformOrigin(Vector3 vector) { }

	[Address(RVA = "0x1B84BF8", Offset = "0x1B84BF8", Length = "0x68")]
	[Token(Token = "0x6001E39")]
	public override bool Equals(TransformOrigin other) { }

	[Address(RVA = "0x1B84C60", Offset = "0x1B84C60", Length = "0xCC")]
	[Token(Token = "0x6001E3A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B84B60", Offset = "0x1B84B60", Length = "0x8")]
	[Token(Token = "0x6001E31")]
	public Length get_x() { }

	[Address(RVA = "0x1B84B70", Offset = "0x1B84B70", Length = "0x8")]
	[Token(Token = "0x6001E33")]
	public Length get_y() { }

	[Address(RVA = "0x1B84B80", Offset = "0x1B84B80", Length = "0x8")]
	[Token(Token = "0x6001E35")]
	public float get_z() { }

	[Address(RVA = "0x1B7ECBC", Offset = "0x1B7ECBC", Length = "0x74")]
	[Token(Token = "0x6001E3B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B83D54", Offset = "0x1B83D54", Length = "0x18")]
	[Token(Token = "0x6001E30")]
	public static TransformOrigin Initial() { }

	[Address(RVA = "0x1B7E99C", Offset = "0x1B7E99C", Length = "0x6C")]
	[Token(Token = "0x6001E37")]
	public static bool op_Equality(TransformOrigin lhs, TransformOrigin rhs) { }

	[Address(RVA = "0x1B84B90", Offset = "0x1B84B90", Length = "0x68")]
	[Token(Token = "0x6001E38")]
	public static bool op_Inequality(TransformOrigin lhs, TransformOrigin rhs) { }

	[Address(RVA = "0x1B84B68", Offset = "0x1B84B68", Length = "0x8")]
	[Token(Token = "0x6001E32")]
	public void set_x(Length value) { }

	[Address(RVA = "0x1B84B78", Offset = "0x1B84B78", Length = "0x8")]
	[Token(Token = "0x6001E34")]
	public void set_y(Length value) { }

	[Address(RVA = "0x1B84B88", Offset = "0x1B84B88", Length = "0x8")]
	[Token(Token = "0x6001E36")]
	public void set_z(float value) { }

	[Address(RVA = "0x1B84D2C", Offset = "0x1B84D2C", Length = "0x130")]
	[Token(Token = "0x6001E3C")]
	public virtual string ToString() { }

}

