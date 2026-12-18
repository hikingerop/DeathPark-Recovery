namespace System.Xml.Schema;

[Token(Token = "0x200016D")]
internal sealed class ParticleContentValidator : ContentValidator
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400076F")]
	private SymbolsDictionary symbols; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000770")]
	private Positions positions; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000771")]
	private Stack stack; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000772")]
	private SyntaxTreeNode contentNode; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000773")]
	private bool isPartial; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000774")]
	private int minMaxNodesCount; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000775")]
	private bool enableUpaCheck; //Field offset: 0x40

	[Address(RVA = "0x1694690", Offset = "0x1694690", Length = "0x8")]
	[Token(Token = "0x6000F38")]
	public ParticleContentValidator(XmlSchemaContentType contentType) { }

	[Address(RVA = "0x1694698", Offset = "0x1694698", Length = "0x80")]
	[Token(Token = "0x6000F39")]
	public ParticleContentValidator(XmlSchemaContentType contentType, bool enableUpaCheck) { }

	[Address(RVA = "0x1694C38", Offset = "0x1694C38", Length = "0xE0")]
	[Token(Token = "0x6000F44")]
	public void AddChoice() { }

	[Address(RVA = "0x1694AC4", Offset = "0x1694AC4", Length = "0xE8")]
	[Token(Token = "0x6000F43")]
	private void AddLeafNode(SyntaxTreeNode node) { }

	[Address(RVA = "0x169505C", Offset = "0x169505C", Length = "0xEC")]
	[Token(Token = "0x6000F49")]
	public void AddLeafRange(decimal min, decimal max) { }

	[Address(RVA = "0x1694A1C", Offset = "0x1694A1C", Length = "0xA8")]
	[Token(Token = "0x6000F41")]
	public void AddName(XmlQualifiedName name, object particle) { }

	[Address(RVA = "0x1694BAC", Offset = "0x1694BAC", Length = "0x8C")]
	[Token(Token = "0x6000F42")]
	public void AddNamespaceList(NamespaceList namespaceList, object particle) { }

	[Address(RVA = "0x1694FA4", Offset = "0x1694FA4", Length = "0x5C")]
	[Token(Token = "0x6000F47")]
	public void AddPlus() { }

	[Address(RVA = "0x1695000", Offset = "0x1695000", Length = "0x5C")]
	[Token(Token = "0x6000F48")]
	public void AddQMark() { }

	[Address(RVA = "0x1694D18", Offset = "0x1694D18", Length = "0xE0")]
	[Token(Token = "0x6000F45")]
	public void AddSequence() { }

	[Address(RVA = "0x1694DF8", Offset = "0x1694DF8", Length = "0x5C")]
	[Token(Token = "0x6000F46")]
	public void AddStar() { }

	[Address(RVA = "0x1695CB0", Offset = "0x1695CB0", Length = "0x584")]
	[Token(Token = "0x6000F51")]
	private Int32[][] BuildTransitionTable(BitSet firstpos, BitSet[] followpos, int endMarkerPos) { }

	[Address(RVA = "0x16956AC", Offset = "0x16956AC", Length = "0x2AC")]
	[Token(Token = "0x6000F4C")]
	private BitSet[] CalculateTotalFollowposForRangeNodes(BitSet firstpos, BitSet[] followpos, out BitSet posWithRangeTerminals) { }

	[Address(RVA = "0x1695AC8", Offset = "0x1695AC8", Length = "0x160")]
	[Token(Token = "0x6000F4D")]
	private void CheckCMUPAWithLeafRangeNodes(BitSet curpos) { }

	[Address(RVA = "0x16962D4", Offset = "0x16962D4", Length = "0x1AC")]
	[Token(Token = "0x6000F50")]
	private void CheckUniqueParticleAttribution(BitSet curpos) { }

	[Address(RVA = "0x1695C28", Offset = "0x1695C28", Length = "0x88")]
	[Token(Token = "0x6000F4F")]
	private void CheckUniqueParticleAttribution(BitSet firstpos, BitSet[] followpos) { }

	[Address(RVA = "0x1694894", Offset = "0x1694894", Length = "0x150")]
	[Token(Token = "0x6000F3F")]
	public void CloseGroup() { }

	[Address(RVA = "0x1694E54", Offset = "0x1694E54", Length = "0x150")]
	[Token(Token = "0x6000F4A")]
	private void Closure(InteriorNode node) { }

	[Address(RVA = "0x1694788", Offset = "0x1694788", Length = "0x38")]
	[Token(Token = "0x6000F3C")]
	public virtual bool CompleteValidation(ValidationState context) { }

	[Address(RVA = "0x16949E4", Offset = "0x16949E4", Length = "0x38")]
	[Token(Token = "0x6000F40")]
	public bool Exists(XmlQualifiedName name) { }

	[Address(RVA = "0x1695148", Offset = "0x1695148", Length = "0x564")]
	[Token(Token = "0x6000F4B")]
	public ContentValidator Finish(bool useDFA) { }

	[Address(RVA = "0x1695958", Offset = "0x1695958", Length = "0x170")]
	[Token(Token = "0x6000F4E")]
	private BitSet GetApplicableMinMaxFollowPos(BitSet curpos, BitSet posWithRangeTerminals, BitSet[] minmaxFollowPos) { }

	[Address(RVA = "0x1694718", Offset = "0x1694718", Length = "0x38")]
	[Token(Token = "0x6000F3A")]
	public virtual void InitValidation(ValidationState context) { }

	[Address(RVA = "0x1694870", Offset = "0x1694870", Length = "0x24")]
	[Token(Token = "0x6000F3E")]
	public void OpenGroup() { }

	[Address(RVA = "0x16947C0", Offset = "0x16947C0", Length = "0xB0")]
	[Token(Token = "0x6000F3D")]
	public void Start() { }

	[Address(RVA = "0x1694750", Offset = "0x1694750", Length = "0x38")]
	[Token(Token = "0x6000F3B")]
	public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

}

