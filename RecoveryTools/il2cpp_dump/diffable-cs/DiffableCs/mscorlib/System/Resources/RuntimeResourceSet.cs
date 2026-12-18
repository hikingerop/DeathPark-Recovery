namespace System.Resources;

[Token(Token = "0x200048C")]
internal sealed class RuntimeResourceSet : ResourceSet, IEnumerable
{
	[Token(Token = "0x400120C")]
	internal const int Version = 2; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400120D")]
	private Dictionary<String, ResourceLocator> _resCache; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400120E")]
	private ResourceReader _defaultReader; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400120F")]
	private Dictionary<String, ResourceLocator> _caseInsensitiveTable; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001210")]
	private bool _haveReadFromReader; //Field offset: 0x40

	[Address(RVA = "0x11DD250", Offset = "0x11DD250", Length = "0x130")]
	[Token(Token = "0x60020CD")]
	internal RuntimeResourceSet(string fileName) { }

	[Address(RVA = "0x11DD46C", Offset = "0x11DD46C", Length = "0xF4")]
	[Token(Token = "0x60020CE")]
	internal RuntimeResourceSet(Stream stream) { }

	[Address(RVA = "0x11DD560", Offset = "0x11DD560", Length = "0x140")]
	[Token(Token = "0x60020CF")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x11DD790", Offset = "0x11DD790", Length = "0x4")]
	[Token(Token = "0x60020D0")]
	public virtual IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x11DD794", Offset = "0x11DD794", Length = "0xFC")]
	[Token(Token = "0x60020D2")]
	private IDictionaryEnumerator GetEnumeratorHelper() { }

	[Address(RVA = "0x11DE17C", Offset = "0x11DE17C", Length = "0xC")]
	[Token(Token = "0x60020D5")]
	public virtual object GetObject(string key) { }

	[Address(RVA = "0x11DE188", Offset = "0x11DE188", Length = "0x8")]
	[Token(Token = "0x60020D6")]
	public virtual object GetObject(string key, bool ignoreCase) { }

	[Address(RVA = "0x11DD8CC", Offset = "0x11DD8CC", Length = "0x87C")]
	[Token(Token = "0x60020D7")]
	private object GetObject(string key, bool ignoreCase, bool isString) { }

	[Address(RVA = "0x11DD894", Offset = "0x11DD894", Length = "0x38")]
	[Token(Token = "0x60020D3")]
	public virtual string GetString(string key) { }

	[Address(RVA = "0x11DE148", Offset = "0x11DE148", Length = "0x34")]
	[Token(Token = "0x60020D4")]
	public virtual string GetString(string key, bool ignoreCase) { }

	[Address(RVA = "0x11DE968", Offset = "0x11DE968", Length = "0x184")]
	[Token(Token = "0x60020D8")]
	private object ResolveResourceLocator(ResourceLocator resLocation, string key, Dictionary<String, ResourceLocator> copyOfCache, bool keyInWrongCase) { }

	[Address(RVA = "0x11DD890", Offset = "0x11DD890", Length = "0x4")]
	[Token(Token = "0x60020D1")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

