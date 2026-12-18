namespace Mono.Security.Cryptography;

[Token(Token = "0x2000043")]
internal class KeyPairPersistence
{
	[Token(Token = "0x400013F")]
	private static bool _userPathExists; //Field offset: 0x0
	[Token(Token = "0x4000140")]
	private static string _userPath; //Field offset: 0x8
	[Token(Token = "0x4000141")]
	private static bool _machinePathExists; //Field offset: 0x10
	[Token(Token = "0x4000142")]
	private static string _machinePath; //Field offset: 0x18
	[Token(Token = "0x4000147")]
	private static object lockobj; //Field offset: 0x20
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000143")]
	private CspParameters _params; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000144")]
	private string _keyvalue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000145")]
	private string _filename; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000146")]
	private string _container; //Field offset: 0x28

	[Token(Token = "0x1700001E")]
	private bool CanChange
	{
		[Address(RVA = "0x1134D78", Offset = "0x1134D78", Length = "0x10")]
		[Token(Token = "0x6000125")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000021")]
	private string ContainerName
	{
		[Address(RVA = "0x11341E0", Offset = "0x11341E0", Length = "0x100")]
		[Token(Token = "0x6000128")]
		private get { } //Length: 256
	}

	[Token(Token = "0x1700001A")]
	public string Filename
	{
		[Address(RVA = "0x1134058", Offset = "0x1134058", Length = "0x188")]
		[Token(Token = "0x6000113")]
		 get { } //Length: 392
	}

	[Token(Token = "0x1700001B")]
	public string KeyValue
	{
		[Address(RVA = "0x1134D5C", Offset = "0x1134D5C", Length = "0x8")]
		[Token(Token = "0x6000114")]
		 get { } //Length: 8
		[Address(RVA = "0x1134D64", Offset = "0x1134D64", Length = "0x14")]
		[Token(Token = "0x6000115")]
		 set { } //Length: 20
	}

	[Token(Token = "0x1700001D")]
	private static string MachinePath
	{
		[Address(RVA = "0x11342FC", Offset = "0x11342FC", Length = "0x530")]
		[Token(Token = "0x600011A")]
		private get { } //Length: 1328
	}

	[Token(Token = "0x1700001F")]
	private bool UseDefaultKeyContainer
	{
		[Address(RVA = "0x1135720", Offset = "0x1135720", Length = "0x1C")]
		[Token(Token = "0x6000126")]
		private get { } //Length: 28
	}

	[Token(Token = "0x17000020")]
	private bool UseMachineKeyStore
	{
		[Address(RVA = "0x11342E0", Offset = "0x11342E0", Length = "0x1C")]
		[Token(Token = "0x6000127")]
		private get { } //Length: 28
	}

	[Token(Token = "0x1700001C")]
	private static string UserPath
	{
		[Address(RVA = "0x113482C", Offset = "0x113482C", Length = "0x530")]
		[Token(Token = "0x6000119")]
		private get { } //Length: 1328
	}

	[Address(RVA = "0x113566C", Offset = "0x113566C", Length = "0x4")]
	[Token(Token = "0x600011B")]
	internal static bool _CanSecure(Char* root) { }

	[Address(RVA = "0x113567C", Offset = "0x113567C", Length = "0x4")]
	[Token(Token = "0x600011F")]
	internal static bool _IsMachineProtected(Char* path) { }

	[Address(RVA = "0x1135678", Offset = "0x1135678", Length = "0x4")]
	[Token(Token = "0x600011E")]
	internal static bool _IsUserProtected(Char* path) { }

	[Address(RVA = "0x1135674", Offset = "0x1135674", Length = "0x4")]
	[Token(Token = "0x600011D")]
	internal static bool _ProtectMachine(Char* path) { }

	[Address(RVA = "0x1135670", Offset = "0x1135670", Length = "0x4")]
	[Token(Token = "0x600011C")]
	internal static bool _ProtectUser(Char* path) { }

	[Address(RVA = "0x113573C", Offset = "0x113573C", Length = "0x70")]
	[Token(Token = "0x600012C")]
	private static KeyPairPersistence() { }

	[Address(RVA = "0x1133F3C", Offset = "0x1133F3C", Length = "0x8")]
	[Token(Token = "0x6000111")]
	public KeyPairPersistence(CspParameters parameters) { }

	[Address(RVA = "0x1133F44", Offset = "0x1133F44", Length = "0x80")]
	[Token(Token = "0x6000112")]
	public KeyPairPersistence(CspParameters parameters, string keyPair) { }

	[Address(RVA = "0x1135680", Offset = "0x1135680", Length = "0xA0")]
	[Token(Token = "0x6000120")]
	private static bool CanSecure(string path) { }

	[Address(RVA = "0x1133FC4", Offset = "0x1133FC4", Length = "0x94")]
	[Token(Token = "0x6000129")]
	private CspParameters Copy(CspParameters p) { }

	[Address(RVA = "0x1134EE4", Offset = "0x1134EE4", Length = "0x11C")]
	[Token(Token = "0x600012A")]
	private void FromXml(string xml) { }

	[Address(RVA = "0x1134D78", Offset = "0x1134D78", Length = "0x10")]
	[Token(Token = "0x6000125")]
	private bool get_CanChange() { }

	[Address(RVA = "0x11341E0", Offset = "0x11341E0", Length = "0x100")]
	[Token(Token = "0x6000128")]
	private string get_ContainerName() { }

	[Address(RVA = "0x1134058", Offset = "0x1134058", Length = "0x188")]
	[Token(Token = "0x6000113")]
	public string get_Filename() { }

	[Address(RVA = "0x1134D5C", Offset = "0x1134D5C", Length = "0x8")]
	[Token(Token = "0x6000114")]
	public string get_KeyValue() { }

	[Address(RVA = "0x11342FC", Offset = "0x11342FC", Length = "0x530")]
	[Token(Token = "0x600011A")]
	private static string get_MachinePath() { }

	[Address(RVA = "0x1135720", Offset = "0x1135720", Length = "0x1C")]
	[Token(Token = "0x6000126")]
	private bool get_UseDefaultKeyContainer() { }

	[Address(RVA = "0x11342E0", Offset = "0x11342E0", Length = "0x1C")]
	[Token(Token = "0x6000127")]
	private bool get_UseMachineKeyStore() { }

	[Address(RVA = "0x113482C", Offset = "0x113482C", Length = "0x530")]
	[Token(Token = "0x6000119")]
	private static string get_UserPath() { }

	[Address(RVA = "0x11355DC", Offset = "0x11355DC", Length = "0x90")]
	[Token(Token = "0x6000124")]
	private static bool IsMachineProtected(string path) { }

	[Address(RVA = "0x113554C", Offset = "0x113554C", Length = "0x90")]
	[Token(Token = "0x6000123")]
	private static bool IsUserProtected(string path) { }

	[Address(RVA = "0x1134D88", Offset = "0x1134D88", Length = "0x15C")]
	[Token(Token = "0x6000116")]
	public bool Load() { }

	[Address(RVA = "0x1135418", Offset = "0x1135418", Length = "0x90")]
	[Token(Token = "0x6000122")]
	private static bool ProtectMachine(string path) { }

	[Address(RVA = "0x11354A8", Offset = "0x11354A8", Length = "0x90")]
	[Token(Token = "0x6000121")]
	private static bool ProtectUser(string path) { }

	[Address(RVA = "0x1135538", Offset = "0x1135538", Length = "0x14")]
	[Token(Token = "0x6000118")]
	public void Remove() { }

	[Address(RVA = "0x1135000", Offset = "0x1135000", Length = "0x210")]
	[Token(Token = "0x6000117")]
	public void Save() { }

	[Address(RVA = "0x1134D64", Offset = "0x1134D64", Length = "0x14")]
	[Token(Token = "0x6000115")]
	public void set_KeyValue(string value) { }

	[Address(RVA = "0x1135210", Offset = "0x1135210", Length = "0x208")]
	[Token(Token = "0x600012B")]
	private string ToXml() { }

}

