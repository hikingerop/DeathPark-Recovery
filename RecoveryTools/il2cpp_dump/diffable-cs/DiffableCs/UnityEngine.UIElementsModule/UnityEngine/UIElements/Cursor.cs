namespace UnityEngine.UIElements;

[Token(Token = "0x200017A")]
public struct Cursor : IEquatable<Cursor>
{
	[Token(Token = "0x200017B")]
	public class PropertyBag : ContainerPropertyBag<Cursor>
	{
		[Token(Token = "0x200017E")]
		private class DefaultCursorIdProperty : Property<Cursor, Int32>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400074C")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400074D")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170001FB")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1C6F0B0", Offset = "0x1C6F0B0", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000B59")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170001FA")]
			public virtual string Name
			{
				[Address(RVA = "0x1C6F0A8", Offset = "0x1C6F0A8", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000B58")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1C6EFF8", Offset = "0x1C6EFF8", Length = "0x70")]
			[Token(Token = "0x6000B5C")]
			public DefaultCursorIdProperty() { }

			[Address(RVA = "0x1C6F0B0", Offset = "0x1C6F0B0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000B59")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1C6F0A8", Offset = "0x1C6F0A8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000B58")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1C6F0B8", Offset = "0x1C6F0B8", Length = "0x8")]
			[Token(Token = "0x6000B5A")]
			public virtual int GetValue(ref Cursor container) { }

			[Address(RVA = "0x1C6F0C0", Offset = "0x1C6F0C0", Length = "0x8")]
			[Token(Token = "0x6000B5B")]
			public virtual void SetValue(ref Cursor container, int value) { }

		}

		[Token(Token = "0x200017D")]
		private class HotspotProperty : Property<Cursor, Vector2>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400074A")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400074B")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170001F9")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1C6F090", Offset = "0x1C6F090", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000B54")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170001F8")]
			public virtual string Name
			{
				[Address(RVA = "0x1C6F088", Offset = "0x1C6F088", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000B53")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1C6EF88", Offset = "0x1C6EF88", Length = "0x70")]
			[Token(Token = "0x6000B57")]
			public HotspotProperty() { }

			[Address(RVA = "0x1C6F090", Offset = "0x1C6F090", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000B54")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1C6F088", Offset = "0x1C6F088", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000B53")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1C6F098", Offset = "0x1C6F098", Length = "0x8")]
			[Token(Token = "0x6000B55")]
			public virtual Vector2 GetValue(ref Cursor container) { }

			[Address(RVA = "0x1C6F0A0", Offset = "0x1C6F0A0", Length = "0x8")]
			[Token(Token = "0x6000B56")]
			public virtual void SetValue(ref Cursor container, Vector2 value) { }

		}

		[Token(Token = "0x200017C")]
		private class TextureProperty : Property<Cursor, Texture2D>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000748")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000749")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x170001F7")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1C6F070", Offset = "0x1C6F070", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000B4F")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170001F6")]
			public virtual string Name
			{
				[Address(RVA = "0x1C6F068", Offset = "0x1C6F068", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6000B4E")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1C6EF18", Offset = "0x1C6EF18", Length = "0x70")]
			[Token(Token = "0x6000B52")]
			public TextureProperty() { }

			[Address(RVA = "0x1C6F070", Offset = "0x1C6F070", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000B4F")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1C6F068", Offset = "0x1C6F068", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000B4E")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1C6F078", Offset = "0x1C6F078", Length = "0x8")]
			[Token(Token = "0x6000B50")]
			public virtual Texture2D GetValue(ref Cursor container) { }

			[Address(RVA = "0x1C6F080", Offset = "0x1C6F080", Length = "0x8")]
			[Token(Token = "0x6000B51")]
			public virtual void SetValue(ref Cursor container, Texture2D value) { }

		}


		[Address(RVA = "0x1C6EDBC", Offset = "0x1C6EDBC", Length = "0x15C")]
		[Token(Token = "0x6000B4D")]
		public PropertyBag() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000745")]
	private Texture2D <texture>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000746")]
	private Vector2 <hotspot>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000747")]
	private int <defaultCursorId>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170001F5")]
	internal int defaultCursorId
	{
		[Address(RVA = "0x1C6EAD8", Offset = "0x1C6EAD8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B46")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C6EAE0", Offset = "0x1C6EAE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B47")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001F4")]
	public Vector2 hotspot
	{
		[Address(RVA = "0x1C6EAC8", Offset = "0x1C6EAC8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B44")]
		 get { } //Length: 8
		[Address(RVA = "0x1C6EAD0", Offset = "0x1C6EAD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B45")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001F3")]
	public Texture2D texture
	{
		[Address(RVA = "0x1C6EAB8", Offset = "0x1C6EAB8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B42")]
		 get { } //Length: 8
		[Address(RVA = "0x1C6EAC0", Offset = "0x1C6EAC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B43")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C6EAE8", Offset = "0x1C6EAE8", Length = "0x90")]
	[Token(Token = "0x6000B48")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1C6EB78", Offset = "0x1C6EB78", Length = "0xB0")]
	[Token(Token = "0x6000B49")]
	public override bool Equals(Cursor other) { }

	[Address(RVA = "0x1C6EAD8", Offset = "0x1C6EAD8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B46")]
	internal int get_defaultCursorId() { }

	[Address(RVA = "0x1C6EAC8", Offset = "0x1C6EAC8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B44")]
	public Vector2 get_hotspot() { }

	[Address(RVA = "0x1C6EAB8", Offset = "0x1C6EAB8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B42")]
	public Texture2D get_texture() { }

	[Address(RVA = "0x1C6EC28", Offset = "0x1C6EC28", Length = "0xD8")]
	[Token(Token = "0x6000B4A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1C6ED00", Offset = "0x1C6ED00", Length = "0x30")]
	[Token(Token = "0x6000B4B")]
	public static bool op_Equality(Cursor style1, Cursor style2) { }

	[Address(RVA = "0x1C6EAE0", Offset = "0x1C6EAE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B47")]
	internal void set_defaultCursorId(int value) { }

	[Address(RVA = "0x1C6EAD0", Offset = "0x1C6EAD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B45")]
	public void set_hotspot(Vector2 value) { }

	[Address(RVA = "0x1C6EAC0", Offset = "0x1C6EAC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B43")]
	public void set_texture(Texture2D value) { }

	[Address(RVA = "0x1C6ED30", Offset = "0x1C6ED30", Length = "0x8C")]
	[Token(Token = "0x6000B4C")]
	public virtual string ToString() { }

}

