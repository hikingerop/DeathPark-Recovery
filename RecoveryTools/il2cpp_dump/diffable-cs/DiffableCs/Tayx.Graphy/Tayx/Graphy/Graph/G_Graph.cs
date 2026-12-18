namespace Tayx.Graphy.Graph;

[Token(Token = "0x2000021")]
public abstract class G_Graph : MonoBehaviour
{

	[Address(RVA = "0x179B12C", Offset = "0x179B12C", Length = "0x8")]
	[Token(Token = "0x60000B9")]
	protected G_Graph() { }

	[Token(Token = "0x60000B8")]
	protected abstract void CreatePoints() { }

	[Token(Token = "0x60000B7")]
	protected abstract void UpdateGraph() { }

}

