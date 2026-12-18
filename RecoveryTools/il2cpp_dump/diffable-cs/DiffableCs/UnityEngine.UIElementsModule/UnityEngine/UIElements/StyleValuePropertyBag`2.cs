namespace UnityEngine.UIElements;

[Token(Token = "0x20003E7")]
internal class StyleValuePropertyBag : ContainerPropertyBag<TContainer>
{
	[Token(Token = "0x20003E9")]
	private class KeywordProperty : Property<TContainer, StyleKeyword>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CE2")]
		private readonly string <Name>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CE3")]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x1700084C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x100B840", Offset = "0x100B840", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E12")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700084B")]
		public virtual string Name
		{
			[Address(RVA = "0x100B838", Offset = "0x100B838", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E11")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x100BA1C", Offset = "0x100BA1C", Length = "0x68")]
		[Token(Token = "0x6001E15")]
		public KeywordProperty() { }

		[Address(RVA = "0x100B840", Offset = "0x100B840", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001E12")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x100B838", Offset = "0x100B838", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001E11")]
		public virtual string get_Name() { }

		[Address(RVA = "0x100B848", Offset = "0x100B848", Length = "0xE0")]
		[Token(Token = "0x6001E13")]
		public virtual StyleKeyword GetValue(ref TContainer container) { }

		[Address(RVA = "0x100B928", Offset = "0x100B928", Length = "0xF4")]
		[Token(Token = "0x6001E14")]
		public virtual void SetValue(ref TContainer container, StyleKeyword value) { }

	}

	[Token(Token = "0x20003E8")]
	private class ValueProperty : Property<TContainer, TValue>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CE0")]
		private readonly string <Name>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CE1")]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x1700084A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x108A1EC", Offset = "0x108A1EC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E0D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000849")]
		public virtual string Name
		{
			[Address(RVA = "0x108A1E4", Offset = "0x108A1E4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001E0C")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x108A460", Offset = "0x108A460", Length = "0x68")]
		[Token(Token = "0x6001E10")]
		public ValueProperty() { }

		[Address(RVA = "0x108A1EC", Offset = "0x108A1EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001E0D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x108A1E4", Offset = "0x108A1E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001E0C")]
		public virtual string get_Name() { }

		[Address(RVA = "0x108A1F4", Offset = "0x108A1F4", Length = "0x120")]
		[Token(Token = "0x6001E0E")]
		public virtual TValue GetValue(ref TContainer container) { }

		[Address(RVA = "0x108A314", Offset = "0x108A314", Length = "0x14C")]
		[Token(Token = "0x6001E0F")]
		public virtual void SetValue(ref TContainer container, TValue value) { }

	}


	[Address(RVA = "0x106021C", Offset = "0x106021C", Length = "0x100")]
	[Token(Token = "0x6001E0B")]
	public StyleValuePropertyBag`2() { }

}

