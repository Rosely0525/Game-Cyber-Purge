using UnityEngine;
using UnityEngine.EventSystems;

public class ControladorPaneles : MonoBehaviour
{
    public GameObject panelControles;
    [SerializeField] private GameObject panelMenu;
    [SerializeField] private GameObject botonCerrar;
    [SerializeField] private GameObject botonControles;

    public void AbrirControles()
    {
        if (panelControles == null) return;

        if (panelMenu != null) panelMenu.SetActive(false);
        panelControles.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(botonCerrar);
    }

    public void CerrarControles()
    {
        if (panelControles == null) return;

        panelControles.SetActive(false);
        if (panelMenu != null) panelMenu.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(botonControles);
    }
}
