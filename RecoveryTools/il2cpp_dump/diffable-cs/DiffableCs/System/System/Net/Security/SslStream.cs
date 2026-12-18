namespace System.Net.Security;

[Token(Token = "0x20002C3")]
public class SslStream : AuthenticatedStream
{
	[CompilerGenerated]
	[Token(Token = "0x20002C4")]
	private sealed class <>c__DisplayClass21_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CBC")]
		public LocalCertificateSelectionCallback callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000CBD")]
		public SslStream <>4__this; //Field offset: 0x18

		[Address(RVA = "0x16D5A3C", Offset = "0x16D5A3C", Length = "0x8")]
		[Token(Token = "0x600125A")]
		public <>c__DisplayClass21_0() { }

		[Address(RVA = "0x16D6150", Offset = "0x16D6150", Length = "0x38")]
		[Token(Token = "0x600125B")]
		internal X509Certificate <SetAndVerifySelectionCallback>b__0(string t, X509CertificateCollection lc, X509Certificate rc, String[] ai) { }

	}

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000CB6")]
	private MobileTlsProvider provider; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000CB7")]
	private MonoTlsSettings settings; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000CB8")]
	private RemoteCertificateValidationCallback validationCallback; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000CB9")]
	private LocalCertificateSelectionCallback selectionCallback; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000CBA")]
	private MobileAuthenticatedStream impl; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000CBB")]
	private bool explicitSettings; //Field offset: 0x60

	[Token(Token = "0x17000403")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x16D5BC4", Offset = "0x16D5BC4", Length = "0x18")]
		[Token(Token = "0x6001244")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000402")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x16D5BBC", Offset = "0x16D5BBC", Length = "0x8")]
		[Token(Token = "0x6001243")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000404")]
	public virtual bool CanTimeout
	{
		[Address(RVA = "0x16D5BDC", Offset = "0x16D5BDC", Length = "0x1C")]
		[Token(Token = "0x6001245")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000405")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x16D5BF8", Offset = "0x16D5BF8", Length = "0x18")]
		[Token(Token = "0x6001246")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170003FE")]
	internal MobileAuthenticatedStream Impl
	{
		[Address(RVA = "0x16D5540", Offset = "0x16D5540", Length = "0x18")]
		[Token(Token = "0x6001235")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170003FF")]
	internal string InternalTargetHost
	{
		[Address(RVA = "0x16D55B0", Offset = "0x16D55B0", Length = "0x24")]
		[Token(Token = "0x6001236")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x17000400")]
	public virtual bool IsAuthenticated
	{
		[Address(RVA = "0x16D5B6C", Offset = "0x16D5B6C", Length = "0x2C")]
		[Token(Token = "0x6001241")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000408")]
	public virtual long Length
	{
		[Address(RVA = "0x16D5CE0", Offset = "0x16D5CE0", Length = "0x28")]
		[Token(Token = "0x600124B")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000401")]
	public override X509Certificate LocalCertificate
	{
		[Address(RVA = "0x16D5B98", Offset = "0x16D5B98", Length = "0x24")]
		[Token(Token = "0x6001242")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000409")]
	public virtual long Position
	{
		[Address(RVA = "0x16D5D08", Offset = "0x16D5D08", Length = "0x28")]
		[Token(Token = "0x600124C")]
		 get { } //Length: 40
		[Address(RVA = "0x16D5D30", Offset = "0x16D5D30", Length = "0x58")]
		[Token(Token = "0x600124D")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000406")]
	public virtual int ReadTimeout
	{
		[Address(RVA = "0x16D5C10", Offset = "0x16D5C10", Length = "0x2C")]
		[Token(Token = "0x6001247")]
		 get { } //Length: 44
		[Address(RVA = "0x16D5C3C", Offset = "0x16D5C3C", Length = "0x3C")]
		[Token(Token = "0x6001248")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000407")]
	public virtual int WriteTimeout
	{
		[Address(RVA = "0x16D5C78", Offset = "0x16D5C78", Length = "0x2C")]
		[Token(Token = "0x6001249")]
		 get { } //Length: 44
		[Address(RVA = "0x16D5CA4", Offset = "0x16D5CA4", Length = "0x3C")]
		[Token(Token = "0x600124A")]
		 set { } //Length: 60
	}

	[Address(RVA = "0x16D5644", Offset = "0x16D5644", Length = "0x8")]
	[Token(Token = "0x6001238")]
	public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback) { }

	[Address(RVA = "0x16D564C", Offset = "0x16D564C", Length = "0x8C")]
	[Token(Token = "0x6001239")]
	public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback, LocalCertificateSelectionCallback userCertificateSelectionCallback) { }

	[Address(RVA = "0x16D5914", Offset = "0x16D5914", Length = "0x128")]
	[Token(Token = "0x600123A")]
	internal SslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings) { }

	[Address(RVA = "0x16D5A44", Offset = "0x16D5A44", Length = "0x54")]
	[Token(Token = "0x600123D")]
	public override void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	[Address(RVA = "0x16D5B18", Offset = "0x16D5B18", Length = "0x54")]
	[Token(Token = "0x6001240")]
	public override Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	[Address(RVA = "0x16D5A98", Offset = "0x16D5A98", Length = "0x74")]
	[Token(Token = "0x600123E")]
	public override IAsyncResult BeginAuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation, AsyncCallback asyncCallback, object asyncState) { }

	[Address(RVA = "0x16D6010", Offset = "0x16D6010", Length = "0x6C")]
	[Token(Token = "0x6001256")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x16D60D8", Offset = "0x16D60D8", Length = "0x6C")]
	[Token(Token = "0x6001258")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x16D5558", Offset = "0x16D5558", Length = "0x58")]
	[Token(Token = "0x6001250")]
	private void CheckDisposed() { }

	[Address(RVA = "0x16D5E00", Offset = "0x16D5E00", Length = "0xB0")]
	[Token(Token = "0x6001251")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x16D5B0C", Offset = "0x16D5B0C", Length = "0xC")]
	[Token(Token = "0x600123F")]
	public override void EndAuthenticateAsClient(IAsyncResult asyncResult) { }

	[Address(RVA = "0x16D607C", Offset = "0x16D607C", Length = "0x5C")]
	[Token(Token = "0x6001257")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x16D6144", Offset = "0x16D6144", Length = "0xC")]
	[Token(Token = "0x6001259")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x16D5DE0", Offset = "0x16D5DE0", Length = "0x20")]
	[Token(Token = "0x600124F")]
	public virtual void Flush() { }

	[Address(RVA = "0x16D5BC4", Offset = "0x16D5BC4", Length = "0x18")]
	[Token(Token = "0x6001244")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x16D5BBC", Offset = "0x16D5BBC", Length = "0x8")]
	[Token(Token = "0x6001243")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x16D5BDC", Offset = "0x16D5BDC", Length = "0x1C")]
	[Token(Token = "0x6001245")]
	public virtual bool get_CanTimeout() { }

	[Address(RVA = "0x16D5BF8", Offset = "0x16D5BF8", Length = "0x18")]
	[Token(Token = "0x6001246")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x16D5540", Offset = "0x16D5540", Length = "0x18")]
	[Token(Token = "0x6001235")]
	internal MobileAuthenticatedStream get_Impl() { }

	[Address(RVA = "0x16D55B0", Offset = "0x16D55B0", Length = "0x24")]
	[Token(Token = "0x6001236")]
	internal string get_InternalTargetHost() { }

	[Address(RVA = "0x16D5B6C", Offset = "0x16D5B6C", Length = "0x2C")]
	[Token(Token = "0x6001241")]
	public virtual bool get_IsAuthenticated() { }

	[Address(RVA = "0x16D5CE0", Offset = "0x16D5CE0", Length = "0x28")]
	[Token(Token = "0x600124B")]
	public virtual long get_Length() { }

	[Address(RVA = "0x16D5B98", Offset = "0x16D5B98", Length = "0x24")]
	[Token(Token = "0x6001242")]
	public override X509Certificate get_LocalCertificate() { }

	[Address(RVA = "0x16D5D08", Offset = "0x16D5D08", Length = "0x28")]
	[Token(Token = "0x600124C")]
	public virtual long get_Position() { }

	[Address(RVA = "0x16D5C10", Offset = "0x16D5C10", Length = "0x2C")]
	[Token(Token = "0x6001247")]
	public virtual int get_ReadTimeout() { }

	[Address(RVA = "0x16D5C78", Offset = "0x16D5C78", Length = "0x2C")]
	[Token(Token = "0x6001249")]
	public virtual int get_WriteTimeout() { }

	[Address(RVA = "0x16D55D4", Offset = "0x16D55D4", Length = "0x70")]
	[Token(Token = "0x6001237")]
	private static MobileTlsProvider GetProvider() { }

	[Address(RVA = "0x16D5EB0", Offset = "0x16D5EB0", Length = "0x54")]
	[Token(Token = "0x6001252")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x16D5F58", Offset = "0x16D5F58", Length = "0x5C")]
	[Token(Token = "0x6001254")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x16D5D88", Offset = "0x16D5D88", Length = "0x58")]
	[Token(Token = "0x600124E")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x16D5D30", Offset = "0x16D5D30", Length = "0x58")]
	[Token(Token = "0x600124D")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x16D5C3C", Offset = "0x16D5C3C", Length = "0x3C")]
	[Token(Token = "0x6001248")]
	public virtual void set_ReadTimeout(int value) { }

	[Address(RVA = "0x16D5CA4", Offset = "0x16D5CA4", Length = "0x3C")]
	[Token(Token = "0x600124A")]
	public virtual void set_WriteTimeout(int value) { }

	[Address(RVA = "0x16D57A8", Offset = "0x16D57A8", Length = "0x16C")]
	[Token(Token = "0x600123C")]
	private void SetAndVerifySelectionCallback(LocalCertificateSelectionCallback callback) { }

	[Address(RVA = "0x16D56D8", Offset = "0x16D56D8", Length = "0xD0")]
	[Token(Token = "0x600123B")]
	private void SetAndVerifyValidationCallback(RemoteCertificateValidationCallback callback) { }

	[Address(RVA = "0x16D5F04", Offset = "0x16D5F04", Length = "0x54")]
	[Token(Token = "0x6001253")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x16D5FB4", Offset = "0x16D5FB4", Length = "0x5C")]
	[Token(Token = "0x6001255")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

