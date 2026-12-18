namespace Internal.Cryptography.Pal;

[Token(Token = "0x200006E")]
internal struct CertificateData
{
	[CompilerGenerated]
	[Token(Token = "0x2000070")]
	private sealed class <ReadReverseRdns>d__21 : IEnumerable<KeyValuePair`2<String, String>>, IEnumerable, IEnumerator<KeyValuePair`2<String, String>>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000154")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000155")]
		private KeyValuePair<String, String> <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000156")]
		private int <>l__initialThreadId; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000157")]
		private X500DistinguishedName name; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000158")]
		public X500DistinguishedName <>3__name; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000159")]
		private Stack<DerSequenceReader> <rdnReaders>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400015A")]
		private DerSequenceReader <rdnReader>5__3; //Field offset: 0x48

		[Token(Token = "0x17000053")]
		private override KeyValuePair<String, String> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current
		{
			[Address(RVA = "0x1437C4C", Offset = "0x1437C4C", Length = "0xC")]
			[DebuggerHidden]
			[Token(Token = "0x600018B")]
			private get { } //Length: 12
		}

		[Token(Token = "0x17000054")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1437C90", Offset = "0x1437C90", Length = "0x5C")]
			[DebuggerHidden]
			[Token(Token = "0x600018D")]
			private get { } //Length: 92
		}

		[Address(RVA = "0x1437974", Offset = "0x1437974", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000188")]
		public <ReadReverseRdns>d__21(int <>1__state) { }

		[Address(RVA = "0x14379AC", Offset = "0x14379AC", Length = "0x2A0")]
		[Token(Token = "0x600018A")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1437CEC", Offset = "0x1437CEC", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x600018E")]
		private override IEnumerator<KeyValuePair`2<String, String>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.String>>.GetEnumerator() { }

		[Address(RVA = "0x1437C4C", Offset = "0x1437C4C", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x600018B")]
		private override KeyValuePair<String, String> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_Current() { }

		[Address(RVA = "0x1437D88", Offset = "0x1437D88", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600018F")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1437C90", Offset = "0x1437C90", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x600018D")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1437C58", Offset = "0x1437C58", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600018C")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x14379A8", Offset = "0x14379A8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000189")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x200006F")]
	public struct AlgorithmIdentifier
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000152")]
		internal string AlgorithmId; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000153")]
		internal Byte[] Parameters; //Field offset: 0x8

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000142")]
	internal Byte[] RawData; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000143")]
	internal Byte[] SubjectPublicKeyInfo; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000144")]
	internal int Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000145")]
	internal Byte[] SerialNumber; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000146")]
	internal AlgorithmIdentifier TbsSignature; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000147")]
	internal X500DistinguishedName Issuer; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000148")]
	internal DateTime NotBefore; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000149")]
	internal DateTime NotAfter; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400014A")]
	internal X500DistinguishedName Subject; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400014B")]
	internal AlgorithmIdentifier PublicKeyAlgorithm; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400014C")]
	internal Byte[] PublicKey; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400014D")]
	internal Byte[] IssuerUniqueId; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400014E")]
	internal Byte[] SubjectUniqueId; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400014F")]
	internal List<X509Extension> Extensions; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000150")]
	internal AlgorithmIdentifier SignatureAlgorithm; //Field offset: 0x80
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000151")]
	internal Byte[] SignatureValue; //Field offset: 0x90

	[Address(RVA = "0x1436368", Offset = "0x1436368", Length = "0x704")]
	[Token(Token = "0x6000183")]
	internal CertificateData(Byte[] rawData) { }

	[Address(RVA = "0x1437744", Offset = "0x1437744", Length = "0x1BC")]
	[Token(Token = "0x6000186")]
	private static string FindAltNameMatch(Byte[] extensionBytes, GeneralNameType matchType, string otherOid) { }

	[Address(RVA = "0x1436A6C", Offset = "0x1436A6C", Length = "0x7E0")]
	[Token(Token = "0x6000184")]
	public string GetNameInfo(X509NameType nameType, bool forIssuer) { }

	[Address(RVA = "0x143724C", Offset = "0x143724C", Length = "0x4F8")]
	[Token(Token = "0x6000185")]
	private static string GetSimpleNameInfo(X500DistinguishedName name) { }

	[Address(RVA = "0x1437900", Offset = "0x1437900", Length = "0x74")]
	[IteratorStateMachine(typeof(<ReadReverseRdns>d__21))]
	[Token(Token = "0x6000187")]
	private static IEnumerable<KeyValuePair`2<String, String>> ReadReverseRdns(X500DistinguishedName name) { }

}

