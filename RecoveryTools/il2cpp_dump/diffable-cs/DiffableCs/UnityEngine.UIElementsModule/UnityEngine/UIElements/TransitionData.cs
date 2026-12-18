namespace UnityEngine.UIElements;

[Token(Token = "0x20003C0")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct TransitionData : IStyleDataGroup<TransitionData>, IEquatable<TransitionData>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C82")]
	public List<TimeValue> transitionDelay; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000C83")]
	public List<TimeValue> transitionDuration; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C84")]
	public List<StylePropertyName> transitionProperty; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C85")]
	public List<EasingFunction> transitionTimingFunction; //Field offset: 0x18

	[Address(RVA = "0x1B7EDA4", Offset = "0x1B7EDA4", Length = "0x140")]
	[Token(Token = "0x6001C92")]
	public override TransitionData Copy() { }

	[Address(RVA = "0x1B7EEE4", Offset = "0x1B7EEE4", Length = "0x290")]
	[Token(Token = "0x6001C93")]
	public override void CopyFrom(ref TransitionData other) { }

	[Address(RVA = "0x1B7F1C0", Offset = "0x1B7F1C0", Length = "0x4C")]
	[Token(Token = "0x6001C95")]
	public override bool Equals(TransitionData other) { }

	[Address(RVA = "0x1B7F20C", Offset = "0x1B7F20C", Length = "0xB0")]
	[Token(Token = "0x6001C96")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B7F2BC", Offset = "0x1B7F2BC", Length = "0x9C")]
	[Token(Token = "0x6001C97")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B7F174", Offset = "0x1B7F174", Length = "0x4C")]
	[Token(Token = "0x6001C94")]
	public static bool op_Equality(TransitionData lhs, TransitionData rhs) { }

}

