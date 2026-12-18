namespace UnityEngineInternal;

[AttributeUsage(AttributeTargets::Method (64))]
[Token(Token = "0x2000007")]
public class TypeInferenceRuleAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000009")]
	private readonly string _rule; //Field offset: 0x10

	[Address(RVA = "0x19ECC40", Offset = "0x19ECC40", Length = "0x84")]
	[Token(Token = "0x6000005")]
	public TypeInferenceRuleAttribute(TypeInferenceRules rule) { }

	[Address(RVA = "0x19ECCC4", Offset = "0x19ECCC4", Length = "0x28")]
	[Token(Token = "0x6000006")]
	public TypeInferenceRuleAttribute(string rule) { }

	[Address(RVA = "0x19ECCEC", Offset = "0x19ECCEC", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public virtual string ToString() { }

}

