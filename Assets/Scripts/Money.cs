namespace Test;

/// <summary>
/// レコード修飾子を付けた構造体
/// </summary>
/// <param name="Amount">プライマリコンストラクタを使った値の初期化</param>
public record struct Money(int Amount)
{
    public readonly int Amount = Amount;
}