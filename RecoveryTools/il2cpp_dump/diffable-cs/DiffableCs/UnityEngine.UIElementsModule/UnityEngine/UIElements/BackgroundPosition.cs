namespace UnityEngine.UIElements;

[Token(Token = "0x200000A")]
public struct BackgroundPosition : IEquatable<BackgroundPosition>
{
	[Token(Token = "0x200000B")]
	public class PropertyBag : ContainerPropertyBag<BackgroundPosition>
	{
		[Token(Token = "0x200000C")]
		private class KeywordProperty : Property<BackgroundPosition, BackgroundPositionKeyword>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400001A")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400001B")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000009")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B2159C", Offset = "0x1B2159C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000036")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000008")]
			public virtual string Name
			{
				[Address(RVA = "0x1B21594", Offset = "0x1B21594", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000035")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B214B4", Offset = "0x1B214B4", Length = "0x70")]
			[Token(Token = "0x6000039")]
			public KeywordProperty() { }

			[Address(RVA = "0x1B2159C", Offset = "0x1B2159C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000036")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B21594", Offset = "0x1B21594", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000035")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B215A4", Offset = "0x1B215A4", Length = "0x8")]
			[Token(Token = "0x6000037")]
			public virtual BackgroundPositionKeyword GetValue(ref BackgroundPosition container) { }

			[Address(RVA = "0x1B215AC", Offset = "0x1B215AC", Length = "0x8")]
			[Token(Token = "0x6000038")]
			public virtual void SetValue(ref BackgroundPosition container, BackgroundPositionKeyword value) { }

		}

		[Token(Token = "0x200000D")]
		private class OffsetProperty : Property<BackgroundPosition, Length>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400001C")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400001D")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x1700000B")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B215BC", Offset = "0x1B215BC", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600003B")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700000A")]
			public virtual string Name
			{
				[Address(RVA = "0x1B215B4", Offset = "0x1B215B4", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600003A")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B21524", Offset = "0x1B21524", Length = "0x70")]
			[Token(Token = "0x600003E")]
			public OffsetProperty() { }

			[Address(RVA = "0x1B215BC", Offset = "0x1B215BC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600003B")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B215B4", Offset = "0x1B215B4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600003A")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B215C4", Offset = "0x1B215C4", Length = "0x8")]
			[Token(Token = "0x600003C")]
			public virtual Length GetValue(ref BackgroundPosition container) { }

			[Address(RVA = "0x1B215CC", Offset = "0x1B215CC", Length = "0x8")]
			[Token(Token = "0x600003D")]
			public virtual void SetValue(ref BackgroundPosition container, Length value) { }

		}


		[Address(RVA = "0x1B213A8", Offset = "0x1B213A8", Length = "0x10C")]
		[Token(Token = "0x6000034")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000018")]
	public BackgroundPositionKeyword keyword; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000019")]
	public Length offset; //Field offset: 0x4

	[Address(RVA = "0x1B21060", Offset = "0x1B21060", Length = "0x38")]
	[Token(Token = "0x600002B")]
	public BackgroundPosition(BackgroundPositionKeyword keyword) { }

	[Address(RVA = "0x1B21098", Offset = "0x1B21098", Length = "0xC")]
	[Token(Token = "0x600002C")]
	public BackgroundPosition(BackgroundPositionKeyword keyword, Length offset) { }

	[Address(RVA = "0x1B2110C", Offset = "0x1B2110C", Length = "0xA0")]
	[Token(Token = "0x600002E")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B211AC", Offset = "0x1B211AC", Length = "0x54")]
	[Token(Token = "0x600002F")]
	public override bool Equals(BackgroundPosition other) { }

	[Address(RVA = "0x1B21200", Offset = "0x1B21200", Length = "0x48")]
	[Token(Token = "0x6000030")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B210A4", Offset = "0x1B210A4", Length = "0x34")]
	[Token(Token = "0x600002D")]
	internal static BackgroundPosition Initial() { }

	[Address(RVA = "0x1B21248", Offset = "0x1B21248", Length = "0x50")]
	[Token(Token = "0x6000031")]
	public static bool op_Equality(BackgroundPosition style1, BackgroundPosition style2) { }

	[Address(RVA = "0x1B21298", Offset = "0x1B21298", Length = "0x54")]
	[Token(Token = "0x6000032")]
	public static bool op_Inequality(BackgroundPosition style1, BackgroundPosition style2) { }

	[Address(RVA = "0x1B212EC", Offset = "0x1B212EC", Length = "0xBC")]
	[Token(Token = "0x6000033")]
	public virtual string ToString() { }

}

