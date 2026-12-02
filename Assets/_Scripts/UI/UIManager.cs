using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _pocketManagerRef;
    private PocketManager _pocketManager;
    [SerializeField] private TMP_Text _winnerText; //Win screen text
    [SerializeField] private Button _rematchButton; //button to highlight on win



    private void Awake()
    {
        _pocketManager = _pocketManagerRef.GetComponent<PocketManager>();
    }

    private void OnEnable()
    {
        if (_pocketManager != null)
        {
            _pocketManager.WinGame += HandleWinGame;
        }
    }
    private void OnDisable()
    {
        if (_pocketManager != null)
        {
            _pocketManager.WinGame -= HandleWinGame;
        }
    }

    private void HandleWinGame(int winner)
    {
        foreach(Transform child in this.transform)
        {
            if (child.gameObject.name == "WinScreenManager") //open win screen
            {
                InputManager.Instance.SwitchCurrentActionMap("UI");
                _winnerText.text = ("Player " + winner + " IS THE GREATEST OF ALL TIME!!!");
                child.gameObject.SetActive(true);
                EventSystem.current.SetSelectedGameObject(_rematchButton.gameObject); //has to be under object getting set active
                continue;
            }
            else //Close other UI
            {
                child.gameObject.SetActive(false);
            }
        }
    }
}
