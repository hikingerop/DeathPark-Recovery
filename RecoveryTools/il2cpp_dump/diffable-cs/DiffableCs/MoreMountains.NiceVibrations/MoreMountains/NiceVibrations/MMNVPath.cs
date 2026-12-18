namespace MoreMountains.NiceVibrations;

[CreateAssetMenu(fileName = "MMNVPathDefinition", menuName = "MoreMountains/NiceVibrations/MMNVPathDefinition")]
[Token(Token = "0x2000004")]
public class MMNVPath : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Header("Swift")]
	[Token(Token = "0x4000006")]
	public bool ForceAlwaysEmbedSwiftSLForFramework; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x4000007")]
	public bool ForceAlwaysEmbedSwiftSLForMainTarget; //Field offset: 0x19
	[FieldOffset(Offset = "0x20")]
	[Header("Bindings")]
	[Token(Token = "0x4000008")]
	public object Header; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000009")]
	public object ModuleMap; //Field offset: 0x28

	[Address(RVA = "0x1114728", Offset = "0x1114728", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public MMNVPath() { }

}

