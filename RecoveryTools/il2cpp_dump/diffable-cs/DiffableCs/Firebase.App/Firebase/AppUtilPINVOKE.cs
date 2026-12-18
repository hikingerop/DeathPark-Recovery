namespace Firebase;

[Token(Token = "0x2000022")]
internal class AppUtilPINVOKE
{
	[Token(Token = "0x2000023")]
	internal class SWIGExceptionHelper
	{
		[Token(Token = "0x2000025")]
		internal sealed class ExceptionArgumentDelegate : MulticastDelegate
		{

			[Address(RVA = "0xEE1A20", Offset = "0xEE1A20", Length = "0xA0")]
			[Token(Token = "0x6000130")]
			public ExceptionArgumentDelegate(object object, IntPtr method) { }

			[Address(RVA = "0xEE1AD4", Offset = "0xEE1AD4", Length = "0x14")]
			[Token(Token = "0x6000131")]
			public override void Invoke(string message, string paramName) { }

		}

		[Token(Token = "0x2000024")]
		internal sealed class ExceptionDelegate : MulticastDelegate
		{

			[Address(RVA = "0xEE1984", Offset = "0xEE1984", Length = "0x9C")]
			[Token(Token = "0x600012E")]
			public ExceptionDelegate(object object, IntPtr method) { }

			[Address(RVA = "0xEE1AC0", Offset = "0xEE1AC0", Length = "0x14")]
			[Token(Token = "0x600012F")]
			public override void Invoke(string message) { }

		}

		[Token(Token = "0x400006E")]
		private static ExceptionDelegate applicationDelegate; //Field offset: 0x0
		[Token(Token = "0x400006F")]
		private static ExceptionDelegate arithmeticDelegate; //Field offset: 0x8
		[Token(Token = "0x4000070")]
		private static ExceptionDelegate divideByZeroDelegate; //Field offset: 0x10
		[Token(Token = "0x4000071")]
		private static ExceptionDelegate indexOutOfRangeDelegate; //Field offset: 0x18
		[Token(Token = "0x4000072")]
		private static ExceptionDelegate invalidCastDelegate; //Field offset: 0x20
		[Token(Token = "0x4000073")]
		private static ExceptionDelegate invalidOperationDelegate; //Field offset: 0x28
		[Token(Token = "0x4000074")]
		private static ExceptionDelegate ioDelegate; //Field offset: 0x30
		[Token(Token = "0x4000075")]
		private static ExceptionDelegate nullReferenceDelegate; //Field offset: 0x38
		[Token(Token = "0x4000076")]
		private static ExceptionDelegate outOfMemoryDelegate; //Field offset: 0x40
		[Token(Token = "0x4000077")]
		private static ExceptionDelegate overflowDelegate; //Field offset: 0x48
		[Token(Token = "0x4000078")]
		private static ExceptionDelegate systemDelegate; //Field offset: 0x50
		[Token(Token = "0x4000079")]
		private static ExceptionArgumentDelegate argumentDelegate; //Field offset: 0x58
		[Token(Token = "0x400007A")]
		private static ExceptionArgumentDelegate argumentNullDelegate; //Field offset: 0x60
		[Token(Token = "0x400007B")]
		private static ExceptionArgumentDelegate argumentOutOfRangeDelegate; //Field offset: 0x68

		[Address(RVA = "0xEE15B4", Offset = "0xEE15B4", Length = "0x3D0")]
		[Token(Token = "0x600012C")]
		private static SWIGExceptionHelper() { }

		[Address(RVA = "0xEE0458", Offset = "0xEE0458", Length = "0x8")]
		[Token(Token = "0x600012D")]
		public SWIGExceptionHelper() { }

		[Address(RVA = "0xEE0900", Offset = "0xEE0900", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x600011E")]
		private static void SetPendingApplicationException(string message) { }

		[Address(RVA = "0xEE0F30", Offset = "0xEE0F30", Length = "0xA0")]
		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		[Token(Token = "0x6000129")]
		private static void SetPendingArgumentException(string message, string paramName) { }

		[Address(RVA = "0xEE0FD0", Offset = "0xEE0FD0", Length = "0xE0")]
		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		[Token(Token = "0x600012A")]
		private static void SetPendingArgumentNullException(string message, string paramName) { }

		[Address(RVA = "0xEE10B0", Offset = "0xEE10B0", Length = "0xE0")]
		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		[Token(Token = "0x600012B")]
		private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }

		[Address(RVA = "0xEE0990", Offset = "0xEE0990", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x600011F")]
		private static void SetPendingArithmeticException(string message) { }

		[Address(RVA = "0xEE0A20", Offset = "0xEE0A20", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000120")]
		private static void SetPendingDivideByZeroException(string message) { }

		[Address(RVA = "0xEE0AB0", Offset = "0xEE0AB0", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000121")]
		private static void SetPendingIndexOutOfRangeException(string message) { }

		[Address(RVA = "0xEE0B40", Offset = "0xEE0B40", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000122")]
		private static void SetPendingInvalidCastException(string message) { }

		[Address(RVA = "0xEE0BD0", Offset = "0xEE0BD0", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000123")]
		private static void SetPendingInvalidOperationException(string message) { }

		[Address(RVA = "0xEE0C60", Offset = "0xEE0C60", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000124")]
		private static void SetPendingIOException(string message) { }

		[Address(RVA = "0xEE0CF0", Offset = "0xEE0CF0", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000125")]
		private static void SetPendingNullReferenceException(string message) { }

		[Address(RVA = "0xEE0D80", Offset = "0xEE0D80", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000126")]
		private static void SetPendingOutOfMemoryException(string message) { }

		[Address(RVA = "0xEE0E10", Offset = "0xEE0E10", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000127")]
		private static void SetPendingOverflowException(string message) { }

		[Address(RVA = "0xEE0EA0", Offset = "0xEE0EA0", Length = "0x90")]
		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		[Token(Token = "0x6000128")]
		private static void SetPendingSystemException(string message) { }

		[Address(RVA = "0xEE1190", Offset = "0xEE1190", Length = "0x16C")]
		[Token(Token = "0x600011C")]
		public static void SWIGRegisterExceptionCallbacks_AppUtil(ExceptionDelegate applicationDelegate, ExceptionDelegate arithmeticDelegate, ExceptionDelegate divideByZeroDelegate, ExceptionDelegate indexOutOfRangeDelegate, ExceptionDelegate invalidCastDelegate, ExceptionDelegate invalidOperationDelegate, ExceptionDelegate ioDelegate, ExceptionDelegate nullReferenceDelegate, ExceptionDelegate outOfMemoryDelegate, ExceptionDelegate overflowDelegate, ExceptionDelegate systemExceptionDelegate) { }

		[Address(RVA = "0xEE12FC", Offset = "0xEE12FC", Length = "0xB4")]
		[Token(Token = "0x600011D")]
		public static void SWIGRegisterExceptionCallbacksArgument_AppUtil(ExceptionArgumentDelegate argumentDelegate, ExceptionArgumentDelegate argumentNullDelegate, ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	}

	[Token(Token = "0x2000026")]
	internal class SWIGPendingException
	{
		[ThreadStatic]
		[Token(Token = "0x400007C")]
		private static Exception pendingException; //Field offset: 0x80000000
		[Token(Token = "0x400007D")]
		private static int numExceptionsPending; //Field offset: 0x0
		[Token(Token = "0x400007E")]
		private static object exceptionsLock; //Field offset: 0x8

		[Token(Token = "0x1700001E")]
		public static bool Pending
		{
			[Address(RVA = "0xED39C4", Offset = "0xED39C4", Length = "0x88")]
			[Token(Token = "0x6000132")]
			 get { } //Length: 136
		}

		[Address(RVA = "0xEE1AE8", Offset = "0xEE1AE8", Length = "0x94")]
		[Token(Token = "0x6000135")]
		private static SWIGPendingException() { }

		[Address(RVA = "0xED39C4", Offset = "0xED39C4", Length = "0x88")]
		[Token(Token = "0x6000132")]
		public static bool get_Pending() { }

		[Address(RVA = "0xED3A4C", Offset = "0xED3A4C", Length = "0x188")]
		[Token(Token = "0x6000134")]
		public static Exception Retrieve() { }

		[Address(RVA = "0xEE13B0", Offset = "0xEE13B0", Length = "0x204")]
		[Token(Token = "0x6000133")]
		public static void Set(Exception e) { }

	}

	[Token(Token = "0x2000027")]
	internal class SWIGStringHelper
	{
		[Token(Token = "0x2000028")]
		internal sealed class SWIGStringDelegate : MulticastDelegate
		{

			[Address(RVA = "0xEE1C9C", Offset = "0xEE1C9C", Length = "0x9C")]
			[Token(Token = "0x600013A")]
			public SWIGStringDelegate(object object, IntPtr method) { }

			[Address(RVA = "0xEE1D38", Offset = "0xEE1D38", Length = "0x14")]
			[Token(Token = "0x600013B")]
			public override string Invoke(string message) { }

		}

		[Token(Token = "0x400007F")]
		private static SWIGStringDelegate stringDelegate; //Field offset: 0x0

		[Address(RVA = "0xEE1C00", Offset = "0xEE1C00", Length = "0x9C")]
		[Token(Token = "0x6000138")]
		private static SWIGStringHelper() { }

		[Address(RVA = "0xEE0460", Offset = "0xEE0460", Length = "0x8")]
		[Token(Token = "0x6000139")]
		public SWIGStringHelper() { }

		[Address(RVA = "0xEE1B7C", Offset = "0xEE1B7C", Length = "0x4")]
		[MonoPInvokeCallback(typeof(SWIGStringDelegate))]
		[Token(Token = "0x6000137")]
		private static string CreateString(string cString) { }

		[Address(RVA = "0xEE1B80", Offset = "0xEE1B80", Length = "0x80")]
		[Token(Token = "0x6000136")]
		public static void SWIGRegisterStringCallback_AppUtil(SWIGStringDelegate stringDelegate) { }

	}

	[Token(Token = "0x400006C")]
	protected static SWIGExceptionHelper swigExceptionHelper; //Field offset: 0x0
	[Token(Token = "0x400006D")]
	protected static SWIGStringHelper swigStringHelper; //Field offset: 0x8

	[Address(RVA = "0xEE03AC", Offset = "0xEE03AC", Length = "0xAC")]
	[Token(Token = "0x60000D8")]
	private static AppUtilPINVOKE() { }

	[Address(RVA = "0xEE04CC", Offset = "0xEE04CC", Length = "0x7C")]
	[Token(Token = "0x6000111")]
	public static void AppEnableLogCallback(bool jarg1) { }

	[Address(RVA = "0xED8690", Offset = "0xED8690", Length = "0x84")]
	[Token(Token = "0x60000F6")]
	public static void CharVector_Add(HandleRef jarg1, byte jarg2) { }

	[Address(RVA = "0xED8548", Offset = "0xED8548", Length = "0x7C")]
	[Token(Token = "0x60000F5")]
	public static void CharVector_Clear(HandleRef jarg1) { }

	[Address(RVA = "0xED8CBC", Offset = "0xED8CBC", Length = "0x8C")]
	[Token(Token = "0x60000FD")]
	public static bool CharVector_Contains(HandleRef jarg1, byte jarg2) { }

	[Address(RVA = "0xED8814", Offset = "0xED8814", Length = "0x84")]
	[Token(Token = "0x60000F9")]
	public static byte CharVector_getitem(HandleRef jarg1, int jarg2) { }

	[Address(RVA = "0xED8790", Offset = "0xED8790", Length = "0x84")]
	[Token(Token = "0x60000F8")]
	public static byte CharVector_getitemcopy(HandleRef jarg1, int jarg2) { }

	[Address(RVA = "0xED8E20", Offset = "0xED8E20", Length = "0x84")]
	[Token(Token = "0x60000FE")]
	public static int CharVector_IndexOf(HandleRef jarg1, byte jarg2) { }

	[Address(RVA = "0xED8A00", Offset = "0xED8A00", Length = "0x94")]
	[Token(Token = "0x60000FB")]
	public static void CharVector_Insert(HandleRef jarg1, int jarg2, byte jarg3) { }

	[Address(RVA = "0xED8F7C", Offset = "0xED8F7C", Length = "0x8C")]
	[Token(Token = "0x60000FF")]
	public static bool CharVector_Remove(HandleRef jarg1, byte jarg2) { }

	[Address(RVA = "0xED8B60", Offset = "0xED8B60", Length = "0x84")]
	[Token(Token = "0x60000FC")]
	public static void CharVector_RemoveAt(HandleRef jarg1, int jarg2) { }

	[Address(RVA = "0xED8898", Offset = "0xED8898", Length = "0x94")]
	[Token(Token = "0x60000FA")]
	public static void CharVector_setitem(HandleRef jarg1, int jarg2, byte jarg3) { }

	[Address(RVA = "0xED8714", Offset = "0xED8714", Length = "0x7C")]
	[Token(Token = "0x60000F7")]
	public static uint CharVector_size(HandleRef jarg1) { }

	[Address(RVA = "0xEE0770", Offset = "0xEE0770", Length = "0x64")]
	[Token(Token = "0x6000116")]
	public static int CheckAndroidDependencies() { }

	[Address(RVA = "0xED7D30", Offset = "0xED7D30", Length = "0x7C")]
	[Token(Token = "0x6000100")]
	public static void delete_CharVector(HandleRef jarg1) { }

	[Address(RVA = "0xED3804", Offset = "0xED3804", Length = "0x7C")]
	[Token(Token = "0x60000D9")]
	public static void delete_FutureBase(HandleRef jarg1) { }

	[Address(RVA = "0xEDAAB4", Offset = "0xEDAAB4", Length = "0x7C")]
	[Token(Token = "0x6000107")]
	public static void delete_FutureBool(HandleRef jarg1) { }

	[Address(RVA = "0xED9894", Offset = "0xED9894", Length = "0x7C")]
	[Token(Token = "0x6000103")]
	public static void delete_FutureVoid(HandleRef jarg1) { }

	[Address(RVA = "0xED6534", Offset = "0xED6534", Length = "0x7C")]
	[Token(Token = "0x60000F4")]
	public static void delete_StringList(HandleRef jarg1) { }

	[Address(RVA = "0xED41B0", Offset = "0xED41B0", Length = "0x7C")]
	[Token(Token = "0x60000E8")]
	public static void delete_StringStringMap(HandleRef jarg1) { }

	[Address(RVA = "0xEDFC84", Offset = "0xEDFC84", Length = "0x8C")]
	[Token(Token = "0x600010E")]
	public static void FirebaseApp_AppSetDefaultConfigPath(string jarg1) { }

	[Address(RVA = "0xEDF854", Offset = "0xEDF854", Length = "0x64")]
	[Token(Token = "0x6000109")]
	public static IntPtr FirebaseApp_CreateInternal__SWIG_0() { }

	[Address(RVA = "0xEDFD10", Offset = "0xEDFD10", Length = "0x84")]
	[Token(Token = "0x600010F")]
	public static string FirebaseApp_DefaultName_get() { }

	[Address(RVA = "0xEDD2E4", Offset = "0xEDD2E4", Length = "0x64")]
	[Token(Token = "0x600010B")]
	internal static int FirebaseApp_GetLogLevelInternal() { }

	[Address(RVA = "0xEDFC08", Offset = "0xEDFC08", Length = "0x7C")]
	[Token(Token = "0x600010D")]
	internal static void FirebaseApp_LogHeartbeatInternal(HandleRef jarg1) { }

	[Address(RVA = "0xEDF964", Offset = "0xEDF964", Length = "0x94")]
	[Token(Token = "0x6000108")]
	public static string FirebaseApp_NameInternal_get(HandleRef jarg1) { }

	[Address(RVA = "0xEDFB8C", Offset = "0xEDFB8C", Length = "0x7C")]
	[Token(Token = "0x600010C")]
	internal static void FirebaseApp_RegisterLibrariesInternal(HandleRef jarg1) { }

	[Address(RVA = "0xEDFB10", Offset = "0xEDFB10", Length = "0x7C")]
	[Token(Token = "0x600010A")]
	internal static void FirebaseApp_ReleaseReferenceInternal(HandleRef jarg1) { }

	[Address(RVA = "0xEE07D4", Offset = "0xEE07D4", Length = "0x64")]
	[Token(Token = "0x6000117")]
	public static IntPtr FixAndroidDependencies() { }

	[Address(RVA = "0xED3C9C", Offset = "0xED3C9C", Length = "0x7C")]
	[Token(Token = "0x60000DB")]
	public static int FutureBase_error(HandleRef jarg1) { }

	[Address(RVA = "0xED3DE0", Offset = "0xED3DE0", Length = "0x94")]
	[Token(Token = "0x60000DC")]
	public static string FutureBase_error_message(HandleRef jarg1) { }

	[Address(RVA = "0xED3948", Offset = "0xED3948", Length = "0x7C")]
	[Token(Token = "0x60000DA")]
	public static int FutureBase_status(HandleRef jarg1) { }

	[Address(RVA = "0xEDB458", Offset = "0xEDB458", Length = "0x84")]
	[Token(Token = "0x6000106")]
	public static bool FutureBool_GetResult(HandleRef jarg1) { }

	[Address(RVA = "0xEDB314", Offset = "0xEDB314", Length = "0x7C")]
	[Token(Token = "0x6000105")]
	public static void FutureBool_SWIG_FreeCompletionData(IntPtr jarg1) { }

	[Address(RVA = "0xEDB278", Offset = "0xEDB278", Length = "0x9C")]
	[Token(Token = "0x6000104")]
	public static IntPtr FutureBool_SWIG_OnCompletion(HandleRef jarg1, SWIG_CompletionDelegate jarg2, int jarg3) { }

	[Address(RVA = "0xEDA710", Offset = "0xEDA710", Length = "0x7C")]
	[Token(Token = "0x600011B")]
	public static IntPtr FutureBool_SWIGUpcast(IntPtr jarg1) { }

	[Address(RVA = "0xEDA0F4", Offset = "0xEDA0F4", Length = "0x7C")]
	[Token(Token = "0x6000102")]
	public static void FutureVoid_SWIG_FreeCompletionData(IntPtr jarg1) { }

	[Address(RVA = "0xEDA058", Offset = "0xEDA058", Length = "0x9C")]
	[Token(Token = "0x6000101")]
	public static IntPtr FutureVoid_SWIG_OnCompletion(HandleRef jarg1, SWIG_CompletionDelegate jarg2, int jarg3) { }

	[Address(RVA = "0xED94F0", Offset = "0xED94F0", Length = "0x7C")]
	[Token(Token = "0x600011A")]
	public static IntPtr FutureVoid_SWIGUpcast(IntPtr jarg1) { }

	[Address(RVA = "0xEE0658", Offset = "0xEE0658", Length = "0x98")]
	[Token(Token = "0x6000114")]
	public static bool GetEnabledAppCallbackByName(string jarg1) { }

	[Address(RVA = "0xEE0838", Offset = "0xEE0838", Length = "0x64")]
	[Token(Token = "0x6000118")]
	internal static void InitializePlayServicesInternal() { }

	[Address(RVA = "0xED5A24", Offset = "0xED5A24", Length = "0x64")]
	[Token(Token = "0x60000DD")]
	public static IntPtr new_StringStringMap__SWIG_0() { }

	[Address(RVA = "0xEE0468", Offset = "0xEE0468", Length = "0x64")]
	[Token(Token = "0x6000110")]
	public static void PollCallbacks() { }

	[Address(RVA = "0xEE0548", Offset = "0xEE0548", Length = "0x7C")]
	[Token(Token = "0x6000112")]
	public static void SetEnabledAllAppCallbacks(bool jarg1) { }

	[Address(RVA = "0xEE05C4", Offset = "0xEE05C4", Length = "0x94")]
	[Token(Token = "0x6000113")]
	public static void SetEnabledAppCallbackByName(string jarg1, bool jarg2) { }

	[Address(RVA = "0xEE06F0", Offset = "0xEE06F0", Length = "0x80")]
	[Token(Token = "0x6000115")]
	public static void SetLogFunction(LogMessageDelegate jarg1) { }

	[Address(RVA = "0xED6E3C", Offset = "0xED6E3C", Length = "0x98")]
	[Token(Token = "0x60000EA")]
	public static void StringList_Add(HandleRef jarg1, string jarg2) { }

	[Address(RVA = "0xED6CF4", Offset = "0xED6CF4", Length = "0x7C")]
	[Token(Token = "0x60000E9")]
	public static void StringList_Clear(HandleRef jarg1) { }

	[Address(RVA = "0xED74D4", Offset = "0xED74D4", Length = "0xA4")]
	[Token(Token = "0x60000F1")]
	public static bool StringList_Contains(HandleRef jarg1, string jarg2) { }

	[Address(RVA = "0xED6FEC", Offset = "0xED6FEC", Length = "0x9C")]
	[Token(Token = "0x60000ED")]
	public static string StringList_getitem(HandleRef jarg1, int jarg2) { }

	[Address(RVA = "0xED6F50", Offset = "0xED6F50", Length = "0x9C")]
	[Token(Token = "0x60000EC")]
	public static string StringList_getitemcopy(HandleRef jarg1, int jarg2) { }

	[Address(RVA = "0xED7650", Offset = "0xED7650", Length = "0xA0")]
	[Token(Token = "0x60000F2")]
	public static int StringList_IndexOf(HandleRef jarg1, string jarg2) { }

	[Address(RVA = "0xED7204", Offset = "0xED7204", Length = "0xA8")]
	[Token(Token = "0x60000EF")]
	public static void StringList_Insert(HandleRef jarg1, int jarg2, string jarg3) { }

	[Address(RVA = "0xED77C8", Offset = "0xED77C8", Length = "0xA4")]
	[Token(Token = "0x60000F3")]
	public static bool StringList_Remove(HandleRef jarg1, string jarg2) { }

	[Address(RVA = "0xED7378", Offset = "0xED7378", Length = "0x84")]
	[Token(Token = "0x60000F0")]
	public static void StringList_RemoveAt(HandleRef jarg1, int jarg2) { }

	[Address(RVA = "0xED7088", Offset = "0xED7088", Length = "0xA8")]
	[Token(Token = "0x60000EE")]
	public static void StringList_setitem(HandleRef jarg1, int jarg2, string jarg3) { }

	[Address(RVA = "0xED6ED4", Offset = "0xED6ED4", Length = "0x7C")]
	[Token(Token = "0x60000EB")]
	public static uint StringList_size(HandleRef jarg1) { }

	[Address(RVA = "0xED5E4C", Offset = "0xED5E4C", Length = "0xBC")]
	[Token(Token = "0x60000E3")]
	public static void StringStringMap_Add(HandleRef jarg1, string jarg2, string jarg3) { }

	[Address(RVA = "0xED5BC0", Offset = "0xED5BC0", Length = "0x7C")]
	[Token(Token = "0x60000DF")]
	public static void StringStringMap_Clear(HandleRef jarg1) { }

	[Address(RVA = "0xED5DA8", Offset = "0xED5DA8", Length = "0xA4")]
	[Token(Token = "0x60000E2")]
	public static bool StringStringMap_ContainsKey(HandleRef jarg1, string jarg2) { }

	[Address(RVA = "0xED5FAC", Offset = "0xED5FAC", Length = "0x7C")]
	[Token(Token = "0x60000E5")]
	public static IntPtr StringStringMap_create_iterator_begin(HandleRef jarg1) { }

	[Address(RVA = "0xED60C4", Offset = "0xED60C4", Length = "0x84")]
	[Token(Token = "0x60000E7")]
	public static void StringStringMap_destroy_iterator(HandleRef jarg1, IntPtr jarg2) { }

	[Address(RVA = "0xED6028", Offset = "0xED6028", Length = "0x9C")]
	[Token(Token = "0x60000E6")]
	public static string StringStringMap_get_next_key(HandleRef jarg1, IntPtr jarg2) { }

	[Address(RVA = "0xED5C3C", Offset = "0xED5C3C", Length = "0xB0")]
	[Token(Token = "0x60000E0")]
	public static string StringStringMap_getitem(HandleRef jarg1, string jarg2) { }

	[Address(RVA = "0xED5F08", Offset = "0xED5F08", Length = "0xA4")]
	[Token(Token = "0x60000E4")]
	public static bool StringStringMap_Remove(HandleRef jarg1, string jarg2) { }

	[Address(RVA = "0xED5CEC", Offset = "0xED5CEC", Length = "0xBC")]
	[Token(Token = "0x60000E1")]
	public static void StringStringMap_setitem(HandleRef jarg1, string jarg2, string jarg3) { }

	[Address(RVA = "0xED5A88", Offset = "0xED5A88", Length = "0x7C")]
	[Token(Token = "0x60000DE")]
	public static uint StringStringMap_size(HandleRef jarg1) { }

	[Address(RVA = "0xEE089C", Offset = "0xEE089C", Length = "0x64")]
	[Token(Token = "0x6000119")]
	internal static void TerminatePlayServicesInternal() { }

}

