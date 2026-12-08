using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PocketManager : MonoBehaviour
{
    [System.Serializable]
    public struct PocketedBallData
    {
        public Collider pocket;
        public List<Collider> balls;
    }


    [Header("Reference")]
    [SerializeField] private GameObject _scoreboardRef;
    private Scoreboard _scoreboard;
    [SerializeField] private GameObject _turnManagerRef;
    private TurnManager _turnManager;
    [SerializeField] private GameObject _ballManagerRef;
    private BallManager _ballManager;
    [SerializeField] private GameObject _inventoryRef;
    private InventoryManager _inventory;
    [SerializeField] private GameObject _powerUpUIRef;
    private PowerUpUI _powerUpUI;
    [SerializeField] private GameObject _vfxManagerRef;
    private VFXManager _vfxManager;
    [SerializeField] private GameObject _poolCueRef;
    private Player _poolCue;
    [SerializeField] private GameObject _highlightObject;
    [SerializeField] private GameObject _tableCenter;
    [SerializeField] private Image _controlsUI; //Controls text when selecting a pocket to interact with
    [SerializeField] private TMP_Text _controlsUIDesc; //description
    [SerializeField] private GameObject _pocketUIRef;
    private PocketUI _pocketUI;
    [SerializeField] private GameObject _cork;

    [Header("Audio")]
    [SerializeField] private AudioClip _scratchSFX;
    [SerializeField] private AudioClip _wrongBallSFX;
    [SerializeField] private AudioClip _rightBallSFX;
    [SerializeField] private AudioClip _flatlineSFX;
    [SerializeField] private AudioClip _corkSFX;
    [SerializeField] private AudioClip _ctsSFX;
    [SerializeField] private AudioClip _reverseSFX;


    [Header("Collections")]
    [SerializeField] private PocketedBallData[] _pocketedBalls;
    public List<GameObject> pockets = new List<GameObject>();
    private List<GameObject> _tempCoveredPockets = new List<GameObject>();
    private List<GameObject> _availablePockets = new List<GameObject>();


    [Header("EndPocket")]
    [SerializeField] private GameObject _endPocket;
    [SerializeField] private GameObject _minXBounds;
    [SerializeField] private GameObject _maxXBounds;
    [SerializeField] private GameObject _minZBounds;
    [SerializeField] private GameObject _maxZBounds;
    [SerializeField] private Vector3 _clearance = Vector3.one;
    [SerializeField] private float _yHideValue = -1;
    [SerializeField] private float _yShowValue = 1;
    [SerializeField] private float _epAnimTime = 3f;
    private Vector3 _epHidePos;
    private Vector3 _epShowPos;
    private bool _epRaised = false; //If true on turn switch lower ep
    private bool _lastPocketEnded = false; //Pockets got released on turn start and cue ball potentially moved



    [Header("Misc Variables")]
    [SerializeField] private float _pocketPushRadius = 3f;
    [SerializeField] private float _pocketPushForce = 2f;
    private int _pocketIdx;
    private GameObject _selectedPocket;
    private bool _choosingPocket = false; //When true the player can cycle through pocket selections
    private bool _releasingPockets = false; //For cts to know if pockets releasing
    public bool corking { get; private set; } = false;
    //private bool _sameTurn = false; //Used to differentiate balls stopping twice in a turn or for the first time

    [Header("PowerUps")]
    private bool _pocketBlockActive = false; //For differentiating what to do when a pocket is chosen
    private bool _reverseCardActive = false; //For differentiating what to do when a pocket is chosen
    private bool _callingShot = false; //For differentiating what to do when a pocket is chosen
    private bool _ctsActive = false; //when the call their shot power up is used - if it is active can't switch turn
    private bool _mostPocketsCovered = false; //used to know when to release covered pockets at end of turn - all but one
    private bool _mostPocketsWereCovered = false; //They just got released, we need to know this so we can manually switch turn
    private bool _allPocketsCovered = false; //used to know when to release covered pockets at end of turn - all pockets
    private bool _coverPockets = false; //Used to know when to cover pockets on turn switch


    //Events
    public event Action Scratched;
    public event Action PocketWorkCompleted;
    public event Action<bool> PocketsReleased; //bool is to say this was not a shot
    public event Action<GameObject> BallRespawned;
    public event Action Reversed;
    public event Action<bool> BigBallsShrunk; //bool is to say this was not a shot
    public event Action<int> WinGame; //Called when game is won


    private void Awake()
    {
        //ref
        #region
        _scoreboard = _scoreboardRef.GetComponent<Scoreboard>();
        _turnManager = _turnManagerRef.GetComponent<TurnManager>();
        _inventory = _inventoryRef.GetComponent<InventoryManager>();
        _vfxManager = _vfxManagerRef.GetComponent<VFXManager>();
        _ballManager = _ballManagerRef.GetComponent<BallManager>();
        _powerUpUI = _powerUpUIRef.GetComponent<PowerUpUI>();
        _pocketUI = _pocketUIRef.GetComponent<PocketUI>();
        _poolCue = _poolCueRef.GetComponent<Player>();
        #endregion

        //UI / Hide
        #region
        _highlightObject.SetActive(false);
        _controlsUI.gameObject.SetActive(false);
        _endPocket.SetActive(false);
        #endregion

        //Initialize struct Lists
        _pocketedBalls = new PocketedBallData[6];
        for (int i = 0; i <  _pocketedBalls.Length; i++)
        {
            _pocketedBalls[i].pocket = pockets[i].GetComponent<Collider>();
            _pocketedBalls[i].balls = new List<Collider>();
        }

        //Set End Pocket
        //SetEndPocketPos();
    }


    /// <summary>
    /// Subscribe to events
    /// </summary>
    private void OnEnable()
    {
        PocketsReleased += HandlePocketsReleased;
        Reversed += HandleReverse;
        if (_turnManager != null)
        {
            _turnManager.TurnSwitched += HandleTurnSwitched;
            _turnManager.KeepingTurn += HandleKeepTurn;
        }
        if(_ballManager != null)
        {
            _ballManager.BallsStopped += HandleBallsStopped;
        }
        SO_PowerUp.UsePU += HandlePUs;
    }


    /// <summary>
    /// Unsubscribe
    /// </summary>
    private void OnDisable()
    {
        PocketsReleased -= HandlePocketsReleased;
        Reversed -= HandleReverse;
        if (_turnManager != null)
        {
            _turnManager.TurnSwitched -= HandleTurnSwitched;
            _turnManager.KeepingTurn -= HandleKeepTurn;
        }
        if (_ballManager != null)
        {
            _ballManager.BallsStopped -= HandleBallsStopped;
        }
        SO_PowerUp.UsePU -= HandlePUs;
    }


    //SCORE
    #region
    /// <summary>
    /// Increment stripes score +1 or -1
    /// </summary>
    /// <param name="add"></param>
    private void ChangeStripeScore(bool add)
    {
        if (_turnManager.playerOne == _turnManager.teamStripes)
        {
            if (add)
            {
                _scoreboard.pOneScore++;
            }
            else
            {
                _scoreboard.pOneScore--;
            }
        }
        else
        {
            if (add)
            {
                _scoreboard.pTwoScore++;
            }
            else
            {
                _scoreboard.pTwoScore--;
            }
        }
    }


    /// <summary>
    /// Increments solid score +1 or -1
    /// </summary>
    /// <param name="add"></param>
    private void ChangeSolidScore(bool add)
    {
        if (_turnManager.playerOne == _turnManager.teamSolids)
        {
            if (add)
            {
                _scoreboard.pOneScore++;
            }
            else
            {
                _scoreboard.pOneScore--;
            }
        }
        else
        {
            if (add)
            {
                _scoreboard.pTwoScore++;
            }
            else
            {
                _scoreboard.pTwoScore--;
            }
        }
    }
    #endregion


    /// <summary>
    /// Determine which player won based on if the 8 ball was scored early or not.
    /// Return player number.
    /// </summary>
    /// <param name="early"></param>
    /// <returns></returns>
    private int DetermineWinner(bool early)
    {
        int winner; //Return 1 for p1 and 2 for p2
        if (early) //8 ball scored early
        {
            if (_turnManager.currentPlayer == _turnManager.playerOne)
            {
                winner = 2;
            }
            else
            {
                winner = 1;
            }
        }
        else //8 ball scored into last pocket
        {
            if (_turnManager.currentPlayer == _turnManager.playerOne)
            {
                winner = 1;
            }
            else
            {
                winner = 2;
            }
        }
        return winner;
    }


    /// <summary>
    /// Handles pockets collisions with different types of balls.
    /// </summary>
    /// <param name="child"></param>
    /// <param name="ball"></param>
    /// 
    public void OnChildCollision(Collider child, Collider ball) //Called by pocket script on collision
    {
        switch (ball.gameObject.tag)
        {
            case "StripedBall":
                {
                    if (_turnManager.teamStripes == 0) //Check if team stripes has not been assigned
                    {
                        _turnManager.AssignStripes();
                    }
                    if (_turnManager.currentPlayer == _turnManager.teamStripes) //Add powerUp and playfireworks
                    {
                        _inventory.AddPowerUp();
                        StartCoroutine(_vfxManager.PlayFireworks(child.gameObject.transform.position, false));
                        SFXManager.Instance.PlaySFX(_rightBallSFX, 1f, false, 0f); //1 is full volume, no loop, no delay
                    }
                    else //Play sabotage fireworks if player scored wrong ball
                    {
                        StartCoroutine(_vfxManager.PlayFireworks(child.gameObject.transform.position, true));
                        SFXManager.Instance.PlaySFX(_wrongBallSFX, 1f, false, 0f); //1 is full volume, no loop, no delay
                    }

                    _turnManager.TurnDeciderStripes();
                    ChangeStripeScore(true);

                    for (int i = 0; i < _pocketedBalls.Length; i++)
                    {
                        if (_pocketedBalls[i].pocket == child)
                        {
                            _pocketedBalls[i].balls.Add(ball); //Keep ref of ball
                            ball.gameObject.SetActive(false);
                        }
                    }

                    if (child.gameObject.tag == "EndPocket") //If player scored opponents ball in endpocket still destroy ball and give points
                    {
                        Destroy(ball.gameObject);
                    }

                    break;
                }
            case "SolidBall":
                {
                    if ( _turnManager.teamSolids == 0) //Check if team solids has not been assigned
                    {
                        _turnManager.AssignSolids();
                    }
                    if (_turnManager.currentPlayer == _turnManager.teamSolids)//Add powerUp and playfireworks
                    {
                        _inventory.AddPowerUp();
                        StartCoroutine(_vfxManager.PlayFireworks(child.gameObject.transform.position, false));
                        SFXManager.Instance.PlaySFX(_rightBallSFX, 1f, false, 0f); //1 is full volume, no loop, no delay

                    }
                    else //Play sabotage fireworks if player scored wrong ball
                    {
                        StartCoroutine(_vfxManager.PlayFireworks(child.gameObject.transform.position, true));
                        SFXManager.Instance.PlaySFX(_wrongBallSFX, 1f, false, 0f); //1 is full volume, no loop, no delay
                    }

                    _turnManager.TurnDeciderSolids();
                    for (int i = 0; i < _pocketedBalls.Length; i++)
                    {
                        if (_pocketedBalls[i].pocket == child)
                        {
                            _pocketedBalls[i].balls.Add(ball); //Keep ref of ball
                            ball.gameObject.SetActive(false);
                        }
                    }

                    if (child.gameObject.tag == "EndPocket") //If player scored opponents ball in endpocket still destroy ball and give points
                    {
                        Destroy(ball.gameObject);
                    }

                    ChangeSolidScore(true);
                    break;
                }
            case "EightBall":
                {
                    int winner = 0;

                    //Determine winner
                    if (child.gameObject.tag == "EndPocket") //8 Ball got scored on end pocket
                    {
                        winner = DetermineWinner(false);
                    }
                    else //8 ball got score preemptively
                    {
                        winner = DetermineWinner(true);
                        SFXManager.Instance.PlaySFX(_flatlineSFX, 1f, true, 0f); // full volume, loop, no delay
                        //turn off music
                    }


                    //Call Win Event and pass winner
                    WinGame?.Invoke(winner);

                    

                    Destroy(ball.gameObject); //Ball
                    break;
                }
            case "CueBall":
                {
                    SFXManager.Instance.PlaySFX(_scratchSFX, 1f, false, 0f); //1 is max volume, no loop, no delay
                    _turnManager.scratch = true;
                    _turnManager.keepTurn = false;
                    Scratched?.Invoke();
                    break;
                }
        }
    }


    //POCKET SELECTION CORE
    #region

    /// <summary>
    /// Cycle through the pockets going left
    /// </summary>
    /// <param name="context"></param>
    public void CycleLeft(InputAction.CallbackContext context) //NOTE used by player input
    {
        if (context.performed)
        {
            if (_choosingPocket)
            {

                if (_pocketIdx == _availablePockets.Count - 1) //Restart if at the end
                {
                    _pocketIdx = 0;
                    HighlightPocket();
                }
                else
                {
                    _pocketIdx++;
                    HighlightPocket();
                }
            }
        }
    }


    /// <summary>
    /// Cycle through the pockets going right
    /// </summary>
    /// <param name="context"></param>
    public void CycleRight(InputAction.CallbackContext context) //NOTE used by player input
    {
        if (context.performed)
        {
            if (_choosingPocket)
            {
                if (_pocketIdx == 0) //Restart if at the end
                {
                    _pocketIdx = _availablePockets.Count - 1;
                    HighlightPocket();
                }
                else
                {
                    _pocketIdx--;
                    HighlightPocket();
                }
            }
        }
    }


    /// <summary>
    /// Starts the jail cell coroutine and removes the choosen pocket from the game
    /// </summary>
    /// <param name="context"></param>
    public void ConfirmPocket(InputAction.CallbackContext context) //NOTE used by player input
    {
        if (context.performed)
        {
            if (_choosingPocket)
            {
                _selectedPocket = EventSystem.current.currentSelectedGameObject; //Ref selected pocket
                _availablePockets.Clear(); //reset avialable pockets


                if (_reverseCardActive) //Reverse card
                {
                    _controlsUI.gameObject.SetActive(false); //UI
                    _highlightObject.SetActive(false);
                    _choosingPocket = false;


                    GameObject respawnedBall = RetrieveBall();
                    if (respawnedBall == null) //No balls to respawn must redo
                    {
                        StartChoosingPocket("No balls were scored in that pocket. Try Again.");
                        return; //Exit early
                    }
                    else if (respawnedBall.tag == "StripedBall") //Remove score for player
                    {
                        ChangeStripeScore(false);
                    }
                    else
                    {
                        ChangeSolidScore(false);
                    }
                    StartCoroutine(RespawnBall(respawnedBall));
                    InputManager.Instance.SwitchCurrentActionMap("Gameplay");
                    _reverseCardActive = false;
                }


                if (_pocketBlockActive) //Pocket Block - This must be above CTS because the else is necessary to come from this
                {
                    RemovePocket();
                    _pocketBlockActive = false;
                }

                if (_callingShot) //Call their shot - need else so it doesn't get called same time as pocket block - make sure others inactive
                {
                    _controlsUI.gameObject.SetActive(false); //UI
                    _highlightObject.SetActive(false);

                    _choosingPocket = false;
                    _coverPockets = true;
                    _ctsActive = false;
                    _callingShot = false;
                    StartCoroutine(CallPocketWorkComplete()); //Must wait till end of frame or else this input gets registered in the UI that appears after the event trigger
                    //if (InputManager.Instance.currentActionMap.name != "Gameplay") //Potential edge case fix
                    //{
                    //    InputManager.Instance.SwitchCurrentActionMap("Gameplay");
                    //}
                }
            }
        }
    }
    
    
    /// <summary>
    /// Switch the input map and highlight the first pocket.
    /// Text is the description on screen for the player
    /// </summary>
    /// <param name="text"></param>
    private void StartChoosingPocket(string text)
    {
        InputManager.Instance.SwitchCurrentActionMap("PocketPick");
        _controlsUIDesc.text = text;
        _controlsUI.gameObject.SetActive(true);
        _choosingPocket = true;
        _pocketIdx = 0;
        _highlightObject.SetActive(true);
        AdjustAvailablePockets();
        HighlightPocket();
    }


    /// <summary>
    /// Set pocket as selected and move the highlight object position to the pocket
    /// </summary>
    private void HighlightPocket()
    {
        EventSystem.current.SetSelectedGameObject(_availablePockets[_pocketIdx]);
        _highlightObject.transform.position = _availablePockets[_pocketIdx].transform.position;
    }

    #endregion




    //POCKET SELECTION HELPER FUNCTIONS

    //GENERAL
    #region

    /// <summary>
    /// Spawn a cork above the chosen pocket.
    /// Then move it onto the pocket and switch inputs back to gameplay.
    /// check is to check if there were temp corks that need to be unhidden.
    /// </summary>
    /// <param name="pocket"></param>
    /// <param name="check"></param>
    /// <returns></returns>
    IEnumerator PlaceCork(GameObject pocket, bool check)
    {
        corking = true;
        GameObject cork = Instantiate(_cork);
        cork.transform.SetParent(pocket.transform); //Set parent to pocket so we can later remove cork if needed
        cork.SetActive(true);
        Vector3 targetPos = pocket.transform.position; //+ new Vector3(0, 0.54f, 0);
        cork.transform.position = targetPos + new Vector3(0, 5, 0); // set cork pos above target pocket - Should make 5 a variable for designer
        Vector3 startingPos = cork.transform.position;

        float timer = 0f;
        while (timer < _epAnimTime)
        {
            float percent = timer / _epAnimTime;
            cork.transform.position = Vector3.Lerp(startingPos, targetPos, percent); // move toward pocket over time
            cork.transform.Rotate(new Vector3(0, 90, 0) * Time.deltaTime); //Spin cork
            timer += Time.deltaTime;
            yield return null;

        }
        cork.transform.position = targetPos; //Set pos exactly on pocket
        cork.transform.rotation = Quaternion.identity;
        SFXManager.Instance.PlaySFX(_corkSFX, 1f, false, 0f); //Full volume, no loop no delay

        if (InputManager.Instance.currentActionMap.name != "SabotageUI" && _powerUpUI._sabotageOverlay.gameObject.activeSelf) //Sabotage UI up but wrong input map -- corking overwrote it
        {
            InputManager.Instance.SwitchCurrentActionMap("SabotageUI");
        }
        else if (InputManager.Instance.currentActionMap.name != "Gameplay" && InputManager.Instance.currentActionMap.name != "SabotageUI") //Set it back to gameplay unless sabotage UI is up
        {
            InputManager.Instance.SwitchCurrentActionMap("Gameplay"); //Only do this once since we call place cork many times at once
        }

        if (check)
        {
            ShowHiddenCorks();
        }
        corking = false;
    }



    private IEnumerator RemoveCork(GameObject cork)
    {
        Vector3 startingPos = cork.transform.position;
        Vector3 targetPos = startingPos + new Vector3(0, 5, 0);
        float timer = 0;
        float maxTime = 0.5f;
        while (timer < maxTime) //Shoot cork up
        {
            float percent = timer / maxTime;
            cork.transform.position = Vector3.Lerp(startingPos, targetPos, percent);
            timer += Time.deltaTime;
            yield return null;
        }
        Destroy(cork);

    }


    /// <summary>
    /// Set which pockets can be looked through
    /// </summary>
    private void AdjustAvailablePockets()
    {
        if (_reverseCardActive) //Only unblocked pockets with balls are available
        {
            for (int i = 0; i < _pocketedBalls.Length; i++)
            {
                PocketedBallData data = _pocketedBalls[i];
                if (data.balls.Count > 0)
                {
                    _availablePockets.Add(data.pocket.gameObject); //Add pocket with balls
                    bool stay = false;
                    for (int j = 0; j < pockets.Count; j++) //Check for blocked pockets
                    {
                        if (pockets[j].name == data.pocket.name)
                        {
                            stay = true;
                            break;
                        }
                    }
                    if (!stay) //Remove if the pocket is blocked
                    {
                        _availablePockets.Remove(data.pocket.gameObject);
                    }
                }
            }
        }
        else //Standard pocket check
        {
            foreach (GameObject pocket in pockets) //All unblocked pockets available
            {
                _availablePockets.Add(pocket);
            }
        }
    }


    /// <summary>
    /// Put a cork and remove the selected pocket.
    /// Set input state back to gameplay
    /// </summary>
    private void RemovePocket()
    {
        _choosingPocket = false;
        _controlsUI.gameObject.SetActive(false); //UI
        _highlightObject.SetActive(false);

        StartCoroutine(PlaceCork(_selectedPocket, true));
        _selectedPocket.GetComponent<Collider>().enabled = false;
        _selectedPocket.transform.GetChild(0).gameObject.SetActive(true);
        pockets.Remove(_selectedPocket);
    }


    /// <summary>
    /// Look through hidden corks and reactivate them unless a permanent one has been placed on top
    /// </summary>
    private void ShowHiddenCorks()
    {
        foreach (GameObject obj in _tempCoveredPockets)
        {
            if (obj.transform.GetChild(1) != null) //1 is the cork
            {
                obj.transform.GetChild(1).gameObject.SetActive(true); // corks were false
            }
            else
            {
                Debug.Log("NO children");
            }
        }
    }


    /// <summary>
    /// Hide all the temp corks
    /// </summary>
    private void HideTempCorks()
    {
        foreach (GameObject pocket in _tempCoveredPockets)
        {
            if (pocket.transform.GetChild(1) != null) //1 is the cork
            {
                pocket.transform.GetChild(1).gameObject.SetActive(false); //hide all temp corks while player picks a pocket to block
            }
        }
    }

    #endregion




    //CALL THEIR SHOT
    #region

    /// <summary>
    /// Cover every pocket except the pocket at pocketIdx
    /// </summary>
    private void CoverPockets(bool coverAll)
    {
        InputManager.Instance.SwitchCurrentActionMap("Hold"); //hold UI to not accept input

        if (coverAll) _allPocketsCovered = true;
        else _mostPocketsCovered = true;

        for (int i = 0; i < pockets.Count; i++)
        {
            if (coverAll) //Hide every pocket
            {
                StartCoroutine(PlaceCork(pockets[i], false));
                pockets[i].gameObject.GetComponent<Collider>().enabled = false;
                pockets[i].transform.GetChild(0).gameObject.SetActive(true); //turn on blocking collider
                _tempCoveredPockets.Add(pockets[i]); //add here to re enable later
            }
            else //Hide all pockets except selected
            {
                if (pockets[i] != _selectedPocket) //skip selected pocket
                {
                    StartCoroutine(PlaceCork(pockets[i], false));
                    pockets[i].gameObject.GetComponent<Collider>().enabled = false;
                    pockets[i].transform.GetChild(0).gameObject.SetActive(true); //turn on blocking collider
                    _tempCoveredPockets.Add(pockets[i]); //add here to re enable later
                }
            }
        }
    }


    /// <summary>
    /// push balls away from corks then .destroy temporary corks and re enable pockets
    /// </summary>
    private IEnumerator ReleasePockets()
    {
        _releasingPockets = true;
        _allPocketsCovered = false;
        
        if (_mostPocketsCovered)
        {
            _mostPocketsCovered = false;
            _mostPocketsWereCovered = true;
        }

        foreach (GameObject pocket in _tempCoveredPockets) //Push away nearby balls so they dont score
        {
            Collider[] nearbyBalls = Physics.OverlapSphere(pocket.transform.position, _pocketPushRadius);
            foreach (Collider collider in nearbyBalls)
            {
                if (collider.TryGetComponent(out Rigidbody rb))
                {
                    Vector3 targetDir = _tableCenter.transform.position - rb.transform.position;
                    rb.AddForce(targetDir.normalized * _pocketPushForce, ForceMode.Impulse);
                }
            }
        }

        yield return new WaitForSeconds(.5f); //let balls get moved before destroying corks

        foreach (GameObject pocket in _tempCoveredPockets) //Remove temporary corks
        {
            if (pocket.transform.GetChild(1).gameObject != null) //1 is cork object
            {
                StartCoroutine(RemoveCork(pocket.transform.GetChild(1).gameObject));
            }
            else
            {
                Debug.Log("null");
            }
            pocket.GetComponent<Collider>().enabled = true;
            pocket.transform.GetChild(0).gameObject.SetActive(false); //Turn off pocket covering collider
        }


        _tempCoveredPockets.Clear();
        yield return new WaitForSeconds(0.5f); //CORK GONE TEMP BADDDDD
        PocketsReleased?.Invoke(false); //Moved balls so must tell ball manager to check movement - not a shot
    }


    /// <summary>
    /// Wait for next frame and invoke PocketSelected
    /// </summary>
    /// <returns></returns>
    private IEnumerator CallPocketWorkComplete()
    {
        yield return new WaitForEndOfFrame();
        PocketWorkCompleted?.Invoke();
    }

    #endregion




    //REVERSE
    #region

    /// <summary>
    /// Returns a bool for if a player can use the reverse sabotage
    /// </summary>
    /// <returns></returns>
    public bool CanReverse()
    {
        bool reversable = false;
        for (int i = 0; i < _pocketedBalls.Length; i++)
        {
            PocketedBallData data = _pocketedBalls[i];
            if (data.balls.Count > 0) //Pocket has been scored into
            {
                for (int j = 0; j < pockets.Count; j++) //Look in avaiable pockets
                {
                    if (pockets[j].name == data.pocket.name) //if theres a match can reverse
                    {
                        reversable = true;
                    }
                    else
                    {
                        continue;
                    }
                }
            }
            else
            {
                continue;
            }
        }

        return reversable;
    }


    /// <summary>
    /// Return most recent ball scored in selected pocket
    /// </summary>
    /// <returns></returns>
    private GameObject RetrieveBall()
    {
        for (int i = 0; i < _pocketedBalls.Length; i++)
        {
            if (_pocketedBalls[i].pocket.gameObject == _selectedPocket) //Look at balls inside selected pocket
            {
                if (_pocketedBalls[i].balls.Count == 0) //Picked a pocket with no balls
                {
                    return null;
                }
                Collider targetBall;
                targetBall = _pocketedBalls[i].balls[_pocketedBalls[i].balls.Count - 1]; // last ball (most recent)
                _pocketedBalls[i].balls.Remove(targetBall); //Remove ball from scored list
                return targetBall.gameObject;
            }
        }
        Debug.Log("ERROR retrieved null ball");
        return null;
    }


    /// <summary>
    /// Respawn ball and push it towards table center.
    /// After a short wait reenable pocket and call event
    /// </summary>
    /// <param name="ball"></param>
    /// <returns></returns>
    private IEnumerator RespawnBall(GameObject ball)
    {
        SFXManager.Instance.PlaySFX(_reverseSFX, 1f, false, 0f); //Full volume, no loop, no delay
        _selectedPocket.SetActive(false); //disable pocket so ball doesn't insta get eaten
        Vector3 upDir = new Vector3(0, 3, 0);
        ball.transform.position = _selectedPocket.transform.position + upDir; //Respawn it above pocket
        ball.SetActive(true);

        Vector3 targetPos = _tableCenter.transform.position - ball.transform.position;
        ball.GetComponent<Rigidbody>().AddForce((targetPos.normalized + upDir) * (_pocketPushForce), ForceMode.Impulse); //Push it towards the table

        yield return new WaitForSeconds(0.4f);

        _selectedPocket.SetActive(true); //reenable pocket
        ShowHiddenCorks(); //if theres hidden corks show them
        Reversed?.Invoke();
        BallRespawned?.Invoke(ball);
    }

    #endregion





    //END POCKET
    #region

    private bool EndPocketStatus()
    {
        bool epActive = false;
        if (_scoreboard.pOneScore >= 7 && _turnManager.currentPlayer == _turnManager.playerOne)
        {
            epActive = true;
        }
        else if (_scoreboard.pTwoScore >= 7 && _turnManager.currentPlayer == _turnManager.playerTwo)
        {
            epActive = true;
        }
        else
        {
            epActive = false;
        }
        return epActive;
    }


    /// <summary>
    /// Set end pocket to random position on the table and hide it.
    /// Set vfx to the position
    /// </summary>
    private void SetEndPocketPos()
    {
        float xPos;
        float zPos;

        bool retry = false;
        do //Get random location on the table
        {
            xPos = UnityEngine.Random.Range(_minXBounds.transform.position.x, _maxXBounds.transform.position.x);
            zPos = UnityEngine.Random.Range(_minZBounds.transform.position.z, _maxZBounds.transform.position.z);
            Vector3 testPos = new Vector3(xPos, _yShowValue, zPos);

            Collider[] colliders = Physics.OverlapBox(testPos, _clearance, Quaternion.identity, 3); //3 is the table layer - exclude the table from nearby colliders
            if (colliders.Length == 0) //No balls in the way of spawn
            {
                Debug.Log("clear");
                retry = false;
                break;
            }
            else //Balls in the way find new location
            {
                Debug.Log("retry");
                retry = true;
            }
        }
        while (retry);


        //Set positions the pocket will move between
        _epHidePos = new Vector3(xPos, _yHideValue ,zPos);
        _epShowPos = new Vector3(xPos, _yShowValue, zPos);

        //set pocket position and hide it
        _endPocket.transform.position = _epHidePos;
        _endPocket.SetActive(false);
        _vfxManager.PocketVFXPos(_epShowPos);
    }


    /// <summary>
    /// Raise End Pocket out of the floor and turn on UI/FX
    /// </summary>
    /// <returns></returns>
    private IEnumerator RaiseEndPocket()
    {
        SetEndPocketPos();
        _epRaised = true;
        _endPocket.SetActive(true);
        _pocketUI.Activate();
        //SFX

        float timer = 0;
        while (timer < _epAnimTime)
        {
            float percent = timer / _epAnimTime;
            _endPocket.transform.position = Vector3.Lerp(_epHidePos, _epShowPos, percent); //Move towards end pos
            timer += Time.deltaTime;
            //yield return null;
            yield return new WaitForEndOfFrame();
        }
        _endPocket.transform.position = _epShowPos; //Set it as the position will be almost there
        _vfxManager.PocketVFXOn();
    }


    /// <summary>
    /// Lower end pocket into the floor and turn off UI/FX
    /// </summary>
    /// <returns></returns>
    private IEnumerator LowerEndPocket()
    {
        InputManager.Instance.SwitchCurrentActionMap("Hold");
        _epRaised = false;
        //Switch Action Map
        //SFX - VFX - UI Off
        _vfxManager.PocketVFXOff();
        _pocketUI.Close();

        float timer = 0;
        while (timer < _epAnimTime)
        {
            float percent = timer / _epAnimTime;
            _endPocket.transform.position = Vector3.Lerp(_epShowPos, _epHidePos, percent); //Move towards end pos
            timer += Time.deltaTime;
            //yield return null;
            yield return new WaitForEndOfFrame();
        }
        _endPocket.transform.position = _epHidePos;
        _endPocket.SetActive(false);
        InputManager.Instance.SwitchCurrentActionMap("Gameplay");
    }


    /// <summary>
    /// Checks status of end pocket and raises or lowers it
    /// </summary>
    private void DetermineEndPocket(bool epActive)
    {
        //Raise
        if (epActive && !_epRaised)
        {
            StartCoroutine(RaiseEndPocket());
            Debug.Log("Cover");
            if (!_allPocketsCovered)
            {
                Debug.Log("Not Covered");
                CoverPockets(true);
            }
            else
            {
                //Pockets already covered
                //do nothing
            }
        }

        //Lower
        else if (!epActive && _epRaised)
        {
            Debug.Log("Release");
            StartCoroutine(LowerEndPocket());
            if (_allPocketsCovered) //PROBABLY ADD || MOSTPOCKETSCOVERED
            {
                Debug.Log("All covered");
                StartCoroutine(ReleasePockets());
                _lastPocketEnded = true;
            }
            else
            {
                //Pockets already released
                //do nothing
            }
        }
        //If active - raise - nothing
        else if (_epRaised && _epRaised)
        {
            //Already raised and active
            //do nothing
        }
        else
        {
            //Already not active or raised
            //Do nothing
        }
    }

    #endregion




    //HANDLE EVENTS
    #region


    /// <summary>
    /// Checks if cts needs to start and if so it does
    /// </summary>
    private void HandlePocketsReleased(bool nevergonnaHappen)
    {
        _releasingPockets = false;
        if ((_ctsActive && !_turnManager.keepTurn)) //Using cts when your pockets were covered
        {
            _callingShot = true;
            StartChoosingPocket("Choose only one pocket for your opponent to have available!");
        }
        else if(_mostPocketsWereCovered) //Most pockets were covered and we are not doing cts
        {
            _mostPocketsWereCovered = false;
            StartCoroutine(CallPocketWorkComplete());
        }
    }


    /// <summary>
    /// On player reverse determine end pocket and act on its status
    /// </summary>
    private void HandleReverse()
    {
        bool epActive = EndPocketStatus();
        DetermineEndPocket(epActive);
    }


    /// <summary>
    /// balls came to a stop so turn may be ending
    /// </summary>
    private void HandleBallsStopped(bool shot)
    {
        if (shot) //player shot so turn is progressing
        {
            bool nothingCalled = true; //Check if can move on -- PUT IN ALL IFS

            if (_ballManager.ballsBig)
            {
                nothingCalled = false;
                _ballManager.ballsBig = false;
                _ballManager.ResetGiantBalls();
                BigBallsShrunk?.Invoke(true); //Starts ball check - true so it comes back through and ends turn
            }

            if (_mostPocketsCovered) //Release pockets after a shot or turn switch //SWITCH OONLY MOST
            {
                nothingCalled = false;
                StartCoroutine(ReleasePockets());
            }
            else if ((_ctsActive && !_turnManager.keepTurn) && !_releasingPockets) //Using cts when your pockets arent covered - don't need to wait for release
            {
                if (_allPocketsCovered) //Release pockets so we can cover even if we don't end up covering them
                {
                    nothingCalled = false;
                    StartCoroutine(ReleasePockets());
                }
                else
                {
                    nothingCalled = false;
                    _callingShot = true;
                    StartChoosingPocket("Choose only one pocket for your opponent to have available!");
                }
            }
        
        
            if (nothingCalled) //Ready to switch turn
            {
                StartCoroutine(CallPocketWorkComplete());
            }
        }
        else //balls moved before player shot - most likely because of release pockets
        {
            Debug.Log("balls moved but shot was false");
            //IF JUST RELEASED RESPAWN POOL CUE
            if (_lastPocketEnded)
            {
                _lastPocketEnded = false;
                _poolCue.RespawnPoolCue();
            }
        }





        //Debug.Log("TurnENding");
        //bool epActive = EndPocketStatus();

        ////NON END POCKET
        //if (!epActive && mostPocketsCovered || allPocketsCovered) //release pockets at the end of the turn
        //{
        //    StartCoroutine(ReleasePockets()); // Calls balls stopped retrigering this event handler
        //}
        //else if (_turnManager.ctsActive && !_turnManager.keepTurn) //choose only if goin to switch turn after
        //{
        //    _callingShot = true;
        //    StartChoosingPocket("Choose only one pocket for your opponent to have available!");
        //}
        //else //END POCKET RELATED
        //{
        //    if (!epActive && _epRaised) //End Pocket needs to be lowered in case player reversed themselves on this turn
        //    {
        //        Debug.Log("Lower");
        //        StartCoroutine(LowerEndPocket());
        //        if (allPocketsCovered) StartCoroutine(ReleasePockets());
        //    }
        //    else if (epActive && !_epRaised) //EndPocket needs to be raised
        //    {
        //        Debug.Log("Raise");
        //        StartCoroutine(RaiseEndPocket());
        //        if (mostPocketsCovered) //Need to release these pockets to cover them
        //        {
        //            StartCoroutine(ReleasePockets());
        //        }
        //        else if (allPocketsCovered) //pockets already covered
        //        {
        //            StartCoroutine(CallPocketWorkComplete()); //Let turn manager switch turn / Reset turn
        //        }
        //        else //not covered
        //        {
        //            CoverPockets(true);
        //            StartCoroutine(CallPocketWorkComplete()); //Let turn manager switch turn / Reset turn
        //        }
        //    }
        //    else if (epActive && _epRaised) //Had to release itll come back to this
        //    {
        //        if (!allPocketsCovered)
        //        {
        //            CoverPockets(true);
        //            StartCoroutine(CallPocketWorkComplete()); //Let turn manager switch turn / Reset turn
        //        }
        //        else
        //        {
        //            StartCoroutine(CallPocketWorkComplete()); //Let turn manager switch turn / Reset turn
        //        }
        //    }
        //    else //Covers any other scenario
        //    {
        //        StartCoroutine(CallPocketWorkComplete()); //Let turn manager switch turn / Reset turn
        //    }
        //}
    }


    /// <summary>
    /// If the player is keeping turn determine end pocket and act on its status
    /// </summary>
    private void HandleKeepTurn()
    {
        bool epActive = EndPocketStatus();
        DetermineEndPocket(epActive);

    }


    /// <summary>
    /// On turn switch show the pockets being covered if player covered them
    /// </summary>
    /// <param name="sabotaged"></param>
    private void HandleTurnSwitched(bool sabotaged)
    {
        bool epActive = EndPocketStatus();
        DetermineEndPocket(epActive);

        //_sameTurn = false;
        if (_coverPockets && !epActive) //Check for call their shot asking to cover pockets -- If end pocket active pockets already covered
        {
            _coverPockets = false;
            CoverPockets(false);
        }
        else //Ignore cts
        {
            _coverPockets = false;
        }



        //Debug.Log("TurnSwitched");
        ////Check if this turn needs the End Pocket
        //bool epActive = EndPocketStatus();


        //if (epActive && !_epRaised) //EndPocket needs to be raise
        //{
        //    Debug.Log("Raise");
        //    StartCoroutine(RaiseEndPocket());
        //    if (mostPocketsCovered) //Need to release these pockets to cover them
        //    {
        //        StartCoroutine(ReleasePockets());
        //    }
        //    else if (allPocketsCovered) //pockets already covered
        //    {
        //        //nothing
        //    }
        //    else //not covered
        //    {
        //        CoverPockets(true);
        //    }
        //}
        //else if (!epActive && _epRaised) //End Pocket needs to be lowered
        //{
        //    Debug.Log("Lower");
        //    StartCoroutine(LowerEndPocket());
        //    if (allPocketsCovered) StartCoroutine(ReleasePockets());
        //}



        //if (_coverPockets && !epActive) //Check for call their shot asking to cover pockets
        //{
        //    _coverPockets = false;
        //    CoverPockets(false);
        //}
    }


    /// <summary>
    /// If pocket block PU this calls ChoosePocket
    /// </summary>
    /// <param name="powerUp"></param>
    private void HandlePUs(SO_PowerUp powerUp)
    {
        if (powerUp.id == "Pocket Block")
        {
            _pocketBlockActive = true;
            HideTempCorks();
            StartChoosingPocket("Choose a pocket to block for the rest of the game!");
        }
        if (powerUp.id == "Call Their Shot")
        {
            _ctsActive = true;
            SFXManager.Instance.PlaySFX(_ctsSFX, 1f, false, 0f); //Full volume, no loop, no delay
        }
        if (powerUp.id == "Reverse Card")
        {
            _reverseCardActive = true;
            HideTempCorks();
            StartChoosingPocket("Choose a pocket to bring back its most recent scored ball");
        }
    }

    #endregion

}
