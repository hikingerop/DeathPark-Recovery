namespace UnityEngine.UIElements;

[Token(Token = "0x2000466")]
public struct TextShadow : IEquatable<TextShadow>
{
	[Token(Token = "0x2000467")]
	public class PropertyBag : ContainerPropertyBag<TextShadow>
	{
		[Token(Token = "0x2000469")]
		private class BlurRadiusProperty : Property<TextShadow, Single>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000EE1")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000EE2")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000905")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1BA3160", Offset = "0x1BA3160", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6002171")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000904")]
			public virtual string Name
			{
				[Address(RVA = "0x1BA3158", Offset = "0x1BA3158", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6002170")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1BA3058", Offset = "0x1BA3058", Length = "0x70")]
			[Token(Token = "0x6002174")]
			public BlurRadiusProperty() { }

			[Address(RVA = "0x1BA3160", Offset = "0x1BA3160", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002171")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1BA3158", Offset = "0x1BA3158", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002170")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1BA3168", Offset = "0x1BA3168", Length = "0x8")]
			[Token(Token = "0x6002172")]
			public virtual float GetValue(ref TextShadow container) { }

			[Address(RVA = "0x1BA3170", Offset = "0x1BA3170", Length = "0x8")]
			[Token(Token = "0x6002173")]
			public virtual void SetValue(ref TextShadow container, float value) { }

		}

		[Token(Token = "0x200046A")]
		private class ColorProperty : Property<TextShadow, Color>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000EE3")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000EE4")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000907")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1BA3180", Offset = "0x1BA3180", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6002176")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000906")]
			public virtual string Name
			{
				[Address(RVA = "0x1BA3178", Offset = "0x1BA3178", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6002175")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1BA30C8", Offset = "0x1BA30C8", Length = "0x70")]
			[Token(Token = "0x6002179")]
			public ColorProperty() { }

			[Address(RVA = "0x1BA3180", Offset = "0x1BA3180", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002176")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1BA3178", Offset = "0x1BA3178", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002175")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1BA3188", Offset = "0x1BA3188", Length = "0xC")]
			[Token(Token = "0x6002177")]
			public virtual Color GetValue(ref TextShadow container) { }

			[Address(RVA = "0x1BA3194", Offset = "0x1BA3194", Length = "0xC")]
			[Token(Token = "0x6002178")]
			public virtual void SetValue(ref TextShadow container, Color value) { }

		}

		[Token(Token = "0x2000468")]
		private class OffsetProperty : Property<TextShadow, Vector2>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000EDF")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000EE0")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000903")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1BA3140", Offset = "0x1BA3140", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600216C")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000902")]
			public virtual string Name
			{
				[Address(RVA = "0x1BA3138", Offset = "0x1BA3138", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600216B")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1BA2FE8", Offset = "0x1BA2FE8", Length = "0x70")]
			[Token(Token = "0x600216F")]
			public OffsetProperty() { }

			[Address(RVA = "0x1BA3140", Offset = "0x1BA3140", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600216C")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1BA3138", Offset = "0x1BA3138", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600216B")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1BA3148", Offset = "0x1BA3148", Length = "0x8")]
			[Token(Token = "0x600216D")]
			public virtual Vector2 GetValue(ref TextShadow container) { }

			[Address(RVA = "0x1BA3150", Offset = "0x1BA3150", Length = "0x8")]
			[Token(Token = "0x600216E")]
			public virtual void SetValue(ref TextShadow container, Vector2 value) { }

		}


		[Address(RVA = "0x1BA2E8C", Offset = "0x1BA2E8C", Length = "0x15C")]
		[Token(Token = "0x600216A")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000EDC")]
	public Vector2 offset; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000EDD")]
	public float blurRadius; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000EDE")]
	public Color color; //Field offset: 0xC

	[Address(RVA = "0x1BA2B08", Offset = "0x1BA2B08", Length = "0x90")]
	[Token(Token = "0x6002163")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BA2B98", Offset = "0x1BA2B98", Length = "0x7C")]
	[Token(Token = "0x6002164")]
	public override bool Equals(TextShadow other) { }

	[Address(RVA = "0x1BA2C14", Offset = "0x1BA2C14", Length = "0xD0")]
	[Token(Token = "0x6002165")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1BA2E3C", Offset = "0x1BA2E3C", Length = "0x50")]
	[Token(Token = "0x6002169")]
	internal static TextShadow LerpUnclamped(TextShadow a, TextShadow b, float t) { }

	[Address(RVA = "0x1BA2CE4", Offset = "0x1BA2CE4", Length = "0x30")]
	[Token(Token = "0x6002166")]
	public static bool op_Equality(TextShadow style1, TextShadow style2) { }

	[Address(RVA = "0x1BA2D14", Offset = "0x1BA2D14", Length = "0x48")]
	[Token(Token = "0x6002167")]
	public static bool op_Inequality(TextShadow style1, TextShadow style2) { }

	[Address(RVA = "0x1BA2D5C", Offset = "0x1BA2D5C", Length = "0xE0")]
	[Token(Token = "0x6002168")]
	public virtual string ToString() { }

}

