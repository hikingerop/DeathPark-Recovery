namespace UnityEngine.UIElements;

[Token(Token = "0x2000013")]
public struct BackgroundSize : IEquatable<BackgroundSize>
{
	[Token(Token = "0x2000014")]
	public class PropertyBag : ContainerPropertyBag<BackgroundSize>
	{
		[Token(Token = "0x2000015")]
		private class SizeTypeProperty : Property<BackgroundSize, BackgroundSizeType>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000027")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000028")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000014")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B22434", Offset = "0x1B22434", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000067")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000013")]
			public virtual string Name
			{
				[Address(RVA = "0x1B2242C", Offset = "0x1B2242C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000066")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B222DC", Offset = "0x1B222DC", Length = "0x70")]
			[Token(Token = "0x600006A")]
			public SizeTypeProperty() { }

			[Address(RVA = "0x1B22434", Offset = "0x1B22434", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000067")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B2242C", Offset = "0x1B2242C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000066")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B2243C", Offset = "0x1B2243C", Length = "0x8")]
			[Token(Token = "0x6000068")]
			public virtual BackgroundSizeType GetValue(ref BackgroundSize container) { }

			[Address(RVA = "0x1B22444", Offset = "0x1B22444", Length = "0xC")]
			[Token(Token = "0x6000069")]
			public virtual void SetValue(ref BackgroundSize container, BackgroundSizeType value) { }

		}

		[Token(Token = "0x2000016")]
		private class XProperty : Property<BackgroundSize, Length>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000029")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400002A")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000016")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B22458", Offset = "0x1B22458", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600006C")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000015")]
			public virtual string Name
			{
				[Address(RVA = "0x1B22450", Offset = "0x1B22450", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600006B")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B2234C", Offset = "0x1B2234C", Length = "0x70")]
			[Token(Token = "0x600006F")]
			public XProperty() { }

			[Address(RVA = "0x1B22458", Offset = "0x1B22458", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600006C")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B22450", Offset = "0x1B22450", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600006B")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B22460", Offset = "0x1B22460", Length = "0x8")]
			[Token(Token = "0x600006D")]
			public virtual Length GetValue(ref BackgroundSize container) { }

			[Address(RVA = "0x1B22468", Offset = "0x1B22468", Length = "0xC")]
			[Token(Token = "0x600006E")]
			public virtual void SetValue(ref BackgroundSize container, Length value) { }

		}

		[Token(Token = "0x2000017")]
		private class YProperty : Property<BackgroundSize, Length>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400002B")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400002C")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000018")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B2247C", Offset = "0x1B2247C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000071")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000017")]
			public virtual string Name
			{
				[Address(RVA = "0x1B22474", Offset = "0x1B22474", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000070")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B223BC", Offset = "0x1B223BC", Length = "0x70")]
			[Token(Token = "0x6000074")]
			public YProperty() { }

			[Address(RVA = "0x1B2247C", Offset = "0x1B2247C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000071")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B22474", Offset = "0x1B22474", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000070")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B22484", Offset = "0x1B22484", Length = "0x8")]
			[Token(Token = "0x6000072")]
			public virtual Length GetValue(ref BackgroundSize container) { }

			[Address(RVA = "0x1B2248C", Offset = "0x1B2248C", Length = "0xC")]
			[Token(Token = "0x6000073")]
			public virtual void SetValue(ref BackgroundSize container, Length value) { }

		}


		[Address(RVA = "0x1B22194", Offset = "0x1B22194", Length = "0x148")]
		[Token(Token = "0x6000065")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000024")]
	private BackgroundSizeType m_SizeType; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000025")]
	private Length m_X; //Field offset: 0x4
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000026")]
	private Length m_Y; //Field offset: 0xC

	[Token(Token = "0x17000010")]
	public BackgroundSizeType sizeType
	{
		[Address(RVA = "0x1B21E58", Offset = "0x1B21E58", Length = "0x8")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 8
		[Address(RVA = "0x1B21E60", Offset = "0x1B21E60", Length = "0x54")]
		[Token(Token = "0x6000057")]
		 set { } //Length: 84
	}

	[Token(Token = "0x17000011")]
	public Length x
	{
		[Address(RVA = "0x1B21EB4", Offset = "0x1B21EB4", Length = "0x8")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 8
		[Address(RVA = "0x1B21EBC", Offset = "0x1B21EBC", Length = "0xC")]
		[Token(Token = "0x6000059")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000012")]
	public Length y
	{
		[Address(RVA = "0x1B21EC8", Offset = "0x1B21EC8", Length = "0x8")]
		[Token(Token = "0x600005A")]
		 get { } //Length: 8
		[Address(RVA = "0x1B21ED0", Offset = "0x1B21ED0", Length = "0xC")]
		[Token(Token = "0x600005B")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B216D8", Offset = "0x1B216D8", Length = "0x10")]
	[Token(Token = "0x600005C")]
	public BackgroundSize(Length sizeX, Length sizeY) { }

	[Address(RVA = "0x1B21684", Offset = "0x1B21684", Length = "0x54")]
	[Token(Token = "0x600005D")]
	public BackgroundSize(BackgroundSizeType sizeType) { }

	[Address(RVA = "0x1B21F2C", Offset = "0x1B21F2C", Length = "0x90")]
	[Token(Token = "0x600005F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B21FBC", Offset = "0x1B21FBC", Length = "0x5C")]
	[Token(Token = "0x6000060")]
	public override bool Equals(BackgroundSize other) { }

	[Address(RVA = "0x1B21E58", Offset = "0x1B21E58", Length = "0x8")]
	[Token(Token = "0x6000056")]
	public BackgroundSizeType get_sizeType() { }

	[Address(RVA = "0x1B21EB4", Offset = "0x1B21EB4", Length = "0x8")]
	[Token(Token = "0x6000058")]
	public Length get_x() { }

	[Address(RVA = "0x1B21EC8", Offset = "0x1B21EC8", Length = "0x8")]
	[Token(Token = "0x600005A")]
	public Length get_y() { }

	[Address(RVA = "0x1B22018", Offset = "0x1B22018", Length = "0x5C")]
	[Token(Token = "0x6000061")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B21EDC", Offset = "0x1B21EDC", Length = "0x50")]
	[Token(Token = "0x600005E")]
	internal static BackgroundSize Initial() { }

	[Address(RVA = "0x1B21A6C", Offset = "0x1B21A6C", Length = "0x30")]
	[Token(Token = "0x6000062")]
	public static bool op_Equality(BackgroundSize style1, BackgroundSize style2) { }

	[Address(RVA = "0x1B22074", Offset = "0x1B22074", Length = "0x48")]
	[Token(Token = "0x6000063")]
	public static bool op_Inequality(BackgroundSize style1, BackgroundSize style2) { }

	[Address(RVA = "0x1B21E60", Offset = "0x1B21E60", Length = "0x54")]
	[Token(Token = "0x6000057")]
	public void set_sizeType(BackgroundSizeType value) { }

	[Address(RVA = "0x1B21EBC", Offset = "0x1B21EBC", Length = "0xC")]
	[Token(Token = "0x6000059")]
	public void set_x(Length value) { }

	[Address(RVA = "0x1B21ED0", Offset = "0x1B21ED0", Length = "0xC")]
	[Token(Token = "0x600005B")]
	public void set_y(Length value) { }

	[Address(RVA = "0x1B220BC", Offset = "0x1B220BC", Length = "0xD8")]
	[Token(Token = "0x6000064")]
	public virtual string ToString() { }

}

