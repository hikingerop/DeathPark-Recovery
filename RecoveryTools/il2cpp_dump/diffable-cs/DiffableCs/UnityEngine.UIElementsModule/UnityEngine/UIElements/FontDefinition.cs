namespace UnityEngine.UIElements;

[Token(Token = "0x20002D6")]
public struct FontDefinition : IEquatable<FontDefinition>
{
	[Token(Token = "0x20002D7")]
	public class PropertyBag : ContainerPropertyBag<FontDefinition>
	{
		[Token(Token = "0x20002D9")]
		private class FontAssetProperty : Property<FontDefinition, FontAsset>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B79")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B7A")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000419")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CCCD10", Offset = "0x1CCCD10", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001455")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000418")]
			public virtual string Name
			{
				[Address(RVA = "0x1CCCD08", Offset = "0x1CCCD08", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001454")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CCCC74", Offset = "0x1CCCC74", Length = "0x70")]
			[Token(Token = "0x6001458")]
			public FontAssetProperty() { }

			[Address(RVA = "0x1CCCD10", Offset = "0x1CCCD10", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001455")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CCCD08", Offset = "0x1CCCD08", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001454")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CCCD18", Offset = "0x1CCCD18", Length = "0x8")]
			[Token(Token = "0x6001456")]
			public virtual FontAsset GetValue(ref FontDefinition container) { }

			[Address(RVA = "0x1CCCD20", Offset = "0x1CCCD20", Length = "0xC")]
			[Token(Token = "0x6001457")]
			public virtual void SetValue(ref FontDefinition container, FontAsset value) { }

		}

		[Token(Token = "0x20002D8")]
		private class FontProperty : Property<FontDefinition, Font>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B77")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B78")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000417")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CCCCEC", Offset = "0x1CCCCEC", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001450")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000416")]
			public virtual string Name
			{
				[Address(RVA = "0x1CCCCE4", Offset = "0x1CCCCE4", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600144F")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CCCC04", Offset = "0x1CCCC04", Length = "0x70")]
			[Token(Token = "0x6001453")]
			public FontProperty() { }

			[Address(RVA = "0x1CCCCEC", Offset = "0x1CCCCEC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001450")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CCCCE4", Offset = "0x1CCCCE4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600144F")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CCCCF4", Offset = "0x1CCCCF4", Length = "0x8")]
			[Token(Token = "0x6001451")]
			public virtual Font GetValue(ref FontDefinition container) { }

			[Address(RVA = "0x1CCCCFC", Offset = "0x1CCCCFC", Length = "0xC")]
			[Token(Token = "0x6001452")]
			public virtual void SetValue(ref FontDefinition container, Font value) { }

		}


		[Address(RVA = "0x1CCCAF8", Offset = "0x1CCCAF8", Length = "0x10C")]
		[Token(Token = "0x600144E")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B75")]
	private Font m_Font; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B76")]
	private FontAsset m_FontAsset; //Field offset: 0x8

	[Token(Token = "0x17000414")]
	public Font font
	{
		[Address(RVA = "0x1CCC4CC", Offset = "0x1CCC4CC", Length = "0x8")]
		[Token(Token = "0x6001440")]
		 get { } //Length: 8
		[Address(RVA = "0x1CCC4D4", Offset = "0x1CCC4D4", Length = "0xE4")]
		[Token(Token = "0x6001441")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000415")]
	public FontAsset fontAsset
	{
		[Address(RVA = "0x1CCC5B8", Offset = "0x1CCC5B8", Length = "0x8")]
		[Token(Token = "0x6001442")]
		 get { } //Length: 8
		[Address(RVA = "0x1CCC5C0", Offset = "0x1CCC5C0", Length = "0xE4")]
		[Token(Token = "0x6001443")]
		 set { } //Length: 228
	}

	[Address(RVA = "0x1CCC8F8", Offset = "0x1CCC8F8", Length = "0x48")]
	[Token(Token = "0x6001449")]
	public override bool Equals(FontDefinition other) { }

	[Address(RVA = "0x1CCC940", Offset = "0x1CCC940", Length = "0x7C")]
	[Token(Token = "0x600144A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1CCC6A4", Offset = "0x1CCC6A4", Length = "0x8")]
	[Token(Token = "0x6001444")]
	public static FontDefinition FromFont(Font f) { }

	[Address(RVA = "0x1CCC6B8", Offset = "0x1CCC6B8", Length = "0x118")]
	[Token(Token = "0x6001446")]
	internal static FontDefinition FromObject(object obj) { }

	[Address(RVA = "0x1CCC6AC", Offset = "0x1CCC6AC", Length = "0xC")]
	[Token(Token = "0x6001445")]
	public static FontDefinition FromSDFFont(FontAsset f) { }

	[Address(RVA = "0x1CCC4CC", Offset = "0x1CCC4CC", Length = "0x8")]
	[Token(Token = "0x6001440")]
	public Font get_font() { }

	[Address(RVA = "0x1CCC5B8", Offset = "0x1CCC5B8", Length = "0x8")]
	[Token(Token = "0x6001442")]
	public FontAsset get_fontAsset() { }

	[Address(RVA = "0x1CCC9BC", Offset = "0x1CCC9BC", Length = "0xE0")]
	[Token(Token = "0x600144B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1CCC7D0", Offset = "0x1CCC7D0", Length = "0x98")]
	[Token(Token = "0x6001447")]
	internal bool IsEmpty() { }

	[Address(RVA = "0x1CCCA9C", Offset = "0x1CCCA9C", Length = "0x2C")]
	[Token(Token = "0x600144C")]
	public static bool op_Equality(FontDefinition left, FontDefinition right) { }

	[Address(RVA = "0x1CCCAC8", Offset = "0x1CCCAC8", Length = "0x30")]
	[Token(Token = "0x600144D")]
	public static bool op_Inequality(FontDefinition left, FontDefinition right) { }

	[Address(RVA = "0x1CCC4D4", Offset = "0x1CCC4D4", Length = "0xE4")]
	[Token(Token = "0x6001441")]
	public void set_font(Font value) { }

	[Address(RVA = "0x1CCC5C0", Offset = "0x1CCC5C0", Length = "0xE4")]
	[Token(Token = "0x6001443")]
	public void set_fontAsset(FontAsset value) { }

	[Address(RVA = "0x1CCC868", Offset = "0x1CCC868", Length = "0x90")]
	[Token(Token = "0x6001448")]
	public virtual string ToString() { }

}

