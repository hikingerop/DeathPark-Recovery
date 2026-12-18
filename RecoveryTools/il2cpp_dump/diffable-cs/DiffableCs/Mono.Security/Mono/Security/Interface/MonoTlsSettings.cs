namespace Mono.Security.Interface;

[Token(Token = "0x2000032")]
public sealed class MonoTlsSettings
{
	[Token(Token = "0x40001F4")]
	private static MonoTlsSettings defaultSettings; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001E2")]
	private MonoRemoteCertificateValidationCallback <RemoteCertificateValidationCallback>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001E3")]
	private MonoLocalCertificateSelectionCallback <ClientCertificateSelectionCallback>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001E4")]
	private Nullable<DateTime> <CertificateValidationTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001E5")]
	private X509CertificateCollection <TrustAnchors>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001E6")]
	private object <UserSettings>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001E7")]
	private String[] <CertificateSearchPaths>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001E8")]
	private bool <SendCloseNotify>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001E9")]
	private String[] <ClientCertificateIssuers>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001EA")]
	private bool <DisallowUnauthenticatedCertificateRequest>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40001EB")]
	private Nullable<TlsProtocols> <EnabledProtocols>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40001EC")]
	private CipherSuiteCode[] <EnabledCiphers>k__BackingField; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40001ED")]
	private bool cloned; //Field offset: 0x70
	[FieldOffset(Offset = "0x71")]
	[Token(Token = "0x40001EE")]
	private bool checkCertName; //Field offset: 0x71
	[FieldOffset(Offset = "0x72")]
	[Token(Token = "0x40001EF")]
	private bool checkCertRevocationStatus; //Field offset: 0x72
	[FieldOffset(Offset = "0x73")]
	[Token(Token = "0x40001F0")]
	private Nullable<Boolean> useServicePointManagerCallback; //Field offset: 0x73
	[FieldOffset(Offset = "0x75")]
	[Token(Token = "0x40001F1")]
	private bool skipSystemValidators; //Field offset: 0x75
	[FieldOffset(Offset = "0x76")]
	[Token(Token = "0x40001F2")]
	private bool callbackNeedsChain; //Field offset: 0x76
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40001F3")]
	private ICertificateValidator certificateValidator; //Field offset: 0x78

	[Token(Token = "0x1700006C")]
	public bool CallbackNeedsCertificateChain
	{
		[Address(RVA = "0x1108F30", Offset = "0x1108F30", Length = "0x8")]
		[Token(Token = "0x600013D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000070")]
	internal String[] CertificateSearchPaths
	{
		[Address(RVA = "0x1108F6C", Offset = "0x1108F6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000144")]
		internal get { } //Length: 8
		[Address(RVA = "0x1108F74", Offset = "0x1108F74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000145")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700006D")]
	public Nullable<DateTime> CertificateValidationTime
	{
		[Address(RVA = "0x1108F38", Offset = "0x1108F38", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600013E")]
		 get { } //Length: 12
		[Address(RVA = "0x1108F44", Offset = "0x1108F44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600013F")]
		 set { } //Length: 8
	}

	[Obsolete("Do not use outside System.dll!")]
	[Token(Token = "0x17000077")]
	public ICertificateValidator CertificateValidator
	{
		[Address(RVA = "0x11090DC", Offset = "0x11090DC", Length = "0x8")]
		[Token(Token = "0x6000153")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000072")]
	public String[] ClientCertificateIssuers
	{
		[Address(RVA = "0x1108F8C", Offset = "0x1108F8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000148")]
		 get { } //Length: 8
		[Address(RVA = "0x1108F94", Offset = "0x1108F94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000149")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700006A")]
	public MonoLocalCertificateSelectionCallback ClientCertificateSelectionCallback
	{
		[Address(RVA = "0x1108F10", Offset = "0x1108F10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000139")]
		 get { } //Length: 8
		[Address(RVA = "0x1108F18", Offset = "0x1108F18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600013A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000076")]
	public static MonoTlsSettings DefaultSettings
	{
		[Address(RVA = "0x1108FE0", Offset = "0x1108FE0", Length = "0x8C")]
		[Token(Token = "0x6000151")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000073")]
	public bool DisallowUnauthenticatedCertificateRequest
	{
		[Address(RVA = "0x1108F9C", Offset = "0x1108F9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600014A")]
		 get { } //Length: 8
		[Address(RVA = "0x1108FA4", Offset = "0x1108FA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600014B")]
		 set { } //Length: 8
	}

	[CLSCompliant(False)]
	[Token(Token = "0x17000075")]
	public CipherSuiteCode[] EnabledCiphers
	{
		[Address(RVA = "0x1108FBC", Offset = "0x1108FBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600014E")]
		 get { } //Length: 8
		[Address(RVA = "0x1108FC4", Offset = "0x1108FC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600014F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000074")]
	public Nullable<TlsProtocols> EnabledProtocols
	{
		[Address(RVA = "0x1108FAC", Offset = "0x1108FAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600014C")]
		 get { } //Length: 8
		[Address(RVA = "0x1108FB4", Offset = "0x1108FB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600014D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000069")]
	public MonoRemoteCertificateValidationCallback RemoteCertificateValidationCallback
	{
		[Address(RVA = "0x1108F00", Offset = "0x1108F00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000137")]
		 get { } //Length: 8
		[Address(RVA = "0x1108F08", Offset = "0x1108F08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000138")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000071")]
	internal bool SendCloseNotify
	{
		[Address(RVA = "0x1108F7C", Offset = "0x1108F7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000146")]
		internal get { } //Length: 8
		[Address(RVA = "0x1108F84", Offset = "0x1108F84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000147")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700006E")]
	public X509CertificateCollection TrustAnchors
	{
		[Address(RVA = "0x1108F4C", Offset = "0x1108F4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000140")]
		 get { } //Length: 8
		[Address(RVA = "0x1108F54", Offset = "0x1108F54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000141")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700006F")]
	public object UserSettings
	{
		[Address(RVA = "0x1108F5C", Offset = "0x1108F5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000142")]
		 get { } //Length: 8
		[Address(RVA = "0x1108F64", Offset = "0x1108F64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000143")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700006B")]
	public Nullable<Boolean> UseServicePointManagerCallback
	{
		[Address(RVA = "0x1108F20", Offset = "0x1108F20", Length = "0x8")]
		[Token(Token = "0x600013B")]
		 get { } //Length: 8
		[Address(RVA = "0x1108F28", Offset = "0x1108F28", Length = "0x8")]
		[Token(Token = "0x600013C")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1109158", Offset = "0x1109158", Length = "0x134")]
	[Token(Token = "0x6000156")]
	private MonoTlsSettings(MonoTlsSettings other) { }

	[Address(RVA = "0x1108FCC", Offset = "0x1108FCC", Length = "0x14")]
	[Token(Token = "0x6000150")]
	public MonoTlsSettings() { }

	[Address(RVA = "0x1109084", Offset = "0x1109084", Length = "0x58")]
	[Token(Token = "0x6000155")]
	public MonoTlsSettings Clone() { }

	[Address(RVA = "0x11090E4", Offset = "0x11090E4", Length = "0x74")]
	[Obsolete("Do not use outside System.dll!")]
	[Token(Token = "0x6000154")]
	public MonoTlsSettings CloneWithValidator(ICertificateValidator validator) { }

	[Address(RVA = "0x110906C", Offset = "0x110906C", Length = "0x18")]
	[Token(Token = "0x6000152")]
	public static MonoTlsSettings CopyDefaultSettings() { }

	[Address(RVA = "0x1108F30", Offset = "0x1108F30", Length = "0x8")]
	[Token(Token = "0x600013D")]
	public bool get_CallbackNeedsCertificateChain() { }

	[Address(RVA = "0x1108F6C", Offset = "0x1108F6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000144")]
	internal String[] get_CertificateSearchPaths() { }

	[Address(RVA = "0x1108F38", Offset = "0x1108F38", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600013E")]
	public Nullable<DateTime> get_CertificateValidationTime() { }

	[Address(RVA = "0x11090DC", Offset = "0x11090DC", Length = "0x8")]
	[Token(Token = "0x6000153")]
	public ICertificateValidator get_CertificateValidator() { }

	[Address(RVA = "0x1108F8C", Offset = "0x1108F8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000148")]
	public String[] get_ClientCertificateIssuers() { }

	[Address(RVA = "0x1108F10", Offset = "0x1108F10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000139")]
	public MonoLocalCertificateSelectionCallback get_ClientCertificateSelectionCallback() { }

	[Address(RVA = "0x1108FE0", Offset = "0x1108FE0", Length = "0x8C")]
	[Token(Token = "0x6000151")]
	public static MonoTlsSettings get_DefaultSettings() { }

	[Address(RVA = "0x1108F9C", Offset = "0x1108F9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600014A")]
	public bool get_DisallowUnauthenticatedCertificateRequest() { }

	[Address(RVA = "0x1108FBC", Offset = "0x1108FBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600014E")]
	public CipherSuiteCode[] get_EnabledCiphers() { }

	[Address(RVA = "0x1108FAC", Offset = "0x1108FAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600014C")]
	public Nullable<TlsProtocols> get_EnabledProtocols() { }

	[Address(RVA = "0x1108F00", Offset = "0x1108F00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000137")]
	public MonoRemoteCertificateValidationCallback get_RemoteCertificateValidationCallback() { }

	[Address(RVA = "0x1108F7C", Offset = "0x1108F7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000146")]
	internal bool get_SendCloseNotify() { }

	[Address(RVA = "0x1108F4C", Offset = "0x1108F4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000140")]
	public X509CertificateCollection get_TrustAnchors() { }

	[Address(RVA = "0x1108F5C", Offset = "0x1108F5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000142")]
	public object get_UserSettings() { }

	[Address(RVA = "0x1108F20", Offset = "0x1108F20", Length = "0x8")]
	[Token(Token = "0x600013B")]
	public Nullable<Boolean> get_UseServicePointManagerCallback() { }

	[Address(RVA = "0x1108F74", Offset = "0x1108F74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000145")]
	internal void set_CertificateSearchPaths(String[] value) { }

	[Address(RVA = "0x1108F44", Offset = "0x1108F44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600013F")]
	public void set_CertificateValidationTime(Nullable<DateTime> value) { }

	[Address(RVA = "0x1108F94", Offset = "0x1108F94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000149")]
	public void set_ClientCertificateIssuers(String[] value) { }

	[Address(RVA = "0x1108F18", Offset = "0x1108F18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600013A")]
	public void set_ClientCertificateSelectionCallback(MonoLocalCertificateSelectionCallback value) { }

	[Address(RVA = "0x1108FA4", Offset = "0x1108FA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600014B")]
	public void set_DisallowUnauthenticatedCertificateRequest(bool value) { }

	[Address(RVA = "0x1108FC4", Offset = "0x1108FC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600014F")]
	public void set_EnabledCiphers(CipherSuiteCode[] value) { }

	[Address(RVA = "0x1108FB4", Offset = "0x1108FB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600014D")]
	public void set_EnabledProtocols(Nullable<TlsProtocols> value) { }

	[Address(RVA = "0x1108F08", Offset = "0x1108F08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000138")]
	public void set_RemoteCertificateValidationCallback(MonoRemoteCertificateValidationCallback value) { }

	[Address(RVA = "0x1108F84", Offset = "0x1108F84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000147")]
	internal void set_SendCloseNotify(bool value) { }

	[Address(RVA = "0x1108F54", Offset = "0x1108F54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000141")]
	public void set_TrustAnchors(X509CertificateCollection value) { }

	[Address(RVA = "0x1108F64", Offset = "0x1108F64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000143")]
	public void set_UserSettings(object value) { }

	[Address(RVA = "0x1108F28", Offset = "0x1108F28", Length = "0x8")]
	[Token(Token = "0x600013C")]
	public void set_UseServicePointManagerCallback(Nullable<Boolean> value) { }

}

