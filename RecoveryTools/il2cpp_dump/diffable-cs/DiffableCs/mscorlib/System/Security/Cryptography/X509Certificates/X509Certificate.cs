namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x200030D")]
public class X509Certificate : IDisposable, IDeserializationCallback, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CED")]
	private X509CertificateImpl impl; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000CEE")]
	private Byte[] lazyCertHash; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000CEF")]
	private Byte[] lazySerialNumber; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CF0")]
	private string lazyIssuer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CF1")]
	private string lazySubject; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000CF2")]
	private string lazyKeyAlgorithm; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000CF3")]
	private Byte[] lazyKeyAlgorithmParameters; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000CF4")]
	private Byte[] lazyPublicKey; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000CF5")]
	private DateTime lazyNotBefore; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000CF6")]
	private DateTime lazyNotAfter; //Field offset: 0x58

	[Token(Token = "0x17000298")]
	internal X509CertificateImpl Impl
	{
		[Address(RVA = "0x11877B0", Offset = "0x11877B0", Length = "0x8")]
		[Token(Token = "0x600195E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000296")]
	public string Issuer
	{
		[Address(RVA = "0x1186C68", Offset = "0x1186C68", Length = "0x54")]
		[Token(Token = "0x6001947")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000299")]
	internal bool IsValid
	{
		[Address(RVA = "0x11877B8", Offset = "0x11877B8", Length = "0x18")]
		[Token(Token = "0x600195F")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000297")]
	public string Subject
	{
		[Address(RVA = "0x1186CC4", Offset = "0x1186CC4", Length = "0x54")]
		[Token(Token = "0x6001948")]
		 get { } //Length: 84
	}

	[Address(RVA = "0x11867BC", Offset = "0x11867BC", Length = "0x74")]
	[Token(Token = "0x6001940")]
	public X509Certificate() { }

	[Address(RVA = "0x1186830", Offset = "0x1186830", Length = "0x9C")]
	[Token(Token = "0x6001941")]
	public X509Certificate(Byte[] data) { }

	[Address(RVA = "0x1186978", Offset = "0x1186978", Length = "0xA4")]
	[Token(Token = "0x6001942")]
	internal X509Certificate(X509CertificateImpl impl) { }

	[Address(RVA = "0x1186A30", Offset = "0x1186A30", Length = "0xDC")]
	[Token(Token = "0x6001943")]
	public X509Certificate(X509Certificate cert) { }

	[Address(RVA = "0x1186BBC", Offset = "0x1186BBC", Length = "0x3C")]
	[Token(Token = "0x6001944")]
	public X509Certificate(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1186D18", Offset = "0x1186D18", Length = "0x10")]
	[Token(Token = "0x6001949")]
	public override void Dispose() { }

	[Address(RVA = "0x1186D28", Offset = "0x1186D28", Length = "0x14")]
	[Token(Token = "0x600194A")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1186DD0", Offset = "0x1186DD0", Length = "0xD4")]
	[Token(Token = "0x600194C")]
	public override bool Equals(X509Certificate other) { }

	[Address(RVA = "0x1186D3C", Offset = "0x1186D3C", Length = "0x94")]
	[Token(Token = "0x600194B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x118759C", Offset = "0x118759C", Length = "0x148")]
	[Token(Token = "0x600195C")]
	protected static string FormatDate(DateTime date) { }

	[Address(RVA = "0x11877B0", Offset = "0x11877B0", Length = "0x8")]
	[Token(Token = "0x600195E")]
	internal X509CertificateImpl get_Impl() { }

	[Address(RVA = "0x1186C68", Offset = "0x1186C68", Length = "0x54")]
	[Token(Token = "0x6001947")]
	public string get_Issuer() { }

	[Address(RVA = "0x11877B8", Offset = "0x11877B8", Length = "0x18")]
	[Token(Token = "0x600195F")]
	internal bool get_IsValid() { }

	[Address(RVA = "0x1186CC4", Offset = "0x1186CC4", Length = "0x54")]
	[Token(Token = "0x6001948")]
	public string get_Subject() { }

	[Address(RVA = "0x1186EF4", Offset = "0x1186EF4", Length = "0x24")]
	[Token(Token = "0x600194D")]
	public override Byte[] GetCertHash() { }

	[Address(RVA = "0x1186F64", Offset = "0x1186F64", Length = "0x24")]
	[Token(Token = "0x600194E")]
	public override string GetCertHashString() { }

	[Address(RVA = "0x1186FBC", Offset = "0x1186FBC", Length = "0x60")]
	[Token(Token = "0x6001951")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x118701C", Offset = "0x118701C", Length = "0x58")]
	[Token(Token = "0x6001952")]
	public override string GetKeyAlgorithm() { }

	[Address(RVA = "0x1187074", Offset = "0x1187074", Length = "0x5C")]
	[Token(Token = "0x6001953")]
	public override Byte[] GetKeyAlgorithmParameters() { }

	[Address(RVA = "0x11876E4", Offset = "0x11876E4", Length = "0x9C")]
	[Token(Token = "0x600195A")]
	internal DateTime GetNotAfter() { }

	[Address(RVA = "0x1187500", Offset = "0x1187500", Length = "0x9C")]
	[Token(Token = "0x600195B")]
	internal DateTime GetNotBefore() { }

	[Address(RVA = "0x11870D0", Offset = "0x11870D0", Length = "0x5C")]
	[Token(Token = "0x6001954")]
	public override Byte[] GetPublicKey() { }

	[Address(RVA = "0x1186F88", Offset = "0x1186F88", Length = "0x34")]
	[Token(Token = "0x6001950")]
	public override Byte[] GetRawCertData() { }

	[Address(RVA = "0x1186F18", Offset = "0x1186F18", Length = "0x4C")]
	[Token(Token = "0x600194F")]
	private Byte[] GetRawCertHash() { }

	[Address(RVA = "0x1186EA4", Offset = "0x1186EA4", Length = "0x50")]
	[Token(Token = "0x6001957")]
	private Byte[] GetRawSerialNumber() { }

	[Address(RVA = "0x118712C", Offset = "0x118712C", Length = "0x68")]
	[Token(Token = "0x6001955")]
	public override Byte[] GetSerialNumber() { }

	[Address(RVA = "0x1187194", Offset = "0x1187194", Length = "0x24")]
	[Token(Token = "0x6001956")]
	public override string GetSerialNumberString() { }

	[Address(RVA = "0x1187780", Offset = "0x1187780", Length = "0x30")]
	[Token(Token = "0x600195D")]
	internal void ImportHandle(X509CertificateImpl impl) { }

	[Address(RVA = "0x1186698", Offset = "0x1186698", Length = "0xB4")]
	[Token(Token = "0x600193F")]
	public override void Reset() { }

	[Address(RVA = "0x1186C30", Offset = "0x1186C30", Length = "0x38")]
	[Token(Token = "0x6001946")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x1186BF8", Offset = "0x1186BF8", Length = "0x38")]
	[Token(Token = "0x6001945")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1186CBC", Offset = "0x1186CBC", Length = "0x8")]
	[Token(Token = "0x6001960")]
	internal void ThrowIfInvalid() { }

	[Address(RVA = "0x11871B8", Offset = "0x11871B8", Length = "0x14")]
	[Token(Token = "0x6001958")]
	public virtual string ToString() { }

	[Address(RVA = "0x11871CC", Offset = "0x11871CC", Length = "0x320")]
	[Token(Token = "0x6001959")]
	public override string ToString(bool fVerbose) { }

}

