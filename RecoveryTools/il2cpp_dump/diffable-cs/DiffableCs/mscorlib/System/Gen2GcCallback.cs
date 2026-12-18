namespace System;

[Token(Token = "0x20000B1")]
internal sealed class Gen2GcCallback : CriticalFinalizerObject
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000259")]
	private Func<Object, Boolean> _callback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400025A")]
	private GCHandle _weakTargetObj; //Field offset: 0x18

	[Address(RVA = "0x127FED0", Offset = "0x127FED0", Length = "0x8")]
	[Token(Token = "0x6000668")]
	private Gen2GcCallback() { }

	[Address(RVA = "0x127FF80", Offset = "0x127FF80", Length = "0x228")]
	[Token(Token = "0x600066B")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x127FED8", Offset = "0x127FED8", Length = "0x80")]
	[Token(Token = "0x6000669")]
	public static void Register(Func<Object, Boolean> callback, object targetObj) { }

	[Address(RVA = "0x127FF58", Offset = "0x127FF58", Length = "0x28")]
	[Token(Token = "0x600066A")]
	private void Setup(Func<Object, Boolean> callback, object targetObj) { }

}

