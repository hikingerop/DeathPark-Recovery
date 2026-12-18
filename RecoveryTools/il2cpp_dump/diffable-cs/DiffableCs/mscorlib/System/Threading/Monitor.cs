namespace System.Threading;

[Token(Token = "0x20001FC")]
public static class Monitor
{

	[Address(RVA = "0x12FB100", Offset = "0x12FB100", Length = "0x4")]
	[Token(Token = "0x60011D3")]
	public static void Enter(object obj) { }

	[Address(RVA = "0x12F851C", Offset = "0x12F851C", Length = "0x1C")]
	[Token(Token = "0x60011D4")]
	public static void Enter(object obj, ref bool lockTaken) { }

	[Address(RVA = "0x12FB104", Offset = "0x12FB104", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60011D6")]
	public static void Exit(object obj) { }

	[Address(RVA = "0x12FFAC4", Offset = "0x12FFAC4", Length = "0x4")]
	[Token(Token = "0x60011DD")]
	private static void Monitor_pulse(object obj) { }

	[Address(RVA = "0x12FFAC8", Offset = "0x12FFAC8", Length = "0x4")]
	[Token(Token = "0x60011DF")]
	private static void Monitor_pulse_all(object obj) { }

	[Address(RVA = "0x12FFAC0", Offset = "0x12FFAC0", Length = "0x4")]
	[Token(Token = "0x60011DC")]
	private static bool Monitor_test_synchronised(object obj) { }

	[Address(RVA = "0x12FFACC", Offset = "0x12FFACC", Length = "0x4")]
	[Token(Token = "0x60011E1")]
	private static bool Monitor_wait(object obj, int ms) { }

	[Address(RVA = "0x12FFA00", Offset = "0x12FFA00", Length = "0x60")]
	[Token(Token = "0x60011DE")]
	private static void ObjPulse(object obj) { }

	[Address(RVA = "0x12FFA60", Offset = "0x12FFA60", Length = "0x60")]
	[Token(Token = "0x60011E0")]
	private static void ObjPulseAll(object obj) { }

	[Address(RVA = "0x12FF950", Offset = "0x12FF950", Length = "0xB0")]
	[Token(Token = "0x60011E2")]
	private static bool ObjWait(bool exitContext, int millisecondsTimeout, object obj) { }

	[Address(RVA = "0x12FC27C", Offset = "0x12FC27C", Length = "0x54")]
	[Token(Token = "0x60011DA")]
	public static void Pulse(object obj) { }

	[Address(RVA = "0x12F8758", Offset = "0x12F8758", Length = "0x54")]
	[Token(Token = "0x60011DB")]
	public static void PulseAll(object obj) { }

	[Address(RVA = "0x12FF838", Offset = "0x12FF838", Length = "0xC")]
	[Token(Token = "0x60011E5")]
	private static void ReliableEnter(object obj, ref bool lockTaken) { }

	[Address(RVA = "0x12FF860", Offset = "0x12FF860", Length = "0x94")]
	[Token(Token = "0x60011E4")]
	private static void ReliableEnterTimeout(object obj, int timeout, ref bool lockTaken) { }

	[Address(RVA = "0x12FF7CC", Offset = "0x12FF7CC", Length = "0x6C")]
	[Token(Token = "0x60011D5")]
	private static void ThrowLockTakenException() { }

	[Address(RVA = "0x12FFAD0", Offset = "0x12FFAD0", Length = "0x4")]
	[Token(Token = "0x60011E3")]
	private static void try_enter_with_atomic_var(object obj, int millisecondsTimeout, ref bool lockTaken) { }

	[Address(RVA = "0x12FF844", Offset = "0x12FF844", Length = "0x1C")]
	[Token(Token = "0x60011D7")]
	public static void TryEnter(object obj, ref bool lockTaken) { }

	[Address(RVA = "0x12F8DF4", Offset = "0x12F8DF4", Length = "0x8")]
	[Token(Token = "0x60011D9")]
	public static bool Wait(object obj, int millisecondsTimeout) { }

	[Address(RVA = "0x12FF8F4", Offset = "0x12FF8F4", Length = "0x5C")]
	[Token(Token = "0x60011D8")]
	public static bool Wait(object obj, int millisecondsTimeout, bool exitContext) { }

}

