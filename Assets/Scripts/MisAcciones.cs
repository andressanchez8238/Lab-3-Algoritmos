using UnityEngine;

public class MisAcciones 
{
    public Vector3 ubicacionPlayer;
    public string actionName;

    public MisAcciones(Player player)
    {
        ubicacionPlayer=player.transform.position;
        actionName = player.accion.ToString();
    }
    public Vector3 YoHice()
    {
        Debug.Log("El jugador : "+actionName);
        return ubicacionPlayer;
    }
}
