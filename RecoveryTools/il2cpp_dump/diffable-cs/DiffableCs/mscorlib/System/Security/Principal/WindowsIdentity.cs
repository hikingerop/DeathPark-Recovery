namespace System.Security.Principal;

[ComVisible(True)]
[Token(Token = "0x2000314")]
public class WindowsIdentity : ClaimsIdentity, IIdentity, IDeserializationCallback, ISerializable, IDisposable
{
	[Token(Token = "0x4000D08")]
	private static IntPtr invalidWindows; //Field offset: 0x0
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000D02")]
	private IntPtr _token; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000D03")]
	private string _type; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000D04")]
	private WindowsAccountType _account; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000D05")]
	private bool _authenticated; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000D06")]
	private string _name; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000D07")]
	private SerializationInfo _info; //Field offset: 0x98

	[Token(Token = "0x170002A9")]
	public virtual string AuthenticationType
	{
		[Address(RVA = "0x1187FFC", Offset = "0x1187FFC", Length = "0x8")]
		[Token(Token = "0x6001986")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002AA")]
	public virtual string Name
	{
		[Address(RVA = "0x1188004", Offset = "0x1188004", Length = "0x68")]
		[Token(Token = "0x6001987")]
		 get { } //Length: 104
	}

	[Address(RVA = "0x1188484", Offset = "0x1188484", Length = "0x48")]
	[Token(Token = "0x600198D")]
	private static WindowsIdentity() { }

	[Address(RVA = "0x1187CD4", Offset = "0x1187CD4", Length = "0x50")]
	[Token(Token = "0x6001981")]
	public WindowsIdentity(IntPtr userToken, string type, WindowsAccountType acctType, bool isAuthenticated) { }

	[Address(RVA = "0x1187E54", Offset = "0x1187E54", Length = "0x28")]
	[Token(Token = "0x6001982")]
	public WindowsIdentity(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1187E7C", Offset = "0x1187E7C", Length = "0x8")]
	[ComVisible(False)]
	[Token(Token = "0x6001983")]
	public override void Dispose() { }

	[Address(RVA = "0x1187FFC", Offset = "0x1187FFC", Length = "0x8")]
	[Token(Token = "0x6001986")]
	public virtual string get_AuthenticationType() { }

	[Address(RVA = "0x1188004", Offset = "0x1188004", Length = "0x68")]
	[Token(Token = "0x6001987")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1187E84", Offset = "0x1187E84", Length = "0x90")]
	[Token(Token = "0x6001984")]
	public static WindowsIdentity GetCurrent() { }

	[Address(RVA = "0x1187F14", Offset = "0x1187F14", Length = "0x4")]
	[Token(Token = "0x600198B")]
	internal static IntPtr GetCurrentToken() { }

	[Address(RVA = "0x118806C", Offset = "0x118806C", Length = "0x4")]
	[Token(Token = "0x600198C")]
	private static string GetTokenName(IntPtr token) { }

	[Address(RVA = "0x1187F18", Offset = "0x1187F18", Length = "0x5C")]
	[Token(Token = "0x6001985")]
	public override WindowsImpersonationContext Impersonate() { }

	[Address(RVA = "0x1187D24", Offset = "0x1187D24", Length = "0x130")]
	[Token(Token = "0x600198A")]
	private void SetToken(IntPtr token) { }

	[Address(RVA = "0x1188070", Offset = "0x1188070", Length = "0x2B8")]
	[Token(Token = "0x6001988")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x1188328", Offset = "0x1188328", Length = "0x15C")]
	[Token(Token = "0x6001989")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

