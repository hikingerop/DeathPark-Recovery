namespace Firebase.RemoteConfig;

[Token(Token = "0x200000C")]
internal class RemoteConfigUtilPINVOKE
{
	[Token(Token = "0x200000D")]
	internal class SWIGExceptionHelper
	{
		[Token(Token = "0x200000F")]
		internal sealed class ExceptionArgumentDelegate : MulticastDelegate
		{

			[Address(RVA = "0xEEBBA0", Offset = "0xEEBBA0", Length = "0xA0")]
			[Token(Token = "0x6000068")]
			public ExceptionArgumentDelegate(object object, IntPtr method) { }

			[Address(RVA = "0xEEBC54", Offset = "0xEEBC54", Length = "0x14")]
			[Token(Token = "0x6000069")]
			public override void Invoke(string message, string paramName) { }

		}

		[Token(Token = "0x200000E")]
		internal sealed class ExceptionDelegate : MulticastDelegate
		{

			[Address(RVA = "0xEEBB04", Offset = "0xEEBB04", Length = "0x9C")]
			[Token(Token = "0x6000066")]
			public ExceptionDelegate(object object, IntPtr method) { }

			[Address(RVA = "0xEEBC40", Offset = "0xEEBC40", Length = "0x14")]
			[Token(Token = "0x6000067")]
			public override void Invoke(string message) { }

		}

		[Token(Token = "0x4000024")]
		private static ExceptionDelegate applicationDelegate; //Field offset: 0x0
		[Token(Token = "0x4000025")]
		private static ExceptionDelegate arithmeticDelegate; //Field offset: 0x8
		[Token(Token = "0x4000026")]
		private static ExceptionDelegate divideByZeroDelegate; //Field offset: 0x10
		[Token(Token = "0x4000027")]
		private static ExceptionDelegate indexOutOfRangeDelegate; //Field offset: 0x18
		[Token(Token = "0x4000028")]
		private static ExceptionDelegate invalidCastDelegate; //Field offset: 0x20
		[Token(Token = "0x4000029")]
		private static ExceptionDelegate invalidOperationDelegate; //Field offset: 0x28
		[Token(Token = "0x400002A")]
		private static ExceptionDelegate ioDelegate; //Field offset: 0x30
		[Token(Token = "0x400002B")]
		private static ExceptionDelegate nullReferenceDelegate; //Field offset: 0x38
		[Token(Token = "0x400002C")]
		private static ExceptionDelegate outOfMemoryDelegate; //Field offset: 0x40
		[Token(Token = "0x400002D")]
		private static ExceptionDelegate overflowDelegate; //Field offset: 0x48
		[Token(Token = "0x400002E")]
		private static ExceptionDelegate systemDelegate; //Field offset: 0x50
		[Token(Token = "0x400002F")]
		private static ExceptionArgumentDelegate argumentDelegate; //Field offset: 0x58
		[Token(Token = "0x4000030")]
		private static ExceptionArgumentDelegate argumentNullDelegate; //Field offset: 0x60
		[Token(Token = "0x4000031")]
		private static ExceptionArgumentDelegate argumentOutOfRangeDelegate; //Field offset: 0x68

		[Address(RVA = "0xEEB734", Offset = "0xEEB734", Length = "0x3D0")]
		[Token(Token = "0x6000064")]
		private static SWIGExceptionHelper() { }

		[Address(RVA = "0xEEA8E8", Offset = "0xEEA8E8", Length = "0x8")]
		[Token(Token = "0x6000065")]
		public SWIGExceptionHelper() { }

		[Address(RVA = "0xEEA8F8", Offset = "0xEEA8F8", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000056")]
		private static void SetPendingApplicationException(string message) { }

		[Address(RVA = "0xEEAF28", Offset = "0xEEAF28", Length = "0xA0")]
		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		[Token(Token = "0x6000061")]
		private static void SetPendingArgumentException(string message, string paramName) { }

		[Address(RVA = "0xEEAFC8", Offset = "0xEEAFC8", Length = "0xE0")]
		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		[Token(Token = "0x6000062")]
		private static void SetPendingArgumentNullException(string message, string paramName) { }

		[Address(RVA = "0xEEB0A8", Offset = "0xEEB0A8", Length = "0xE0")]
		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		[Token(Token = "0x6000063")]
		private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }

		[Address(RVA = "0xEEA988", Offset = "0xEEA988", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000057")]
		private static void SetPendingArithmeticException(string message) { }

		[Address(RVA = "0xEEAA18", Offset = "0xEEAA18", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000058")]
		private static void SetPendingDivideByZeroException(string message) { }

		[Address(RVA = "0xEEAAA8", Offset = "0xEEAAA8", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000059")]
		private static void SetPendingIndexOutOfRangeException(string message) { }

		[Address(RVA = "0xEEAB38", Offset = "0xEEAB38", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x600005A")]
		private static void SetPendingInvalidCastException(string message) { }

		[Address(RVA = "0xEEABC8", Offset = "0xEEABC8", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x600005B")]
		private static void SetPendingInvalidOperationException(string message) { }

		[Address(RVA = "0xEEAC58", Offset = "0xEEAC58", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x600005C")]
		private static void SetPendingIOException(string message) { }

		[Address(RVA = "0xEEACE8", Offset = "0xEEACE8", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x600005D")]
		private static void SetPendingNullReferenceException(string message) { }

		[Address(RVA = "0xEEAD78", Offset = "0xEEAD78", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x600005E")]
		private static void SetPendingOutOfMemoryException(string message) { }

		[Address(RVA = "0xEEAE08", Offset = "0xEEAE08", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x600005F")]
		private static void SetPendingOverflowException(string message) { }

		[Address(RVA = "0xEEAE98", Offset = "0xEEAE98", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000060")]
		private static void SetPendingSystemException(string message) { }

		[Address(RVA = "0xEEB188", Offset = "0xEEB188", Length = "0x16C")]
		[Token(Token = "0x6000054")]
		public static void SWIGRegisterExceptionCallbacks_RemoteConfigUtil(ExceptionDelegate applicationDelegate, ExceptionDelegate arithmeticDelegate, ExceptionDelegate divideByZeroDelegate, ExceptionDelegate indexOutOfRangeDelegate, ExceptionDelegate invalidCastDelegate, ExceptionDelegate invalidOperationDelegate, ExceptionDelegate ioDelegate, ExceptionDelegate nullReferenceDelegate, ExceptionDelegate outOfMemoryDelegate, ExceptionDelegate overflowDelegate, ExceptionDelegate systemExceptionDelegate) { }

		[Address(RVA = "0xEEB2F4", Offset = "0xEEB2F4", Length = "0xB4")]
		[Token(Token = "0x6000055")]
		public static void SWIGRegisterExceptionCallbacksArgument_RemoteConfigUtil(ExceptionArgumentDelegate argumentDelegate, ExceptionArgumentDelegate argumentNullDelegate, ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	}

	[Token(Token = "0x2000010")]
	internal class SWIGPendingException
	{
		[ThreadStatic]
		[Token(Token = "0x4000032")]
		private static Exception pendingException; //Field offset: 0x80000000
		[Token(Token = "0x4000033")]
		private static int numExceptionsPending; //Field offset: 0x0
		[Token(Token = "0x4000034")]
		private static object exceptionsLock; //Field offset: 0x8

		[Address(RVA = "0xEEBC68", Offset = "0xEEBC68", Length = "0x94")]
		[Token(Token = "0x600006C")]
		private static SWIGPendingException() { }

		[Address(RVA = "0xEEB3A8", Offset = "0xEEB3A8", Length = "0x188")]
		[Token(Token = "0x600006B")]
		public static Exception Retrieve() { }

		[Address(RVA = "0xEEB530", Offset = "0xEEB530", Length = "0x204")]
		[Token(Token = "0x600006A")]
		public static void Set(Exception e) { }

	}

	[Token(Token = "0x2000011")]
	internal class SWIGStringHelper
	{
		[Token(Token = "0x2000012")]
		internal sealed class SWIGStringDelegate : MulticastDelegate
		{

			[Address(RVA = "0xEEBE1C", Offset = "0xEEBE1C", Length = "0x9C")]
			[Token(Token = "0x6000071")]
			public SWIGStringDelegate(object object, IntPtr method) { }

			[Address(RVA = "0xEEBEB8", Offset = "0xEEBEB8", Length = "0x14")]
			[Token(Token = "0x6000072")]
			public override string Invoke(string message) { }

		}

		[Token(Token = "0x4000035")]
		private static SWIGStringDelegate stringDelegate; //Field offset: 0x0

		[Address(RVA = "0xEEBD80", Offset = "0xEEBD80", Length = "0x9C")]
		[Token(Token = "0x600006F")]
		private static SWIGStringHelper() { }

		[Address(RVA = "0xEEA8F0", Offset = "0xEEA8F0", Length = "0x8")]
		[Token(Token = "0x6000070")]
		public SWIGStringHelper() { }

		[Address(RVA = "0xEEBCFC", Offset = "0xEEBCFC", Length = "0x4")]
		[MonoPInvokeCallback(typeof(SWIGStringDelegate))]
		[Token(Token = "0x600006E")]
		private static string CreateString(string cString) { }

		[Address(RVA = "0xEEBD00", Offset = "0xEEBD00", Length = "0x80")]
		[Token(Token = "0x600006D")]
		public static void SWIGRegisterStringCallback_RemoteConfigUtil(SWIGStringDelegate stringDelegate) { }

	}

	[Token(Token = "0x4000022")]
	protected static SWIGExceptionHelper swigExceptionHelper; //Field offset: 0x0
	[Token(Token = "0x4000023")]
	protected static SWIGStringHelper swigStringHelper; //Field offset: 0x8

	[Address(RVA = "0xEEA83C", Offset = "0xEEA83C", Length = "0xAC")]
	[Token(Token = "0x6000042")]
	private static RemoteConfigUtilPINVOKE() { }

	[Address(RVA = "0xEE9AA4", Offset = "0xEE9AA4", Length = "0x84")]
	[Token(Token = "0x6000045")]
	public static void ConfigSettingsInternal_fetch_timeout_in_milliseconds_set(HandleRef jarg1, ulong jarg2) { }

	[Address(RVA = "0xEE9B28", Offset = "0xEE9B28", Length = "0x84")]
	[Token(Token = "0x6000046")]
	public static void ConfigSettingsInternal_minimum_fetch_interval_in_milliseconds_set(HandleRef jarg1, ulong jarg2) { }

	[Address(RVA = "0xEE9678", Offset = "0xEE9678", Length = "0x7C")]
	[Token(Token = "0x6000043")]
	public static IntPtr ConfigUpdateInternal_updated_keys_get(HandleRef jarg1) { }

	[Address(RVA = "0xEEA744", Offset = "0xEEA744", Length = "0x7C")]
	[Token(Token = "0x6000051")]
	public static IntPtr ConfigValueInternal_data_get(HandleRef jarg1) { }

	[Address(RVA = "0xEEA7C0", Offset = "0xEEA7C0", Length = "0x7C")]
	[Token(Token = "0x6000052")]
	public static int ConfigValueInternal_source_get(HandleRef jarg1) { }

	[Address(RVA = "0xEE9A28", Offset = "0xEE9A28", Length = "0x7C")]
	[Token(Token = "0x6000048")]
	internal static void delete_ConfigSettingsInternal(HandleRef jarg1) { }

	[Address(RVA = "0xEE95FC", Offset = "0xEE95FC", Length = "0x7C")]
	[Token(Token = "0x6000044")]
	internal static void delete_ConfigUpdateInternal(HandleRef jarg1) { }

	[Address(RVA = "0xEEA6C8", Offset = "0xEEA6C8", Length = "0x7C")]
	[Token(Token = "0x6000053")]
	internal static void delete_ConfigValueInternal(HandleRef jarg1) { }

	[Address(RVA = "0xEEA028", Offset = "0xEEA028", Length = "0x7C")]
	[Token(Token = "0x6000049")]
	public static IntPtr FirebaseRemoteConfigInternal_Activate(HandleRef jarg1) { }

	[Address(RVA = "0xEEA1AC", Offset = "0xEEA1AC", Length = "0x7C")]
	[Token(Token = "0x600004C")]
	public static IntPtr FirebaseRemoteConfigInternal_App_get(HandleRef jarg1) { }

	[Address(RVA = "0xEEA0A4", Offset = "0xEEA0A4", Length = "0x84")]
	[Token(Token = "0x600004A")]
	public static IntPtr FirebaseRemoteConfigInternal_Fetch__SWIG_1(HandleRef jarg1, ulong jarg2) { }

	[Address(RVA = "0xEEA228", Offset = "0xEEA228", Length = "0x7C")]
	[Token(Token = "0x600004D")]
	internal static IntPtr FirebaseRemoteConfigInternal_GetInstanceInternal(HandleRef jarg1) { }

	[Address(RVA = "0xEEA320", Offset = "0xEEA320", Length = "0xA0")]
	[Token(Token = "0x600004F")]
	internal static IntPtr FirebaseRemoteConfigInternal_GetValueInternal(HandleRef jarg1, string jarg2) { }

	[Address(RVA = "0xEEA2A4", Offset = "0xEEA2A4", Length = "0x7C")]
	[Token(Token = "0x600004E")]
	internal static void FirebaseRemoteConfigInternal_ReleaseReferenceInternal(HandleRef jarg1) { }

	[Address(RVA = "0xEEA128", Offset = "0xEEA128", Length = "0x84")]
	[Token(Token = "0x600004B")]
	public static IntPtr FirebaseRemoteConfigInternal_SetConfigSettings(HandleRef jarg1, HandleRef jarg2) { }

	[Address(RVA = "0xEEA414", Offset = "0xEEA414", Length = "0x84")]
	[Token(Token = "0x6000050")]
	internal static IntPtr FirebaseRemoteConfigInternal_SetDefaultsInternal(HandleRef jarg1, HandleRef jarg2) { }

	[Address(RVA = "0xEE9BAC", Offset = "0xEE9BAC", Length = "0x64")]
	[Token(Token = "0x6000047")]
	internal static IntPtr new_ConfigSettingsInternal() { }

}

