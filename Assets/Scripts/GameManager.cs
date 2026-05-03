using UnityEngine;
using Sirenix.OdinInspector;

public class GameManager : MonoBehaviour
{
    public Player player;
    private LinkedListAccion AccionPlayer=new();
    public static GameManager Instance;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {

    }

    void Update()
    {
        
    }
    [Button]
    public void PlayerMove()
    {
        player.accion = PlayerAction.mover;
        player.canMove = true;
        AccionPlayer.GuardarAccion();
    }
    [Button]
    public void PlayerAtack()
    {
        player.accion = PlayerAction.atacar;
        AccionPlayer.GuardarAccion();
    }
    [Button]
    public void PlayerDefense()
    {
        player.accion = PlayerAction.defender;
        AccionPlayer.GuardarAccion();

    }
    [Button]
    public void ReproducirGame()
    {
        StartCoroutine(AccionPlayer.ReproducirAcciones());
    }
}
