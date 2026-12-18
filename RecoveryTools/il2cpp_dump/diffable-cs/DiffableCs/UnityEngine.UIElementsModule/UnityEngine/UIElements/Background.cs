namespace UnityEngine.UIElements;

[Token(Token = "0x20002C6")]
public struct Background : IEquatable<Background>
{
	[Token(Token = "0x20002C7")]
	public class PropertyBag : ContainerPropertyBag<Background>
	{
		[Token(Token = "0x20002CA")]
		private class RenderTextureProperty : Property<Background, RenderTexture>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B2E")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B2F")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170003B7")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CCA3E0", Offset = "0x1CCA3E0", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600136B")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170003B6")]
			public virtual string Name
			{
				[Address(RVA = "0x1CCA3D8", Offset = "0x1CCA3D8", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600136A")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CCA2B0", Offset = "0x1CCA2B0", Length = "0x70")]
			[Token(Token = "0x600136E")]
			public RenderTextureProperty() { }

			[Address(RVA = "0x1CCA3E0", Offset = "0x1CCA3E0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600136B")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CCA3D8", Offset = "0x1CCA3D8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600136A")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CCA3E8", Offset = "0x1CCA3E8", Length = "0x8")]
			[Token(Token = "0x600136C")]
			public virtual RenderTexture GetValue(ref Background container) { }

			[Address(RVA = "0x1CCA3F0", Offset = "0x1CCA3F0", Length = "0xC")]
			[Token(Token = "0x600136D")]
			public virtual void SetValue(ref Background container, RenderTexture value) { }

		}

		[Token(Token = "0x20002C9")]
		private class SpriteProperty : Property<Background, Sprite>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B2C")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B2D")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170003B5")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CCA3BC", Offset = "0x1CCA3BC", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001366")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170003B4")]
			public virtual string Name
			{
				[Address(RVA = "0x1CCA3B4", Offset = "0x1CCA3B4", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001365")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CCA240", Offset = "0x1CCA240", Length = "0x70")]
			[Token(Token = "0x6001369")]
			public SpriteProperty() { }

			[Address(RVA = "0x1CCA3BC", Offset = "0x1CCA3BC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001366")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CCA3B4", Offset = "0x1CCA3B4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001365")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CCA3C4", Offset = "0x1CCA3C4", Length = "0x8")]
			[Token(Token = "0x6001367")]
			public virtual Sprite GetValue(ref Background container) { }

			[Address(RVA = "0x1CCA3CC", Offset = "0x1CCA3CC", Length = "0xC")]
			[Token(Token = "0x6001368")]
			public virtual void SetValue(ref Background container, Sprite value) { }

		}

		[Token(Token = "0x20002C8")]
		private class TextureProperty : Property<Background, Texture2D>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B2A")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B2B")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170003B3")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CCA398", Offset = "0x1CCA398", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001361")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170003B2")]
			public virtual string Name
			{
				[Address(RVA = "0x1CCA390", Offset = "0x1CCA390", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001360")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CCA1D0", Offset = "0x1CCA1D0", Length = "0x70")]
			[Token(Token = "0x6001364")]
			public TextureProperty() { }

			[Address(RVA = "0x1CCA398", Offset = "0x1CCA398", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001361")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CCA390", Offset = "0x1CCA390", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001360")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CCA3A0", Offset = "0x1CCA3A0", Length = "0x8")]
			[Token(Token = "0x6001362")]
			public virtual Texture2D GetValue(ref Background container) { }

			[Address(RVA = "0x1CCA3A8", Offset = "0x1CCA3A8", Length = "0xC")]
			[Token(Token = "0x6001363")]
			public virtual void SetValue(ref Background container, Texture2D value) { }

		}

		[Token(Token = "0x20002CB")]
		private class VectorImageProperty : Property<Background, VectorImage>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B30")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B31")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170003B9")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1CCA404", Offset = "0x1CCA404", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001370")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170003B8")]
			public virtual string Name
			{
				[Address(RVA = "0x1CCA3FC", Offset = "0x1CCA3FC", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x600136F")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1CCA320", Offset = "0x1CCA320", Length = "0x70")]
			[Token(Token = "0x6001373")]
			public VectorImageProperty() { }

			[Address(RVA = "0x1CCA404", Offset = "0x1CCA404", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001370")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1CCA3FC", Offset = "0x1CCA3FC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600136F")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1CCA40C", Offset = "0x1CCA40C", Length = "0x8")]
			[Token(Token = "0x6001371")]
			public virtual VectorImage GetValue(ref Background container) { }

			[Address(RVA = "0x1CCA414", Offset = "0x1CCA414", Length = "0xC")]
			[Token(Token = "0x6001372")]
			public virtual void SetValue(ref Background container, VectorImage value) { }

		}


		[Address(RVA = "0x1CCA024", Offset = "0x1CCA024", Length = "0x1AC")]
		[Token(Token = "0x600135F")]
		public PropertyBag() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B26")]
	private Texture2D m_Texture; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B27")]
	private Sprite m_Sprite; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B28")]
	private RenderTexture m_RenderTexture; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B29")]
	private VectorImage m_VectorImage; //Field offset: 0x18

	[Token(Token = "0x170003B0")]
	public RenderTexture renderTexture
	{
		[Address(RVA = "0x1CC9724", Offset = "0x1CC9724", Length = "0x8")]
		[Token(Token = "0x600134E")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC972C", Offset = "0x1CC972C", Length = "0x7C")]
		[Token(Token = "0x600134F")]
		 set { } //Length: 124
	}

	[Token(Token = "0x170003AF")]
	public Sprite sprite
	{
		[Address(RVA = "0x1CC96A0", Offset = "0x1CC96A0", Length = "0x8")]
		[Token(Token = "0x600134C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC96A8", Offset = "0x1CC96A8", Length = "0x7C")]
		[Token(Token = "0x600134D")]
		 set { } //Length: 124
	}

	[Token(Token = "0x170003AE")]
	public Texture2D texture
	{
		[Address(RVA = "0x1CC961C", Offset = "0x1CC961C", Length = "0x8")]
		[Token(Token = "0x600134A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC9624", Offset = "0x1CC9624", Length = "0x7C")]
		[Token(Token = "0x600134B")]
		 set { } //Length: 124
	}

	[Token(Token = "0x170003B1")]
	public VectorImage vectorImage
	{
		[Address(RVA = "0x1CC8108", Offset = "0x1CC8108", Length = "0x8")]
		[Token(Token = "0x6001350")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC97A8", Offset = "0x1CC97A8", Length = "0x7C")]
		[Token(Token = "0x6001351")]
		 set { } //Length: 124
	}

	[Address(RVA = "0x1CC9DC4", Offset = "0x1CC9DC4", Length = "0x90")]
	[Token(Token = "0x600135C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1CC9D90", Offset = "0x1CC9D90", Length = "0x34")]
	[Token(Token = "0x600135B")]
	public override bool Equals(Background other) { }

	[Address(RVA = "0x1CC98F4", Offset = "0x1CC98F4", Length = "0x240")]
	[Token(Token = "0x6001356")]
	internal static Background FromObject(object obj) { }

	[Address(RVA = "0x1CC9858", Offset = "0x1CC9858", Length = "0x34")]
	[Token(Token = "0x6001353")]
	public static Background FromRenderTexture(RenderTexture rt) { }

	[Address(RVA = "0x1CC988C", Offset = "0x1CC988C", Length = "0x34")]
	[Token(Token = "0x6001354")]
	public static Background FromSprite(Sprite s) { }

	[Address(RVA = "0x1CC9824", Offset = "0x1CC9824", Length = "0x34")]
	[Token(Token = "0x6001352")]
	public static Background FromTexture2D(Texture2D t) { }

	[Address(RVA = "0x1CC98C0", Offset = "0x1CC98C0", Length = "0x34")]
	[Token(Token = "0x6001355")]
	public static Background FromVectorImage(VectorImage vi) { }

	[Address(RVA = "0x1CC9724", Offset = "0x1CC9724", Length = "0x8")]
	[Token(Token = "0x600134E")]
	public RenderTexture get_renderTexture() { }

	[Address(RVA = "0x1CC96A0", Offset = "0x1CC96A0", Length = "0x8")]
	[Token(Token = "0x600134C")]
	public Sprite get_sprite() { }

	[Address(RVA = "0x1CC961C", Offset = "0x1CC961C", Length = "0x8")]
	[Token(Token = "0x600134A")]
	public Texture2D get_texture() { }

	[Address(RVA = "0x1CC8108", Offset = "0x1CC8108", Length = "0x8")]
	[Token(Token = "0x6001350")]
	public VectorImage get_vectorImage() { }

	[Address(RVA = "0x1CC9E54", Offset = "0x1CC9E54", Length = "0x98")]
	[Token(Token = "0x600135D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1CC9B34", Offset = "0x1CC9B34", Length = "0xE8")]
	[Token(Token = "0x6001357")]
	public bool IsEmpty() { }

	[Address(RVA = "0x1CC9C1C", Offset = "0x1CC9C1C", Length = "0x108")]
	[Token(Token = "0x6001358")]
	public static bool op_Equality(Background lhs, Background rhs) { }

	[Address(RVA = "0x1CC9D5C", Offset = "0x1CC9D5C", Length = "0x34")]
	[Token(Token = "0x600135A")]
	public static Background op_Implicit(Texture2D v) { }

	[Address(RVA = "0x1CC9D24", Offset = "0x1CC9D24", Length = "0x38")]
	[Token(Token = "0x6001359")]
	public static bool op_Inequality(Background lhs, Background rhs) { }

	[Address(RVA = "0x1CC972C", Offset = "0x1CC972C", Length = "0x7C")]
	[Token(Token = "0x600134F")]
	public void set_renderTexture(RenderTexture value) { }

	[Address(RVA = "0x1CC96A8", Offset = "0x1CC96A8", Length = "0x7C")]
	[Token(Token = "0x600134D")]
	public void set_sprite(Sprite value) { }

	[Address(RVA = "0x1CC9624", Offset = "0x1CC9624", Length = "0x7C")]
	[Token(Token = "0x600134B")]
	public void set_texture(Texture2D value) { }

	[Address(RVA = "0x1CC97A8", Offset = "0x1CC97A8", Length = "0x7C")]
	[Token(Token = "0x6001351")]
	public void set_vectorImage(VectorImage value) { }

	[Address(RVA = "0x1CC9EEC", Offset = "0x1CC9EEC", Length = "0x138")]
	[Token(Token = "0x600135E")]
	public virtual string ToString() { }

}

