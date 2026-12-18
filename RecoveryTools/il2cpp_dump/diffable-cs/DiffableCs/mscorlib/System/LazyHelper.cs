namespace System;

[Token(Token = "0x20000DE")]
internal class LazyHelper
{
	[Token(Token = "0x400035E")]
	internal static readonly LazyHelper NoneViaConstructor; //Field offset: 0x0
	[Token(Token = "0x400035F")]
	internal static readonly LazyHelper NoneViaFactory; //Field offset: 0x8
	[Token(Token = "0x4000360")]
	internal static readonly LazyHelper PublicationOnlyViaConstructor; //Field offset: 0x10
	[Token(Token = "0x4000361")]
	internal static readonly LazyHelper PublicationOnlyViaFactory; //Field offset: 0x18
	[Token(Token = "0x4000362")]
	internal static readonly LazyHelper PublicationOnlyWaitForOtherThreadToPublish; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000363")]
	private readonly LazyState <State>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000364")]
	private readonly ExceptionDispatchInfo _exceptionDispatch; //Field offset: 0x18

	[Token(Token = "0x17000087")]
	internal LazyState State
	{
		[Address(RVA = "0x12979E0", Offset = "0x12979E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D7")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1297CA4", Offset = "0x1297CA4", Length = "0xF4")]
	[Token(Token = "0x60007DD")]
	private static LazyHelper() { }

	[Address(RVA = "0x12979E8", Offset = "0x12979E8", Length = "0x28")]
	[Token(Token = "0x60007D8")]
	internal LazyHelper(LazyState state) { }

	[Address(RVA = "0x1297A10", Offset = "0x1297A10", Length = "0x50")]
	[Token(Token = "0x60007D9")]
	internal LazyHelper(LazyThreadSafetyMode mode, Exception exception) { }

	[Address(RVA = "0x1297A78", Offset = "0x1297A78", Length = "0x164")]
	[Token(Token = "0x60007DB")]
	internal static LazyHelper Create(LazyThreadSafetyMode mode, bool useDefaultConstructor) { }

	[Address(RVA = "0x1297BDC", Offset = "0x1297BDC", Length = "0xC8")]
	[Token(Token = "0x60007DC")]
	internal static object CreateViaDefaultConstructor(Type type) { }

	[Address(RVA = "0x12979E0", Offset = "0x12979E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D7")]
	internal LazyState get_State() { }

	[Address(RVA = "0x1297A60", Offset = "0x1297A60", Length = "0x18")]
	[Token(Token = "0x60007DA")]
	internal void ThrowException() { }

}

