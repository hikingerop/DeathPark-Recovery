namespace System;

[Token(Token = "0x200017E")]
public abstract class Delegate : ICloneable, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400063E")]
	private IntPtr method_ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400063F")]
	private IntPtr invoke_impl; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000640")]
	private object m_target; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000641")]
	private IntPtr method; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000642")]
	private IntPtr delegate_trampoline; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000643")]
	private IntPtr extra_arg; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000644")]
	private IntPtr method_code; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000645")]
	private IntPtr interp_method; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000646")]
	private IntPtr interp_invoke_impl; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000647")]
	private MethodInfo method_info; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000648")]
	private MethodInfo original_method_info; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000649")]
	private DelegateData data; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400064A")]
	private bool method_is_virtual; //Field offset: 0x70

	[Token(Token = "0x17000155")]
	public MethodInfo Method
	{
		[Address(RVA = "0x12DF07C", Offset = "0x12DF07C", Length = "0xC")]
		[Token(Token = "0x6000EE6")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000156")]
	public object Target
	{
		[Address(RVA = "0x12DF08C", Offset = "0x12DF08C", Length = "0x8")]
		[Token(Token = "0x6000EE8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12E0AD8", Offset = "0x12E0AD8", Length = "0x4")]
	[Token(Token = "0x6000F04")]
	internal static MulticastDelegate AllocDelegateLike_internal(Delegate d) { }

	[Address(RVA = "0x12DF098", Offset = "0x12DF098", Length = "0x160")]
	[Token(Token = "0x6000EEA")]
	private static bool arg_type_match(Type delArgType, Type argType) { }

	[Address(RVA = "0x12DF1F8", Offset = "0x12DF1F8", Length = "0x13C")]
	[Token(Token = "0x6000EEB")]
	private static bool arg_type_match_this(Type delArgType, Type argType, bool boxedThis) { }

	[Address(RVA = "0x12E03CC", Offset = "0x12E03CC", Length = "0x4")]
	[Token(Token = "0x6000EF7")]
	public override object Clone() { }

	[Address(RVA = "0x12E0998", Offset = "0x12E0998", Length = "0x64")]
	[ComVisible(True)]
	[Token(Token = "0x6000EFE")]
	public static Delegate Combine(Delegate[] delegates) { }

	[Address(RVA = "0x12DB724", Offset = "0x12DB724", Length = "0x154")]
	[Token(Token = "0x6000EFD")]
	public static Delegate Combine(Delegate a, Delegate b) { }

	[Address(RVA = "0x12E09FC", Offset = "0x12E09FC", Length = "0x54")]
	[Token(Token = "0x6000EFF")]
	protected override Delegate CombineImpl(Delegate d) { }

	[Address(RVA = "0x12DFDA0", Offset = "0x12DFDA0", Length = "0x8")]
	[Token(Token = "0x6000EF6")]
	public static Delegate CreateDelegate(Type type, object target, string method, bool ignoreCase) { }

	[Address(RVA = "0x12E02E8", Offset = "0x12E02E8", Length = "0xC")]
	[Token(Token = "0x6000EF4")]
	public static Delegate CreateDelegate(Type type, Type target, string method) { }

	[Address(RVA = "0x12E01EC", Offset = "0x12E01EC", Length = "0xFC")]
	[Token(Token = "0x6000EF3")]
	public static Delegate CreateDelegate(Type type, Type target, string method, bool ignoreCase, bool throwOnBindFailure) { }

	[Address(RVA = "0x12DFD94", Offset = "0x12DFD94", Length = "0xC")]
	[Token(Token = "0x6000EF1")]
	public static Delegate CreateDelegate(Type type, object target, string method) { }

	[Address(RVA = "0x12E02F4", Offset = "0x12E02F4", Length = "0xD8")]
	[Token(Token = "0x6000EF5")]
	public static Delegate CreateDelegate(Type type, object target, string method, bool ignoreCase, bool throwOnBindFailure) { }

	[Address(RVA = "0x12DFD6C", Offset = "0x12DFD6C", Length = "0x14")]
	[Token(Token = "0x6000EEF")]
	public static Delegate CreateDelegate(Type type, MethodInfo method, bool throwOnBindFailure) { }

	[Address(RVA = "0x12DFD60", Offset = "0x12DFD60", Length = "0xC")]
	[Token(Token = "0x6000EEE")]
	public static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method) { }

	[Address(RVA = "0x12DF50C", Offset = "0x12DF50C", Length = "0x854")]
	[Token(Token = "0x6000EED")]
	private static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method, bool throwOnBindFailure, bool allowClosed) { }

	[Address(RVA = "0x12DFD80", Offset = "0x12DFD80", Length = "0x14")]
	[Token(Token = "0x6000EF0")]
	public static Delegate CreateDelegate(Type type, MethodInfo method) { }

	[Address(RVA = "0x12DF094", Offset = "0x12DF094", Length = "0x4")]
	[Token(Token = "0x6000EE9")]
	internal static Delegate CreateDelegate_internal(Type type, object target, MethodInfo info, bool throwOnBindFailure) { }

	[Address(RVA = "0x12E03D4", Offset = "0x12E03D4", Length = "0x19C")]
	[Token(Token = "0x6000EF8")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12DF07C", Offset = "0x12DF07C", Length = "0xC")]
	[Token(Token = "0x6000EE6")]
	public MethodInfo get_Method() { }

	[Address(RVA = "0x12DF08C", Offset = "0x12DF08C", Length = "0x8")]
	[Token(Token = "0x6000EE8")]
	public object get_Target() { }

	[Address(RVA = "0x12DFDA8", Offset = "0x12DFDA8", Length = "0x444")]
	[Token(Token = "0x6000EF2")]
	private static MethodInfo GetCandidateMethod(Type type, Type target, string method, BindingFlags bflags, bool ignoreCase, bool throwOnBindFailure) { }

	[Address(RVA = "0x12E0570", Offset = "0x12E0570", Length = "0x78")]
	[Token(Token = "0x6000EF9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12E0908", Offset = "0x12E0908", Length = "0x90")]
	[Token(Token = "0x6000EFC")]
	public override Delegate[] GetInvocationList() { }

	[Address(RVA = "0x12E05E8", Offset = "0x12E05E8", Length = "0xDC")]
	[Token(Token = "0x6000EFA")]
	protected override MethodInfo GetMethodImpl() { }

	[Address(RVA = "0x12E06C4", Offset = "0x12E06C4", Length = "0x4")]
	[Token(Token = "0x6000EFB")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12DF088", Offset = "0x12DF088", Length = "0x4")]
	[Token(Token = "0x6000EE7")]
	private MethodInfo GetVirtualMethod_internal() { }

	[Address(RVA = "0x12E0A74", Offset = "0x12E0A74", Length = "0x28")]
	[Token(Token = "0x6000F02")]
	public static bool op_Equality(Delegate d1, Delegate d2) { }

	[Address(RVA = "0x12E0A9C", Offset = "0x12E0A9C", Length = "0x3C")]
	[Token(Token = "0x6000F03")]
	public static bool op_Inequality(Delegate d1, Delegate d2) { }

	[Address(RVA = "0x12DB910", Offset = "0x12DB910", Length = "0x150")]
	[Token(Token = "0x6000F00")]
	public static Delegate Remove(Delegate source, Delegate value) { }

	[Address(RVA = "0x12E0A50", Offset = "0x12E0A50", Length = "0x24")]
	[Token(Token = "0x6000F01")]
	protected override Delegate RemoveImpl(Delegate d) { }

	[Address(RVA = "0x12DF334", Offset = "0x12DF334", Length = "0x1D8")]
	[Token(Token = "0x6000EEC")]
	private static bool return_type_match(Type delReturnType, Type returnType) { }

}

