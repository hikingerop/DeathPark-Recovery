namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x200032D")]
public static class RemotingServices
{
	[Token(Token = "0x200032E")]
	private class CACD
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D6A")]
		public object d; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D6B")]
		public object c; //Field offset: 0x18

		[Address(RVA = "0x119ADB0", Offset = "0x119ADB0", Length = "0x8")]
		[Token(Token = "0x6001A60")]
		public CACD() { }

	}

	[Token(Token = "0x4000D62")]
	private static Hashtable uri_hash; //Field offset: 0x0
	[Token(Token = "0x4000D63")]
	private static BinaryFormatter _serializationFormatter; //Field offset: 0x8
	[Token(Token = "0x4000D64")]
	private static BinaryFormatter _deserializationFormatter; //Field offset: 0x10
	[Token(Token = "0x4000D65")]
	private static string app_id; //Field offset: 0x18
	[Token(Token = "0x4000D66")]
	private static readonly object app_id_lock; //Field offset: 0x20
	[Token(Token = "0x4000D67")]
	private static int next_id; //Field offset: 0x28
	[Token(Token = "0x4000D68")]
	private static readonly MethodInfo FieldSetterMethod; //Field offset: 0x30
	[Token(Token = "0x4000D69")]
	private static readonly MethodInfo FieldGetterMethod; //Field offset: 0x38

	[Address(RVA = "0x1196928", Offset = "0x1196928", Length = "0x27C")]
	[Token(Token = "0x6001A36")]
	private static RemotingServices() { }

	[Address(RVA = "0x1197710", Offset = "0x1197710", Length = "0xA0")]
	[ComVisible(True)]
	[Token(Token = "0x6001A3C")]
	public static object Connect(Type classToProxy, string url, object data) { }

	[Address(RVA = "0x1197608", Offset = "0x1197608", Length = "0x94")]
	[ComVisible(True)]
	[Token(Token = "0x6001A3B")]
	public static object Connect(Type classToProxy, string url) { }

	[Address(RVA = "0x1198C40", Offset = "0x1198C40", Length = "0xB8")]
	[Token(Token = "0x6001A52")]
	internal static ClientActivatedIdentity CreateClientActivatedServerIdentity(MarshalByRefObject realObject, Type objectType, string objectUri) { }

	[Address(RVA = "0x11997B4", Offset = "0x11997B4", Length = "0x68")]
	[Token(Token = "0x6001A4B")]
	internal static object CreateClientProxy(WellKnownClientTypeEntry entry) { }

	[Address(RVA = "0x1199450", Offset = "0x1199450", Length = "0xFC")]
	[Token(Token = "0x6001A49")]
	internal static object CreateClientProxy(ActivatedClientTypeEntry entry, Object[] activationAttributes) { }

	[Address(RVA = "0x119954C", Offset = "0x119954C", Length = "0x140")]
	[Token(Token = "0x6001A4A")]
	internal static object CreateClientProxy(Type objectType, string url, Object[] activationAttributes) { }

	[Address(RVA = "0x119981C", Offset = "0x119981C", Length = "0x184")]
	[Token(Token = "0x6001A4C")]
	internal static object CreateClientProxyForContextBound(Type type, Object[] activationAttributes) { }

	[Address(RVA = "0x119A9C4", Offset = "0x119A9C4", Length = "0xD0")]
	[Token(Token = "0x6001A51")]
	internal static ClientActivatedIdentity CreateContextBoundObjectIdentity(Type objectType) { }

	[Address(RVA = "0x118F760", Offset = "0x118F760", Length = "0xF8")]
	[Token(Token = "0x6001A53")]
	internal static ServerIdentity CreateWellKnownServerIdentity(Type objectType, string objectUri, WellKnownObjectMode mode) { }

	[Address(RVA = "0x119ADB8", Offset = "0x119ADB8", Length = "0x24C")]
	[Token(Token = "0x6001A58")]
	internal static object DeserializeCallData(Byte[] array) { }

	[Address(RVA = "0x1199FD4", Offset = "0x1199FD4", Length = "0x208")]
	[Token(Token = "0x6001A5B")]
	internal static void DisposeIdentity(Identity ident) { }

	[Address(RVA = "0x11991A8", Offset = "0x11991A8", Length = "0x144")]
	[Token(Token = "0x6001A46")]
	private static MethodBase FindInterfaceMethod(Type type, string methodName, Type[] signature) { }

	[Address(RVA = "0x119968C", Offset = "0x119968C", Length = "0xDC")]
	[Token(Token = "0x6001A50")]
	private static IMessageSink GetClientChannelSinkChain(string url, object channelData, out string objectUri) { }

	[Address(RVA = "0x1197858", Offset = "0x1197858", Length = "0x258")]
	[Token(Token = "0x6001A4D")]
	internal static Identity GetIdentityForUri(string uri) { }

	[Address(RVA = "0x119B2B4", Offset = "0x119B2B4", Length = "0x34C")]
	[Token(Token = "0x6001A5C")]
	internal static Identity GetMessageTargetIdentity(IMessage msg) { }

	[Address(RVA = "0x1198CF8", Offset = "0x1198CF8", Length = "0x2DC")]
	[Token(Token = "0x6001A44")]
	public static MethodBase GetMethodBaseFromMethodMessage(IMethodMessage msg) { }

	[Address(RVA = "0x1198FD4", Offset = "0x1198FD4", Length = "0x1D4")]
	[Token(Token = "0x6001A45")]
	internal static MethodBase GetMethodBaseFromName(Type type, string methodName, Type[] signature) { }

	[Address(RVA = "0x11999A0", Offset = "0x11999A0", Length = "0x78")]
	[Token(Token = "0x6001A5F")]
	private static string GetNormalizedUri(string uri) { }

	[Address(RVA = "0x11992EC", Offset = "0x11992EC", Length = "0xE0")]
	[Token(Token = "0x6001A47")]
	public static void GetObjectData(object obj, SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1199B0C", Offset = "0x1199B0C", Length = "0x4C8")]
	[Token(Token = "0x6001A4F")]
	internal static ClientIdentity GetOrCreateClientIdentity(ObjRef objRef, Type proxyType, out object clientProxy) { }

	[Address(RVA = "0x1198014", Offset = "0x1198014", Length = "0xF4")]
	[Token(Token = "0x6001A55")]
	internal static object GetProxyForRemoteObject(ObjRef objref, Type classToProxy) { }

	[Address(RVA = "0x11981B8", Offset = "0x11981B8", Length = "0x48")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001A43")]
	public static RealProxy GetRealProxy(object proxy) { }

	[Address(RVA = "0x119769C", Offset = "0x119769C", Length = "0x74")]
	[Token(Token = "0x6001A56")]
	internal static object GetRemoteObject(ObjRef objRef, Type proxyType) { }

	[Address(RVA = "0x11977B0", Offset = "0x11977B0", Length = "0xA8")]
	[Token(Token = "0x6001A3D")]
	public static Type GetServerTypeForUri(string URI) { }

	[Address(RVA = "0x1196BF4", Offset = "0x1196BF4", Length = "0x4")]
	[Token(Token = "0x6001A38")]
	internal static MethodBase GetVirtualMethod(Type type, MethodBase method) { }

	[Address(RVA = "0x1196BF0", Offset = "0x1196BF0", Length = "0x4")]
	[Token(Token = "0x6001A37")]
	internal static object InternalExecute(MethodBase method, object obj, Object[] parameters, out Object[] out_args) { }

	[Address(RVA = "0x1196C30", Offset = "0x1196C30", Length = "0x9D8")]
	[Token(Token = "0x6001A3A")]
	internal static IMethodReturnMessage InternalExecuteMessage(MarshalByRefObject target, IMethodCallMessage reqMsg) { }

	[Address(RVA = "0x11993CC", Offset = "0x11993CC", Length = "0x84")]
	[Token(Token = "0x6001A48")]
	public static bool IsOneWay(MethodBase method) { }

	[Address(RVA = "0x1196BF8", Offset = "0x1196BF8", Length = "0x38")]
	[Token(Token = "0x6001A39")]
	public static bool IsTransparentProxy(object proxy) { }

	[Address(RVA = "0x119814C", Offset = "0x119814C", Length = "0x6C")]
	[Token(Token = "0x6001A41")]
	public static ObjRef Marshal(MarshalByRefObject Obj, string ObjURI, Type RequestedType) { }

	[Address(RVA = "0x1198108", Offset = "0x1198108", Length = "0x44")]
	[Token(Token = "0x6001A40")]
	public static ObjRef Marshal(MarshalByRefObject Obj) { }

	[Address(RVA = "0x11982A0", Offset = "0x11982A0", Length = "0x2EC")]
	[Token(Token = "0x6001A42")]
	private static string NewUri() { }

	[Address(RVA = "0x1196BA4", Offset = "0x1196BA4", Length = "0x4C")]
	[Token(Token = "0x6001A5A")]
	private static void RegisterInternalChannels() { }

	[Address(RVA = "0x119858C", Offset = "0x119858C", Length = "0x208")]
	[Token(Token = "0x6001A54")]
	private static void RegisterServerIdentity(ServerIdentity identity) { }

	[Address(RVA = "0x1199A18", Offset = "0x1199A18", Length = "0xF4")]
	[Token(Token = "0x6001A4E")]
	private static string RemoveAppNameFromUri(string uri) { }

	[Address(RVA = "0x119ABAC", Offset = "0x119ABAC", Length = "0x204")]
	[Token(Token = "0x6001A57")]
	internal static Byte[] SerializeCallData(object obj) { }

	[Address(RVA = "0x119B004", Offset = "0x119B004", Length = "0x174")]
	[Token(Token = "0x6001A59")]
	internal static Byte[] SerializeExceptionData(Exception ex) { }

	[Address(RVA = "0x119B600", Offset = "0x119B600", Length = "0x114")]
	[Token(Token = "0x6001A5D")]
	internal static void SetMessageTargetIdentity(IMessage msg, Identity ident) { }

	[Address(RVA = "0x1197AB0", Offset = "0x1197AB0", Length = "0x24C")]
	[Token(Token = "0x6001A3F")]
	public static object Unmarshal(ObjRef objectRef, bool fRefine) { }

	[Address(RVA = "0x118E430", Offset = "0x118E430", Length = "0x58")]
	[Token(Token = "0x6001A3E")]
	public static object Unmarshal(ObjRef objectRef) { }

	[Address(RVA = "0x119B714", Offset = "0x119B714", Length = "0x138")]
	[Token(Token = "0x6001A5E")]
	internal static bool UpdateOutArgObject(ParameterInfo pi, object local, object remote) { }

}

