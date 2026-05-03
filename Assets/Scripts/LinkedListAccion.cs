using System;
using System.Collections;
using UnityEngine;

public class LinkedListAccion : LinkedList<MisAcciones>
{
    public void GuardarAccion()
    {
            MisAcciones Acciones = new MisAcciones(GameManager.Instance.player);
            base.Add(Acciones);
    }
    public IEnumerator ReproducirAcciones()
    {
        Node<MisAcciones> Evaluator = head;
        while (Evaluator != null)
        {
            MisAcciones accion = Evaluator.Value;
            GameManager.Instance.player.transform.position = accion.YoHice();
            yield return new WaitForSeconds(2f);
            Evaluator = Evaluator.Next;
        }

    }
}
