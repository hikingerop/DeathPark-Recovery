namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000E7")]
internal abstract class CallInstruction : Instruction
{

	[Token(Token = "0x17000151")]
	public abstract int ArgumentCount
	{
		[Token(Token = "0x60005C6")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000153")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DEAC0", Offset = "0x13DEAC0", Length = "0xC")]
		[Token(Token = "0x60005CE")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000152")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DE394", Offset = "0x13DE394", Length = "0x40")]
		[Token(Token = "0x60005C7")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13DEC38", Offset = "0x13DEC38", Length = "0x8")]
	[Token(Token = "0x60005D1")]
	protected CallInstruction() { }

	[Address(RVA = "0x13DEA54", Offset = "0x13DEA54", Length = "0x20")]
	[Token(Token = "0x60005CB")]
	public static void ArrayItemSetter1(Array array, int index0, object value) { }

	[Address(RVA = "0x13DEA74", Offset = "0x13DEA74", Length = "0x24")]
	[Token(Token = "0x60005CC")]
	public static void ArrayItemSetter2(Array array, int index0, int index1, object value) { }

	[Address(RVA = "0x13DEA98", Offset = "0x13DEA98", Length = "0x28")]
	[Token(Token = "0x60005CD")]
	public static void ArrayItemSetter3(Array array, int index0, int index1, int index2, object value) { }

	[Address(RVA = "0x13DE3D4", Offset = "0x13DE3D4", Length = "0x64")]
	[Token(Token = "0x60005C8")]
	public static CallInstruction Create(MethodInfo info) { }

	[Address(RVA = "0x13DE438", Offset = "0x13DE438", Length = "0x178")]
	[Token(Token = "0x60005C9")]
	public static CallInstruction Create(MethodInfo info, ParameterInfo[] parameters) { }

	[Token(Token = "0x60005C6")]
	public abstract int get_ArgumentCount() { }

	[Address(RVA = "0x13DEAC0", Offset = "0x13DEAC0", Length = "0xC")]
	[Token(Token = "0x60005CE")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DE394", Offset = "0x13DE394", Length = "0x40")]
	[Token(Token = "0x60005C7")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DE5B0", Offset = "0x13DE5B0", Length = "0x474")]
	[Token(Token = "0x60005CA")]
	private static CallInstruction GetArrayAccessor(MethodInfo info, int argumentCount) { }

	[Address(RVA = "0x13DEBD4", Offset = "0x13DEBD4", Length = "0x64")]
	[Token(Token = "0x60005D0")]
	protected object InterpretLambdaInvoke(LightLambda targetLambda, Object[] args) { }

	[Address(RVA = "0x13DEACC", Offset = "0x13DEACC", Length = "0x108")]
	[Token(Token = "0x60005CF")]
	protected static bool TryGetLightLambdaTarget(object instance, out LightLambda lightLambda) { }

}

