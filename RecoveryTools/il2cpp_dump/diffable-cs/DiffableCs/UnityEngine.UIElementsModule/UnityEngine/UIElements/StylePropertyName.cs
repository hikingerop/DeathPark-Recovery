namespace UnityEngine.UIElements;

[Token(Token = "0x200042C")]
public struct StylePropertyName : IEquatable<StylePropertyName>
{
	[Token(Token = "0x200042D")]
	public class PropertyBag : ContainerPropertyBag<StylePropertyName>
	{
		[Token(Token = "0x200042E")]
		private class IdProperty : Property<StylePropertyName, StylePropertyId>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000D9A")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000D9B")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x17000878")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B8A754", Offset = "0x1B8A754", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001F62")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000877")]
			public virtual string Name
			{
				[Address(RVA = "0x1B8A74C", Offset = "0x1B8A74C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001F61")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B8A664", Offset = "0x1B8A664", Length = "0x74")]
			[Token(Token = "0x6001F65")]
			public IdProperty() { }

			[Address(RVA = "0x1B8A754", Offset = "0x1B8A754", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F62")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B8A74C", Offset = "0x1B8A74C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F61")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B8A75C", Offset = "0x1B8A75C", Length = "0x8")]
			[Token(Token = "0x6001F63")]
			public virtual StylePropertyId GetValue(ref StylePropertyName container) { }

			[Address(RVA = "0x1B8A764", Offset = "0x1B8A764", Length = "0x4")]
			[Token(Token = "0x6001F64")]
			public virtual void SetValue(ref StylePropertyName container, StylePropertyId value) { }

		}

		[Token(Token = "0x200042F")]
		private class NameProperty : Property<StylePropertyName, String>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000D9C")]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000D9D")]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x1700087A")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1B8A770", Offset = "0x1B8A770", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001F67")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000879")]
			public virtual string Name
			{
				[Address(RVA = "0x1B8A768", Offset = "0x1B8A768", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x6001F66")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1B8A6D8", Offset = "0x1B8A6D8", Length = "0x74")]
			[Token(Token = "0x6001F6A")]
			public NameProperty() { }

			[Address(RVA = "0x1B8A770", Offset = "0x1B8A770", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F67")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1B8A768", Offset = "0x1B8A768", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F66")]
			public virtual string get_Name() { }

			[Address(RVA = "0x1B8A778", Offset = "0x1B8A778", Length = "0x8")]
			[Token(Token = "0x6001F68")]
			public virtual string GetValue(ref StylePropertyName container) { }

			[Address(RVA = "0x1B8A780", Offset = "0x1B8A780", Length = "0x4")]
			[Token(Token = "0x6001F69")]
			public virtual void SetValue(ref StylePropertyName container, string value) { }

		}


		[Address(RVA = "0x1B8A558", Offset = "0x1B8A558", Length = "0x10C")]
		[Token(Token = "0x6001F60")]
		public PropertyBag() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000D98")]
	private readonly StylePropertyId <id>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000D99")]
	private readonly string <name>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000875")]
	internal StylePropertyId id
	{
		[Address(RVA = "0x1B8A2EC", Offset = "0x1B8A2EC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6001F54")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000876")]
	private string name
	{
		[Address(RVA = "0x1B8A2F4", Offset = "0x1B8A2F4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6001F55")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1B8A39C", Offset = "0x1B8A39C", Length = "0xB8")]
	[Token(Token = "0x6001F57")]
	internal StylePropertyName(StylePropertyId stylePropertyId) { }

	[Address(RVA = "0x1B8A454", Offset = "0x1B8A454", Length = "0x34")]
	[Token(Token = "0x6001F58")]
	public StylePropertyName(string name) { }

	[Address(RVA = "0x1B8A4C8", Offset = "0x1B8A4C8", Length = "0x78")]
	[Token(Token = "0x6001F5D")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1B8A540", Offset = "0x1B8A540", Length = "0x10")]
	[Token(Token = "0x6001F5E")]
	public override bool Equals(StylePropertyName other) { }

	[Address(RVA = "0x1B8A2EC", Offset = "0x1B8A2EC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6001F54")]
	internal StylePropertyId get_id() { }

	[Address(RVA = "0x1B8A2F4", Offset = "0x1B8A2F4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6001F55")]
	private string get_name() { }

	[Address(RVA = "0x1B8A4C0", Offset = "0x1B8A4C0", Length = "0x8")]
	[Token(Token = "0x6001F5C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B8A488", Offset = "0x1B8A488", Length = "0xC")]
	[Token(Token = "0x6001F59")]
	public static bool op_Equality(StylePropertyName lhs, StylePropertyName rhs) { }

	[Address(RVA = "0x1B8A4A0", Offset = "0x1B8A4A0", Length = "0x20")]
	[Token(Token = "0x6001F5B")]
	public static StylePropertyName op_Implicit(string name) { }

	[Address(RVA = "0x1B8A494", Offset = "0x1B8A494", Length = "0xC")]
	[Token(Token = "0x6001F5A")]
	public static bool op_Inequality(StylePropertyName lhs, StylePropertyName rhs) { }

	[Address(RVA = "0x1B8A2FC", Offset = "0x1B8A2FC", Length = "0xA0")]
	[Token(Token = "0x6001F56")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static StylePropertyId StylePropertyIdFromString(string name) { }

	[Address(RVA = "0x1B8A550", Offset = "0x1B8A550", Length = "0x8")]
	[Token(Token = "0x6001F5F")]
	public virtual string ToString() { }

}

