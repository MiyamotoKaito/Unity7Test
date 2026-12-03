using Test;
using UnityEngine;
namespace Player;

public class PlayerEntity : MonoBehaviour
{
    // 定数に埋め込み文字
    const string PLAYERMONEY = $"Player Money: {{0}}";
    private Money _money;
    private void Awake()
    {
        _money = new Money(100);
    }
    private void Start()
    {
        Debug.Log(_money.Amount);
        _money = new Money(_money.Amount + 50);
        Debug.Log(_money.Amount);
    }
}
