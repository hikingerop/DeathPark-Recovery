namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000215")]
public class ObjectParameter : VolumeParameter<T>
{
	[CompilerGenerated]
	[Token(Token = "0x2000216")]
	private sealed class <>c
	{
		[Token(Token = "0x400096C")]
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[Token(Token = "0x400096D")]
		public static Func<FieldInfo, Boolean> <>9__9_0; //Field offset: 0x0
		[Token(Token = "0x400096E")]
		public static Func<FieldInfo, Int32> <>9__9_1; //Field offset: 0x0

		[Address(RVA = "0xF67B28", Offset = "0xF67B28", Length = "0xD8")]
		[Token(Token = "0x6000E84")]
		private static <>c() { }

		[Address(RVA = "0xF67C00", Offset = "0xF67C00", Length = "0x8")]
		[Token(Token = "0x6000E85")]
		public <>c() { }

		[Address(RVA = "0xF67C08", Offset = "0xF67C08", Length = "0xA4")]
		[Token(Token = "0x6000E86")]
		internal bool <set_value>b__9_0(FieldInfo t) { }

		[Address(RVA = "0xF67CAC", Offset = "0xF67CAC", Length = "0x24")]
		[Token(Token = "0x6000E87")]
		internal int <set_value>b__9_1(FieldInfo t) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400096B")]
	private ReadOnlyCollection<VolumeParameter> <parameters>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170001E0")]
	public virtual bool overrideState
	{
		[Address(RVA = "0x1025EB8", Offset = "0x1025EB8", Length = "0x8")]
		[Token(Token = "0x6000E7D")]
		 get { } //Length: 8
		[Address(RVA = "0x1025EC0", Offset = "0x1025EC0", Length = "0xC")]
		[Token(Token = "0x6000E7E")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170001DF")]
	internal ReadOnlyCollection<VolumeParameter> parameters
	{
		[Address(RVA = "0x1025E4C", Offset = "0x1025E4C", Length = "0x24")]
		[CompilerGenerated]
		[Token(Token = "0x6000E7B")]
		internal get { } //Length: 36
		[Address(RVA = "0x1025E70", Offset = "0x1025E70", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000E7C")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170001E1")]
	public virtual T value
	{
		[Address(RVA = "0x1025ECC", Offset = "0x1025ECC", Length = "0x3C")]
		[Token(Token = "0x6000E7F")]
		 get { } //Length: 60
		[Address(RVA = "0x1025F08", Offset = "0x1025F08", Length = "0x59C")]
		[Token(Token = "0x6000E80")]
		 set { } //Length: 1436
	}

	[Address(RVA = "0x10264A4", Offset = "0x10264A4", Length = "0xE4")]
	[Token(Token = "0x6000E81")]
	public ObjectParameter`1(T value) { }

	[Address(RVA = "0x10269B0", Offset = "0x10269B0", Length = "0x14C")]
	[CompilerGenerated]
	[Token(Token = "0x6000E83")]
	private VolumeParameter <set_value>b__9_2(FieldInfo t) { }

	[Address(RVA = "0x1025EB8", Offset = "0x1025EB8", Length = "0x8")]
	[Token(Token = "0x6000E7D")]
	public virtual bool get_overrideState() { }

	[Address(RVA = "0x1025E4C", Offset = "0x1025E4C", Length = "0x24")]
	[CompilerGenerated]
	[Token(Token = "0x6000E7B")]
	internal ReadOnlyCollection<VolumeParameter> get_parameters() { }

	[Address(RVA = "0x1025ECC", Offset = "0x1025ECC", Length = "0x3C")]
	[Token(Token = "0x6000E7F")]
	public virtual T get_value() { }

	[Address(RVA = "0x1026588", Offset = "0x1026588", Length = "0x428")]
	[Token(Token = "0x6000E82")]
	internal virtual void Interp(VolumeParameter from, VolumeParameter to, float t) { }

	[Address(RVA = "0x1025EC0", Offset = "0x1025EC0", Length = "0xC")]
	[Token(Token = "0x6000E7E")]
	public virtual void set_overrideState(bool value) { }

	[Address(RVA = "0x1025E70", Offset = "0x1025E70", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000E7C")]
	private void set_parameters(ReadOnlyCollection<VolumeParameter> value) { }

	[Address(RVA = "0x1025F08", Offset = "0x1025F08", Length = "0x59C")]
	[Token(Token = "0x6000E80")]
	public virtual void set_value(T value) { }

}

