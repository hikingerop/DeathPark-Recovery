namespace UnityEngine.UIElements;

[Token(Token = "0x200000F")]
public struct BackgroundRepeat : IEquatable<BackgroundRepeat>
{
	[Token(Token = "0x2000010")]
	public class PropertyBag : ContainerPropertyBag<BackgroundRepeat>
	{
		[Token(Token = "0x2000011")]
		private class XProperty : Property<BackgroundRepeat, Repeat>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000020")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000021")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x1700000D")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B21E20", Offset = "0x1B21E20", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600004D")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700000C")]
			public virtual string Name
			{
				[Address(RVA = "0x1B21E18", Offset = "0x1B21E18", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600004C")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B21D38", Offset = "0x1B21D38", Length = "0x70")]
			[Token(Token = "0x6000050")]
			public XProperty() { }

			[Address(RVA = "0x1B21E20", Offset = "0x1B21E20", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600004D")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B21E18", Offset = "0x1B21E18", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600004C")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B21E28", Offset = "0x1B21E28", Length = "0x8")]
			[Token(Token = "0x600004E")]
			public virtual Repeat GetValue(ref BackgroundRepeat container) { }

			[Address(RVA = "0x1B21E30", Offset = "0x1B21E30", Length = "0x8")]
			[Token(Token = "0x600004F")]
			public virtual void SetValue(ref BackgroundRepeat container, Repeat value) { }

		}

		[Token(Token = "0x2000012")]
		private class YProperty : Property<BackgroundRepeat, Repeat>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000022")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000023")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x1700000F")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B21E40", Offset = "0x1B21E40", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000052")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700000E")]
			public virtual string Name
			{
				[Address(RVA = "0x1B21E38", Offset = "0x1B21E38", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000051")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B21DA8", Offset = "0x1B21DA8", Length = "0x70")]
			[Token(Token = "0x6000055")]
			public YProperty() { }

			[Address(RVA = "0x1B21E40", Offset = "0x1B21E40", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000052")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B21E38", Offset = "0x1B21E38", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000051")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B21E48", Offset = "0x1B21E48", Length = "0x8")]
			[Token(Token = "0x6000053")]
			public virtual Repeat GetValue(ref BackgroundRepeat container) { }

			[Address(RVA = "0x1B21E50", Offset = "0x1B21E50", Length = "0x8")]
			[Token(Token = "0x6000054")]
			public virtual void SetValue(ref BackgroundRepeat container, Repeat value) { }

		}


		[Address(RVA = "0x1B21C48", Offset = "0x1B21C48", Length = "0xF0")]
		[Token(Token = "0x600004B")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001E")]
	public Repeat x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400001F")]
	public Repeat y; //Field offset: 0x4

	[Address(RVA = "0x1B215DC", Offset = "0x1B215DC", Length = "0x8")]
	[Token(Token = "0x6000043")]
	public BackgroundRepeat(Repeat repeatX, Repeat repeatY) { }

	[Address(RVA = "0x1B21AA4", Offset = "0x1B21AA4", Length = "0x88")]
	[Token(Token = "0x6000045")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B21B2C", Offset = "0x1B21B2C", Length = "0x28")]
	[Token(Token = "0x6000046")]
	public override bool Equals(BackgroundRepeat other) { }

	[Address(RVA = "0x1B21B54", Offset = "0x1B21B54", Length = "0x48")]
	[Token(Token = "0x6000047")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B21A9C", Offset = "0x1B21A9C", Length = "0x8")]
	[Token(Token = "0x6000044")]
	internal static BackgroundRepeat Initial() { }

	[Address(RVA = "0x1B21A60", Offset = "0x1B21A60", Length = "0xC")]
	[Token(Token = "0x6000048")]
	public static bool op_Equality(BackgroundRepeat style1, BackgroundRepeat style2) { }

	[Address(RVA = "0x1B21B9C", Offset = "0x1B21B9C", Length = "0xC")]
	[Token(Token = "0x6000049")]
	public static bool op_Inequality(BackgroundRepeat style1, BackgroundRepeat style2) { }

	[Address(RVA = "0x1B21BA8", Offset = "0x1B21BA8", Length = "0xA0")]
	[Token(Token = "0x600004A")]
	public virtual string ToString() { }

}

