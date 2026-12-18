namespace System.Runtime.CompilerServices;

[DebuggerStepThrough]
[EditorBrowsable(EditorBrowsableState::Never (1))]
[Token(Token = "0x200024E")]
public static class CallSiteOps
{

	[Address(RVA = "0xF040EC", Offset = "0xF040EC", Length = "0x48")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B43")]
	public static void AddRule(CallSite<T> site, T rule) { }

	[Address(RVA = "0xF04134", Offset = "0xF04134", Length = "0x58")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B49")]
	public static T Bind(CallSiteBinder binder, CallSite<T> site, Object[] args) { }

	[Address(RVA = "0x1415CB4", Offset = "0x1415CB4", Length = "0x18")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B42")]
	public static void ClearMatch(CallSite site) { }

	[Address(RVA = "0xF0418C", Offset = "0xF0418C", Length = "0x50")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B3F")]
	public static CallSite<T> CreateMatchmaker(CallSite<T> site) { }

	[Address(RVA = "0xF041DC", Offset = "0xF041DC", Length = "0x2C")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B48")]
	public static T[] GetCachedRules(RuleCache<T> cache) { }

	[Address(RVA = "0x1415CA0", Offset = "0x1415CA0", Length = "0x14")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B41")]
	public static bool GetMatch(CallSite site) { }

	[Address(RVA = "0xF04208", Offset = "0xF04208", Length = "0x44")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B46")]
	public static RuleCache<T> GetRuleCache(CallSite<T> site) { }

	[Address(RVA = "0xF0424C", Offset = "0xF0424C", Length = "0x14")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B45")]
	public static T[] GetRules(CallSite<T> site) { }

	[Address(RVA = "0xF04260", Offset = "0xF04260", Length = "0x70")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B47")]
	public static void MoveRule(RuleCache<T> cache, T rule, int i) { }

	[Address(RVA = "0x1415C84", Offset = "0x1415C84", Length = "0x1C")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B40")]
	public static bool SetNotMatched(CallSite site) { }

	[Address(RVA = "0xF042D0", Offset = "0xF042D0", Length = "0x5C")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B44")]
	public static void UpdateRules(CallSite<T> this, int matched) { }

}

