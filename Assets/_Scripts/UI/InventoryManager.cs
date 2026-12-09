using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class InventoryManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _powerUpUIRef;
    private PowerUpUI _powerUpUIScript;
    [SerializeField] private TMP_Text _swapText; //Swapping UI
    [SerializeField] private GameObject _controlsText;
    [SerializeField] private TMP_Text _slotDescription;
    [SerializeField] private Image _cantUsePUUI;
    [SerializeField] private GameObject _turnManagerRef; //TurnManager to switch turn -- switch turn in Toss Function and BallsStopped Event
    private TurnManager _turnManager;
    [SerializeField] private GameObject _pocketManagerRef;
    private PocketManager _pocketManager;
    [SerializeField] private GameObject _cueBall; //For controlling just the cue ball
    [SerializeField] private Image _imagePU; //Using power up pop up UI
    [SerializeField] private TMP_Text _titleTextPU; 
    [SerializeField] private TMP_Text _nameTextPU;
    [SerializeField] private TMP_Text _descriptionTextPU;
    [SerializeField] private GameObject _vfxPU; //VFX
    [SerializeField] private GameObject _vfxSabotage;



    [Header("Containers")] //inventory size is always maxed at 3
    [SerializeField] private Image[] _slots = new Image[3];
    [SerializeField] private List<SO_PowerUp> _availablePUs = new List<SO_PowerUp>();
    private List<SO_PowerUp> _usedPUs = new List<SO_PowerUp>(); //Which power ups were used last turn but you are still shooting
    public List<SO_PowerUp> usingPUs { get; private set; } = new List<SO_PowerUp>(); //Which powerups are being used this turn
    private List<SO_PowerUp> _opPUs = new List<SO_PowerUp>(); //which power ups did your opponent use
    private SO_PowerUp[] _currentInventoryPUs = new SO_PowerUp[3]; //Power ups in inventory
    private SO_PowerUp[] _pOnePUs = new SO_PowerUp[3]; //player ones power ups
    private SO_PowerUp[] _pTwoPUs = new SO_PowerUp[3]; //player twos power ups


    [Header("Misc Variables")]
    [SerializeField] private bool _testingPowerUps; //REMOVE FOR BUILDS - Used to test individual power ups - without test mode on we need multiple powerups available or infinite loop
    [SerializeField]private SO_PowerUp _extraPowerUp = null; //if an extra power up gets claimed, this ref is used to swap it or delete it later
    private int _pBCounter = 0; //Cant use pocket block more than 5 times
    private SO_PowerUp _selectedPU; //The power up the player tries to use


    //EVENTS
    public event Action InventoryReady;


    private void Awake()
    {
        //Ref init
        #region
        _turnManager = _turnManagerRef.GetComponent<TurnManager>();
        _powerUpUIScript = _powerUpUIRef.GetComponent<PowerUpUI>();
        _pocketManager = _pocketManagerRef.GetComponent<PocketManager>();
        #endregion
        //UI init
        #region
        _swapText.gameObject.SetActive(false);
        _slotDescription.transform.parent.gameObject.SetActive(false);
        _cantUsePUUI.gameObject.SetActive(false);
        _imagePU.gameObject.SetActive(false);
        _vfxPU.SetActive(false);
        _vfxSabotage.SetActive(false);
        SetIcons();
        #endregion

    }


    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.X)) //HACKS
        //{
        //    AddPowerUp();
        //}

        if (InputManager.Instance.currentActionMap.name == "UI")
        {
            ShowPUDescription(); //show item descriptions when they are being hovered over
        }
    }


    /// <summary>
    /// Update current players inventory with the current PUs
    /// then set the current PUs to be the other players PUs
    /// for the next turn and refresh icons.
    /// </summary>
    public void UpdateInventory()
    {
        //p1
        if (_turnManager.currentPlayer == _turnManager.playerOne)
        {
            _pOnePUs = _currentInventoryPUs;
            _currentInventoryPUs = _pTwoPUs;
        }
        //p2
        else if (_turnManager.currentPlayer == _turnManager.playerTwo)
        {
            _pTwoPUs = _currentInventoryPUs;
            _currentInventoryPUs = _pOnePUs;
        }
        SetIcons();
    }


    /// <summary>
    /// Current PUs icons are displayed by inventory
    /// </summary>
    private void SetIcons()
    {
        for (int i = 0;  i < _currentInventoryPUs.Length; i++)
        {
            if (_currentInventoryPUs[i] == null)
            {
                _slots[i].gameObject.SetActive(false); //if no power up for the slot hide the slot
            }
            else
            {
                _slots[i].sprite = _currentInventoryPUs[i].icon; //set icon to powerup
                if (!_slots[i].gameObject.activeSelf)
                {
                    _slots[i].gameObject.SetActive(true);
                }
            }
        }
    }


    /// <summary>
    /// Return whether a power up can be added
    /// </summary>
    /// <param name="powerUp"></param>
    /// <returns></returns>
    private bool CheckPowerUp(SO_PowerUp powerUp)
    {
        bool result = true;

        //Check if player has this power up already
        foreach (SO_PowerUp pu in _currentInventoryPUs) // no empty array check because it is size 3 even if empty
        {
            if (pu != null) //null pu check
            {
                if (pu.id == powerUp.id)
                {
                    result = false;
                    break;
                }
                else
                {
                    continue;
                }
            }
            else //null pu
            {
                continue;
            }
        }

        //Check if result is not already false or if this is pocket block
        if (result != false && powerUp.id == "Pocket Block") // Can only get 5 pocketblocks per game
        {
            _pBCounter++;
            if (_pBCounter > 5)
            {
                _availablePUs.Remove(powerUp);
                result = false;
            }
            else //Valid Pocket block
            {
                // Not dupe or 6th pocket block
            }
        }
        else //Valid power up
        {
            //Not dupe or pocket block
        }

        return result;
    }


    /// <summary>
    /// Returns a random PU from the available PU's
    /// </summary>
    /// <returns>SO_Powerup</returns>
    private SO_PowerUp SelectPowerUp()
    {
        SO_PowerUp rdmPowerUp = default;
        bool checkComplete = false;
        while (!checkComplete && !_testingPowerUps) //Testing is for check individual PUS REMOVE FOR BUILD
        {
            rdmPowerUp = _availablePUs[UnityEngine.Random.Range(0, _availablePUs.Count)];
            if (CheckPowerUp(rdmPowerUp))
            {
                checkComplete = true;
                break;
            }
            else //Check Again
            {
                checkComplete = false;
            }
        }

        if (_testingPowerUps) //FOR TESTING REMOVE FOR BUILD
        {
            rdmPowerUp = _availablePUs[UnityEngine.Random.Range(0, _availablePUs.Count)];
        }

        return rdmPowerUp;
    }


    /// <summary>
    /// Gets a random power up and adds it to the inventory.
    /// If the inventory is full then the extra gets stored for later.
    /// </summary>
    public void AddPowerUp()
    {
        SO_PowerUp selectedPowerUp = SelectPowerUp();

        for (int i = 0; i < _currentInventoryPUs.Length; i++)
        {
            if (_currentInventoryPUs[i] == null) //if there is open space add random power up there
            {
                StartCoroutine(_powerUpUIScript.DisplayPowerUpIcon(selectedPowerUp));
                _currentInventoryPUs[i] = selectedPowerUp;
                SetIcons();
                return;
            }
            else if (_currentInventoryPUs[i] != null && i == _currentInventoryPUs.Length - 1) // last index and no inventory space
            {
                //StartCoroutine(_powerUpUIScript.DisplayPowerUpIcon(selectedPowerUp));
                _extraPowerUp = selectedPowerUp; //extra will be swapped or tossed away later

            }
        }
    }


    /// <summary>
    /// remove PU at argument index
    /// </summary>
    /// <param name="index"></param>
    private void RemovePowerUp(int index)
    {
        _currentInventoryPUs[index] = null;
        SetIcons();
    }
    

    /// <summary>
    /// Sets the extra PU to null and then calls a turn switch and updates inventories
    /// </summary>
    public void TossExtraPowerUp() //NOTE Dragged into Toss button
    {
        _powerUpUIScript.HidePUConflictUI();
        _extraPowerUp = null;
        InventoryReady?.Invoke(); //TurnManager listening to know when turn can be switched
    }


    /// <summary>
    /// Transitions to inventory control so the player can swap in the extra PU.
    /// </summary>
    public void PowerUpSwapState() //NOTE Dragged into Swap button
    {
        if (_extraPowerUp != null)
        {
            _swapText.gameObject.SetActive(true); //UI that tells player to swap PUs
            _controlsText.SetActive(false);
            _powerUpUIScript.HighlightSlotButton();
        }
    }
    
    
    /// <summary>
    /// returns the slot number of the argument Gameobject
    /// </summary>
    /// <param name="selectedSlot"></param>
    /// <returns>int</returns>
    private int SlotNumber(GameObject selectedSlot) //parameter comes from player controls passing in button Game Object on click to StartPowerUp()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i].transform.parent.gameObject == selectedSlot) // have to compare with parent gameobject because slots is image[] and button is parent
            {
                return i;
            }
        }
        Debug.Log("SLOT NUMBER ERROR");
        return 0;
    }


    /// <summary>
    /// Swap the extra PU into the selected slot and overwrite the old PU
    /// </summary>
    /// <param name="selectedSlot"></param>
    private void SwapPowerUp(GameObject selectedSlot) //parameter comes from player controls passing in button Game Object on click to StartPowerUp()
    {
        _currentInventoryPUs[SlotNumber(selectedSlot)] = _extraPowerUp; //overwrite selected slot with the extra
        SetIcons();
        TossExtraPowerUp(); // hide UI and return to gameplay
        _swapText.gameObject.SetActive(false);
        _controlsText.SetActive(true);
    }


    /// <summary>
    /// Activate powerup, switch input to gameplay.
    /// </summary>
    public void UsePowerUp()
    {
        InputManager.Instance.SwitchCurrentActionMap("Gameplay");
        _imagePU.gameObject.SetActive(false);
        if (_selectedPU.sabotage)
        {
            _vfxSabotage.SetActive(false);
        }
        else
        {
            _vfxPU.SetActive(false);
        }
        _selectedPU.Activate();
        usingPUs.Add(_selectedPU);
        //if (_selectedPU.id == "Call Their Shot")
        //{
        //    _ctsInUse = true;
        //}
    }


    /// <summary>
    /// Find if a selected PU is a duplicate, re affects the shot, or re affects the opponents shot.
    /// </summary>
    /// <param name="selectedPU"></param>
    /// <returns></returns>
    private (bool puDupe, bool reAffectingShot, bool reAffectingOpShot, bool shotSabotaged, bool sabotageDupe) UsablePUCheck(SO_PowerUp selectedPU)
    {
        bool puDupe = false;
        bool reAffectingShot = false;
        bool reAffectingOpShot = false;
        bool shotSabotaged = false;
        bool sabotageDupe = false;

        bool shotAffected = false;
        bool opShotAffected = false;

        foreach (SO_PowerUp powerUp in usingPUs) //current
        {
            if (powerUp.id == selectedPU.id) // duplicate
            {
                puDupe = true;
            }
            if (powerUp.affectShot && !powerUp.sabotage) //shot is already affected
            {
                shotAffected = true;
            }
            if (powerUp.affectShot && powerUp.sabotage) // opponents shot is already affected
            {
                opShotAffected = true;
            }
        }

        foreach (SO_PowerUp powerUp in _usedPUs) //last turn
        {
            if (powerUp.affectShot && powerUp.sabotage) //op shot is already sabotaged
            {
                opShotAffected = true;
            }
        }

        foreach (SO_PowerUp powerUp in _opPUs) //opponents used
        {
            if (powerUp.affectShot && powerUp.sabotage) //our shot is sabotaged
            {
                shotAffected = true;
                shotSabotaged = true;
            }
        }

        //Compare selected PU with old PUs
        if (!_selectedPU.sabotage && _selectedPU.affectShot && shotAffected)
        {
            reAffectingShot = true;
        }
        if (_selectedPU.sabotage && _selectedPU.affectShot && opShotAffected)
        {
            reAffectingOpShot = true;
        }
        if (_selectedPU.affectNext && _selectedPU.sabotage) //Check for using same sabotage later after scoring
        {
            foreach (SO_PowerUp powerUp in _usedPUs)
            {
                if (_selectedPU.id == powerUp.id)
                {
                    sabotageDupe = true;
                    break;
                }
            }
        }

        return (puDupe, reAffectingShot, reAffectingOpShot, shotSabotaged, sabotageDupe);
    }


    /// <summary>
    /// Check if can use power up. Then start ui and remove the powerup.
    /// </summary>
    /// <param name="selectedSlot"></param>
    public void StartPowerUp(GameObject selectedSlot) //Called on button inputs in player controls - parameter comes from there
    {
        int i = SlotNumber(selectedSlot);
        _selectedPU = _currentInventoryPUs[i];

        if (_currentInventoryPUs[i] != null) //power up selected
        {
            //Check if cant use power up
            var accessPU = UsablePUCheck(_selectedPU);
            if (accessPU.puDupe)
            {
                StartCoroutine(PowerUpWarning("Cant use multiple times"));
            }
            else if (accessPU.reAffectingShot)
            {
                if (accessPU.shotSabotaged) StartCoroutine(PowerUpWarning("Shot was sabotaged"));
                else StartCoroutine(PowerUpWarning("Shot is already enhanced"));
            }
            else if (accessPU.reAffectingOpShot)
            {
                StartCoroutine(PowerUpWarning("Opponents shot is already sabotaged"));
            }
            else if (accessPU.sabotageDupe)
            {
                StartCoroutine(PowerUpWarning("Sabotage already used, will activate during opponents turn"));
            }
            //else if (_ctsInUse == true && _selectedPU.id == "Call Their Shot") //call their shot been used and being used again after scoring
            //{
            //    StartCoroutine(PowerUpWarning("Already active, will activate at the end of turn"));
            //}
            else if (_selectedPU.id == "Reverse Card" && !_pocketManager.CanReverse())
            {
                StartCoroutine(PowerUpWarning("No available pocket has a ball to respawn"));
            }
            //Can use power up
            else
            {
                _powerUpUIScript.HidePUConflictUI(); //Close UI if used through inventory rather than hot key
                InputManager.Instance.SwitchCurrentActionMap("PowerUpUI"); //state where a key is pressed to move forward

                _nameTextPU.text = _selectedPU.id; //UI
                _descriptionTextPU.text = _selectedPU.description;
                _imagePU.gameObject.SetActive(true);

                if (!_selectedPU.sabotage)
                {
                    _titleTextPU.text = "Power Up!";
                    _vfxPU.transform.SetParent(_slots[i].transform.parent, false);
                    _vfxPU.SetActive(true);
                }
                else
                {
                    _titleTextPU.text = "Sabotage!";
                    _vfxSabotage.transform.SetParent(_slots[i].transform.parent, false);
                    _vfxSabotage.SetActive(true);
                }
                RemovePowerUp(i);
            }
        }
        else
        {
            //No PU in slot do nothing
        }
    }


    /// <summary>
/// On button click either swap PU's or use a PU.
/// This is dependant on if there is an extra PU.
/// </summary>
/// <param name="selectedSlot"></param>
    public void UseOrSwapPowerUp(GameObject selectedSlot) //NOTE used by inventory buttons
    {
        if (_extraPowerUp != null)
        {
            SwapPowerUp(selectedSlot);
        }
        else
        {
            StartPowerUp(selectedSlot);
        }
    }


    /// <summary>
    /// Set the slots PU description and show the UI
    /// </summary>
    private void ShowPUDescription()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i].transform.parent.gameObject == EventSystem.current.currentSelectedGameObject) //if the current slot is being selected
            {
                if (_currentInventoryPUs[i] != null) //check that its not empty
                {
                    _slotDescription.text = _currentInventoryPUs[i].description;
                }
                else
                {
                    _slotDescription.text = "No power Up O_O";
                }
                _slotDescription.transform.parent.gameObject.SetActive(true);
                return;
            }
        }
    }


    /// <summary>
    /// Display UI that warns player that selected PU can not be used.
    /// </summary>
    /// <param name="output"></param>
    /// <returns></returns>
    IEnumerator PowerUpWarning(string output)
    {
        TMP_Text puText = _cantUsePUUI.GetComponentInChildren<TMP_Text>(); //Access warning Text
        puText.text = output;
        _controlsText.SetActive(false); //Turn off hotkey text because its in the same spot
        _cantUsePUUI.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f); //Show warning for 1 sec
        _cantUsePUUI.gameObject.SetActive(false);
        _controlsText.SetActive(true);
    }


    /// <summary>
    /// Reset using and used power up collections
    /// </summary>
    public void UpdateUsingPUs(bool keepTurn)
    {
        //_ctsInUse = false;

        if (keepTurn)
        {
            foreach (SO_PowerUp powerup in usingPUs)
            {
                _usedPUs.Add(powerup);
            }
            _opPUs.Clear(); //Have passed one turn since opponents PUs so clear
        }
        else //Turn Switching
        {
            _opPUs.Clear(); //reset opponents PUs
            foreach (SO_PowerUp powerup in usingPUs) //Turn is switching give all usings to opponent
            {
                _opPUs.Add(powerup);
            }
            for (int i = 0; i < _usedPUs.Count; i++) //Also give all used
            {
                bool dupe = false;
                for (int j = 0; j < _opPUs.Count; j++) //Check for duplicates
                {
                    if (_opPUs[j].id == _usedPUs[i].id)
                    {
                        dupe = true;
                        break;
                    }
                }
                if (!dupe) //Add unique
                {
                    _opPUs.Add(_usedPUs[i]);
                }
            }
            _usedPUs.Clear(); //reset used
            
        }
        usingPUs.Clear(); //Always reset using
    }


    /// <summary>
    /// If there is an extra PU then player must deal with it.
    /// Else inventory ready for switch turn.
    /// </summary>
    public void CheckForUIConflict() //Accessed by turn manager
    {
        if (_extraPowerUp != null)
        {
            for (int i = 0; i < _currentInventoryPUs.Length; i++) //check inventory space before prompting for swap
            {
                if (_currentInventoryPUs[i] == null) //if there is open space add random power up there
                {
                    _currentInventoryPUs[i] = _extraPowerUp;
                    SetIcons();
                    InventoryReady?.Invoke(); //TurnManager listening to know when turn can be switched
                    return;
                }
                else if (_currentInventoryPUs[i] != null && i == _currentInventoryPUs.Length - 1) // last index and no inventory space
                {
                    _powerUpUIScript.ShowPUConflictUI(_extraPowerUp); //have to swap or toss extra PU before turn switch
                }
            }
            //_powerUpUIScript.ShowPUConflictUI(_extraPowerUp); //have to swap or toss extra PU before turn switch
        }
        else
        {
            InventoryReady?.Invoke(); //TurnManager listening to know when turn can be switched
        }
    }
}
