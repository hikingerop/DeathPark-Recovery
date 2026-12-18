namespace UnityEngine;

[ExtensionOfNativeClass]
[NativeHeader("Runtime/Scripting/DelayedCallUtility.h")]
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000180")]
public class MonoBehaviour : Behaviour
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005E3")]
	private CancellationTokenSource m_CancellationTokenSource; //Field offset: 0x18

	[Token(Token = "0x170001BF")]
	public CancellationToken destroyCancellationToken
	{
		[Address(RVA = "0x1A33230", Offset = "0x1A33230", Length = "0xF0")]
		[Token(Token = "0x6000A84")]
		 get { } //Length: 240
	}

	[Token(Token = "0x170001C2")]
	public bool didAwake
	{
		[Address(RVA = "0x1A347DC", Offset = "0x1A347DC", Length = "0x78")]
		[Token(Token = "0x6000A97")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170001C1")]
	public bool didStart
	{
		[Address(RVA = "0x1A34728", Offset = "0x1A34728", Length = "0x78")]
		[Token(Token = "0x6000A96")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170001C0")]
	public bool useGUILayout
	{
		[Address(RVA = "0x1A345B0", Offset = "0x1A345B0", Length = "0x78")]
		[Token(Token = "0x6000A94")]
		 get { } //Length: 120
		[Address(RVA = "0x1A34664", Offset = "0x1A34664", Length = "0x80")]
		[Token(Token = "0x6000A95")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1A34D4C", Offset = "0x1A34D4C", Length = "0x4")]
	[Token(Token = "0x6000AA5")]
	public MonoBehaviour() { }

	[Address(RVA = "0x1A33534", Offset = "0x1A33534", Length = "0x4")]
	[Token(Token = "0x6000A87")]
	public void CancelInvoke() { }

	[Address(RVA = "0x1A338B0", Offset = "0x1A338B0", Length = "0x1D0")]
	[FreeFunction]
	[Token(Token = "0x6000A9C")]
	private static void CancelInvoke(MonoBehaviour self, string methodName) { }

	[Address(RVA = "0x1A338AC", Offset = "0x1A338AC", Length = "0x4")]
	[Token(Token = "0x6000A8A")]
	public void CancelInvoke(string methodName) { }

	[Address(RVA = "0x1A349BC", Offset = "0x1A349BC", Length = "0x44")]
	[Token(Token = "0x6000AAF")]
	private static void CancelInvoke_Injected(IntPtr self, ref ManagedSpanWrapper methodName) { }

	[Address(RVA = "0x1A33230", Offset = "0x1A33230", Length = "0xF0")]
	[Token(Token = "0x6000A84")]
	public CancellationToken get_destroyCancellationToken() { }

	[Address(RVA = "0x1A347DC", Offset = "0x1A347DC", Length = "0x78")]
	[Token(Token = "0x6000A97")]
	public bool get_didAwake() { }

	[Address(RVA = "0x1A34854", Offset = "0x1A34854", Length = "0x3C")]
	[Token(Token = "0x6000AAB")]
	private static bool get_didAwake_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A34728", Offset = "0x1A34728", Length = "0x78")]
	[Token(Token = "0x6000A96")]
	public bool get_didStart() { }

	[Address(RVA = "0x1A347A0", Offset = "0x1A347A0", Length = "0x3C")]
	[Token(Token = "0x6000AAA")]
	private static bool get_didStart_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A345B0", Offset = "0x1A345B0", Length = "0x78")]
	[Token(Token = "0x6000A94")]
	public bool get_useGUILayout() { }

	[Address(RVA = "0x1A34628", Offset = "0x1A34628", Length = "0x3C")]
	[Token(Token = "0x6000AA8")]
	private static bool get_useGUILayout_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A34BA0", Offset = "0x1A34BA0", Length = "0x12C")]
	[Token(Token = "0x6000AA3")]
	internal string GetScriptClassName() { }

	[Address(RVA = "0x1A34CCC", Offset = "0x1A34CCC", Length = "0x44")]
	[Token(Token = "0x6000AB6")]
	private static void GetScriptClassName_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A33538", Offset = "0x1A33538", Length = "0xA8")]
	[FreeFunction("CancelInvoke")]
	[Token(Token = "0x6000A99")]
	private static void Internal_CancelInvokeAll(MonoBehaviour self) { }

	[Address(RVA = "0x1A348E8", Offset = "0x1A348E8", Length = "0x3C")]
	[Token(Token = "0x6000AAC")]
	private static void Internal_CancelInvokeAll_Injected(IntPtr self) { }

	[Address(RVA = "0x1A3348C", Offset = "0x1A3348C", Length = "0xA8")]
	[FreeFunction("IsInvoking")]
	[Token(Token = "0x6000A9A")]
	private static bool Internal_IsInvokingAll(MonoBehaviour self) { }

	[Address(RVA = "0x1A34924", Offset = "0x1A34924", Length = "0x3C")]
	[Token(Token = "0x6000AAD")]
	private static bool Internal_IsInvokingAll_Injected(IntPtr self) { }

	[Address(RVA = "0x1A335E0", Offset = "0x1A335E0", Length = "0x8")]
	[Token(Token = "0x6000A88")]
	public void Invoke(string methodName, float time) { }

	[Address(RVA = "0x1A335E8", Offset = "0x1A335E8", Length = "0x1E8")]
	[FreeFunction]
	[Token(Token = "0x6000A9B")]
	private static void InvokeDelayed(MonoBehaviour self, string methodName, float time, float repeatRate) { }

	[Address(RVA = "0x1A34960", Offset = "0x1A34960", Length = "0x5C")]
	[Token(Token = "0x6000AAE")]
	private static void InvokeDelayed_Injected(IntPtr self, ref ManagedSpanWrapper methodName, float time, float repeatRate) { }

	[Address(RVA = "0x1A337D0", Offset = "0x1A337D0", Length = "0x64")]
	[Token(Token = "0x6000A89")]
	public void InvokeRepeating(string methodName, float time, float repeatRate) { }

	[Address(RVA = "0x1A33A84", Offset = "0x1A33A84", Length = "0x1DC")]
	[FreeFunction]
	[Token(Token = "0x6000A9D")]
	private static bool IsInvoking(MonoBehaviour self, string methodName) { }

	[Address(RVA = "0x1A33488", Offset = "0x1A33488", Length = "0x4")]
	[Token(Token = "0x6000A86")]
	public bool IsInvoking() { }

	[Address(RVA = "0x1A33A80", Offset = "0x1A33A80", Length = "0x4")]
	[Token(Token = "0x6000A8B")]
	public bool IsInvoking(string methodName) { }

	[Address(RVA = "0x1A34A00", Offset = "0x1A34A00", Length = "0x44")]
	[Token(Token = "0x6000AB0")]
	private static bool IsInvoking_Injected(IntPtr self, ref ManagedSpanWrapper methodName) { }

	[Address(RVA = "0x1A33D2C", Offset = "0x1A33D2C", Length = "0xA8")]
	[FreeFunction]
	[Token(Token = "0x6000A9E")]
	private static bool IsObjectMonoBehaviour(object obj) { }

	[Address(RVA = "0x1A34A44", Offset = "0x1A34A44", Length = "0x3C")]
	[Token(Token = "0x6000AB1")]
	private static bool IsObjectMonoBehaviour_Injected(IntPtr obj) { }

	[Address(RVA = "0x1A333FC", Offset = "0x1A333FC", Length = "0x78")]
	[Token(Token = "0x6000AA4")]
	private void OnCancellationTokenCreated() { }

	[Address(RVA = "0x1A34D10", Offset = "0x1A34D10", Length = "0x3C")]
	[Token(Token = "0x6000AB7")]
	private static void OnCancellationTokenCreated_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A34890", Offset = "0x1A34890", Length = "0x58")]
	[Token(Token = "0x6000A98")]
	public static void print(object message) { }

	[Address(RVA = "0x1A33474", Offset = "0x1A33474", Length = "0x14")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000A85")]
	private void RaiseCancellation() { }

	[Address(RVA = "0x1A34664", Offset = "0x1A34664", Length = "0x80")]
	[Token(Token = "0x6000A95")]
	public void set_useGUILayout(bool value) { }

	[Address(RVA = "0x1A346E4", Offset = "0x1A346E4", Length = "0x44")]
	[Token(Token = "0x6000AA9")]
	private static void set_useGUILayout_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A33C60", Offset = "0x1A33C60", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000A8C")]
	public Coroutine StartCoroutine(string methodName) { }

	[Address(RVA = "0x1A33F8C", Offset = "0x1A33F8C", Length = "0xAC")]
	[Token(Token = "0x6000A8E")]
	public Coroutine StartCoroutine(IEnumerator routine) { }

	[Address(RVA = "0x1A33C68", Offset = "0x1A33C68", Length = "0xC4")]
	[Token(Token = "0x6000A8D")]
	public Coroutine StartCoroutine(string methodName, object value) { }

	[Address(RVA = "0x1A340B8", Offset = "0x1A340B8", Length = "0x4")]
	[Obsolete("StartCoroutine_Auto has been deprecated. Use StartCoroutine instead (UnityUpgradable) -> StartCoroutine([mscorlib] System.Collections.IEnumerator)", False)]
	[Token(Token = "0x6000A8F")]
	public Coroutine StartCoroutine_Auto(IEnumerator routine) { }

	[Address(RVA = "0x1A33DD4", Offset = "0x1A33DD4", Length = "0x1B8")]
	[Token(Token = "0x6000A9F")]
	private Coroutine StartCoroutineManaged(string methodName, object value) { }

	[Address(RVA = "0x1A34A80", Offset = "0x1A34A80", Length = "0x54")]
	[Token(Token = "0x6000AB2")]
	private static Coroutine StartCoroutineManaged_Injected(IntPtr _unity_self, ref ManagedSpanWrapper methodName, object value) { }

	[Address(RVA = "0x1A34038", Offset = "0x1A34038", Length = "0x80")]
	[Token(Token = "0x6000AA0")]
	private Coroutine StartCoroutineManaged2(IEnumerator enumerator) { }

	[Address(RVA = "0x1A34AD4", Offset = "0x1A34AD4", Length = "0x44")]
	[Token(Token = "0x6000AB3")]
	private static Coroutine StartCoroutineManaged2_Injected(IntPtr _unity_self, IEnumerator enumerator) { }

	[Address(RVA = "0x1A344FC", Offset = "0x1A344FC", Length = "0x78")]
	[Token(Token = "0x6000A93")]
	public void StopAllCoroutines() { }

	[Address(RVA = "0x1A34574", Offset = "0x1A34574", Length = "0x3C")]
	[Token(Token = "0x6000AA7")]
	private static void StopAllCoroutines_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A341E8", Offset = "0x1A341E8", Length = "0xAC")]
	[Token(Token = "0x6000A91")]
	public void StopCoroutine(Coroutine routine) { }

	[Address(RVA = "0x1A3431C", Offset = "0x1A3431C", Length = "0x19C")]
	[Token(Token = "0x6000A92")]
	public void StopCoroutine(string methodName) { }

	[Address(RVA = "0x1A340BC", Offset = "0x1A340BC", Length = "0xAC")]
	[Token(Token = "0x6000A90")]
	public void StopCoroutine(IEnumerator routine) { }

	[Address(RVA = "0x1A344B8", Offset = "0x1A344B8", Length = "0x44")]
	[Token(Token = "0x6000AA6")]
	private static void StopCoroutine_Injected(IntPtr _unity_self, ref ManagedSpanWrapper methodName) { }

	[Address(RVA = "0x1A34168", Offset = "0x1A34168", Length = "0x80")]
	[Token(Token = "0x6000AA2")]
	private void StopCoroutineFromEnumeratorManaged(IEnumerator routine) { }

	[Address(RVA = "0x1A34B5C", Offset = "0x1A34B5C", Length = "0x44")]
	[Token(Token = "0x6000AB5")]
	private static void StopCoroutineFromEnumeratorManaged_Injected(IntPtr _unity_self, IEnumerator routine) { }

	[Address(RVA = "0x1A34294", Offset = "0x1A34294", Length = "0x88")]
	[Token(Token = "0x6000AA1")]
	private void StopCoroutineManaged(Coroutine routine) { }

	[Address(RVA = "0x1A34B18", Offset = "0x1A34B18", Length = "0x44")]
	[Token(Token = "0x6000AB4")]
	private static void StopCoroutineManaged_Injected(IntPtr _unity_self, IntPtr routine) { }

}

