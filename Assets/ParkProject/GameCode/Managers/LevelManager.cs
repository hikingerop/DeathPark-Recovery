// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/LevelManager.txt. "VA" = virtual address in libil2cpp.so.
// LevelBase.Scenes is a virtual call (vtable slot 4).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "LevelManager", menuName = "Managers/Level manager")]
public class LevelManager : ScriptableObject
{
    private bool _isQuitting;

    private PlayerLevel _playerNextLevel;

    private SceneInfo _mainScene;

    private int _sceneCount;

    private int _loadedSceneCount;

    private List<AsyncOperation> _sceneLoadingOperations;

    private LevelBase _currentLevelAsync;

    private LevelBase _finalScene;

    private PlayerLevel _playerLevelAsync;

    public LevelBase CurrentLevel
    {
        // VA 0xE69258
        get;
        // VA 0xE69260
        private set;
    }

    public PlayerLevel PlayerLevel
    {
        // VA 0xE69268
        get;
        // VA 0xE69270
        private set;
    }

    // add VA 0xE62184 / remove VA 0xE69278
    public event EventHandler<LevelEventArgs> levelLoaded;

    public Action loaderFinish;

    // VA 0xE6002C
    public void ClearInfo()
    {
        PlayerLevel = null;
        _mainScene = null;
        _playerNextLevel = null;
        _sceneLoadingOperations = null;
        _sceneCount = 0;
        _loadedSceneCount = 0;
        _finalScene = null;
        _currentLevelAsync = null;
        CurrentLevel = null;
        _playerLevelAsync = null;
    }

    // VA 0xE60320
    public void LoadMenu()
    {
        EventManager.Instance.SendEvent(EventsNames.UI.BLACK_SCREEN, true);
        foreach (Scene scene in GetAllScenes())
        {
            if (scene.name != "Start")
            {
                SceneManager.UnloadSceneAsync(scene.name);
            }
        }
        SceneManager.sceneLoaded += OnMenuLoaded;
        SceneManager.LoadScene("Menu", LoadSceneMode.Additive);
    }

    // VA 0xE69328
    private List<Scene> GetAllScenes()
    {
        List<Scene> scenes = new List<Scene>();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            scenes.Add(SceneManager.GetSceneAt(i));
        }
        return scenes;
    }

    // VA 0xE69424
    private void OnMenuLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        SceneManager.SetActiveScene(scene);
        SceneManager.sceneLoaded -= OnMenuLoaded;
        EventManager.Instance.SendEvent(EventsNames.UI.BLACK_SCREEN, false);
    }

    // VA 0xE695B0
    public void LoadSavedGame(PlayerLevel playerLevel)
    {
        foreach (Scene scene in GetAllScenes())
        {
            if (scene.name != "Start")
            {
                SceneManager.UnloadSceneAsync(scene.name);
            }
        }
        SceneManager.LoadSceneAsync("Bedroom", LoadSceneMode.Additive);
        LoadLevel(playerLevel);
        if (ProgressManager.Instance.PlayerInfo.Lives == 1)
        {
            GameManager.Instance.Level.LoadFinalSceneAsync(LevelInfo.EndBad);
        }
        GameManager.Instance.StartCoroutine(ShowLives());
        GameManager.Instance.StartCoroutine(ShowTarget());
    }

    // VA 0xE69924 (MusicManager.StopPlaying() inlined: _audioSource.Stop())
    public void LoadLevel(PlayerLevel playerLevel)
    {
        PlayerLevel = playerLevel;
        GameManager.Instance.Music.StopPlaying();
        GameManager.Instance.HitSound.Play("ChangeLevel");
        EventManager.Instance.SendEvent(EventsNames.UI.LOADING, new LoadingEventParams(true, PlayerLevel.level));
        UnloadCurrentLevel();
        CurrentLevel = LevelBase.GetLevel(PlayerLevel.level);
        GameManager.Instance.StartCoroutine(LoadLevelScenes(CurrentLevel));
    }

    // VA 0xE69B24 (closure <>c__DisplayClass36_0, lambda b__0 VA 0xE6BCF0: x => x.name == scene.Name)
    public void LoadFinalSceneAsync(LevelInfo level)
    {
        if (_finalScene != null)
        {
            List<Scene> scenes = GetAllScenes();
            foreach (SceneInfo scene in _finalScene.Scenes)
            {
                if (scenes.Any(x => x.name == scene.Name))
                {
                    SceneManager.UnloadSceneAsync(scene.Name);
                }
            }
        }
        _finalScene = LevelBase.GetLevel(level);
        foreach (SceneInfo scene in _finalScene.Scenes)
        {
            SceneManager.LoadSceneAsync(scene.Name, LoadSceneMode.Additive);
        }
    }

    // VA 0xE69F98 (iterator <ShowLives>d__25, MoveNext VA 0xE6C648)
    private IEnumerator ShowLives()
    {
        yield return new WaitForSecondsRealtime(SettingsManager.Instance.TimeShowLoading + 2f);
        EventManager.Instance.SendEvent(EventsNames.UI.SHOW_PERKS);
    }

    // VA 0xE69FF0 (iterator <ShowTarget>d__26, MoveNext VA 0xE6C84C)
    private IEnumerator ShowTarget()
    {
        yield return new WaitForSecondsRealtime(SettingsManager.Instance.TimeShowLoading + 3f);
        GameManager.Instance.Target.ShowNextTarget();
    }

    // VA 0xE6A098 (PlayerManager.GetPlayer() inlined: _player)
    public void ActivateBedroom()
    {
        Scene scene = SceneManager.GetSceneByName("Bedroom");
        SceneManager.SetActiveScene(scene);
        SceneManager.MoveGameObjectToScene(GameManager.Instance.Player.GetPlayer().gameObject, scene);
        if (CurrentLevel.Level != LevelInfo.Park)
        {
            UnloadCurrentLevel();
            LoadLevelAsync(LevelInfo.Park);
            AllowLevelAsyncActivation();
            CurrentLevel = LevelBase.GetLevel(LevelInfo.Bedroom);
        }
        EventManager.Instance.SendEvent(EventsNames.Game.ACTIVATE_BEDROOM);
    }

    // VA 0xE6A23C (closure <>c__DisplayClass39_0, lambda b__0 VA 0xE6BD34: x => x.name == scene.Name)
    private void UnloadCurrentLevel()
    {
        if (CurrentLevel != null && !CurrentLevel.DontUnload)
        {
            List<Scene> scenes = GetAllScenes();
            foreach (SceneInfo scene in CurrentLevel.Scenes)
            {
                if (scenes.Any(x => x.name == scene.Name))
                {
                    SceneManager.UnloadSceneAsync(scene.Name);
                }
            }
        }
    }

    // VA 0xE6A52C
    public void LoadLevelAsync(LevelInfo level)
    {
        _sceneLoadingOperations = new List<AsyncOperation>();
        _currentLevelAsync = LevelBase.GetLevel(level);
        foreach (SceneInfo scene in _currentLevelAsync.Scenes)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(scene.Name, LoadSceneMode.Additive);
            operation.allowSceneActivation = false;
            _sceneLoadingOperations.Add(operation);
        }
    }

    // VA 0xE6A7DC (lambda <>c.<AllowLevelAsyncActivation>b__32_0 VA 0xE6BBA0)
    public void AllowLevelAsyncActivation()
    {
        if (_sceneLoadingOperations != null)
        {
            _sceneLoadingOperations.ForEach(x => x.allowSceneActivation = true);
        }
    }

    // VA 0xE6A8FC (iterator <LoadLevelScenes>d__29, MoveNext VA 0xE6C15C; lambda <>c.<LoadLevelScenes>b__29_0
    // VA 0xE6BB8C: x => x.IsMain)
    private IEnumerator LoadLevelScenes(LevelBase level)
    {
        _mainScene = level.Scenes.Single(x => x.IsMain);
        _sceneCount = level.Scenes.Count;
        _loadedSceneCount = 0;
        SceneManager.sceneLoaded += OnSceneLoaded;
        foreach (SceneInfo scene in level.Scenes)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(scene.Name, LoadSceneMode.Additive);
            while (!operation.isDone)
            {
                yield return null;
            }
        }
    }

    // VA 0xE6A990
    public void LoadPlayerLevelAsync(PlayerLevel playerLevel)
    {
        _sceneLoadingOperations = new List<AsyncOperation>();
        _playerLevelAsync = playerLevel;
        _currentLevelAsync = LevelBase.GetLevel(playerLevel.level);
        foreach (SceneInfo scene in _currentLevelAsync.Scenes)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(scene.Name, LoadSceneMode.Additive);
            operation.allowSceneActivation = false;
            _sceneLoadingOperations.Add(operation);
        }
    }

    // VA 0xE6AC48 (lambda <>c.<LevelAsyncIsDone>b__33_0 VA 0xE6BBBC: x => x.isDone)
    public bool LevelAsyncIsDone()
    {
        if (_sceneLoadingOperations != null)
        {
            return _sceneLoadingOperations.All(x => x.isDone);
        }
        return false;
    }

    // VA 0xE6AD54 (lambda <>c.<StartLevelAsync>b__34_0 VA 0xE6BBD4: x => x.IsMain)
    public void StartLevelAsync()
    {
        if (_currentLevelAsync == null)
        {
            return;
        }
        bool updateSubscribers;
        if (CurrentLevel == null)
        {
            SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
            updateSubscribers = true;
        }
        else
        {
            bool dontUnload = CurrentLevel.DontUnload;
            UnloadCurrentLevel();
            updateSubscribers = !dontUnload;
        }
        SceneInfo mainScene = _currentLevelAsync.Scenes.First(x => x.IsMain);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(mainScene.Name));
        CurrentLevel = _currentLevelAsync;
        PlayerLevel = _playerLevelAsync;
        _playerLevelAsync = null;
        _sceneLoadingOperations = null;
        _currentLevelAsync = null;
        if (updateSubscribers)
        {
            UpdateSubscribers();
        }
    }

    // VA 0xE6AF38
    private void UpdateSubscribers()
    {
        levelLoaded?.Invoke(this, new LevelEventArgs(PlayerLevel));
    }

    // VA 0xE6AFC4 (closure <>c__DisplayClass35_0, lambdas b__0 VA 0xE6BBFC: x => x.Scenes.Any(b__1),
    // b__1 VA 0xE6BCC0: s => s.Name == activeScene.name)
    public void LoadLevelInEditor()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        CurrentLevel = LevelBase.GetAllLevels().FirstOrDefault(x => x.Scenes.Any(s => s.Name == activeScene.name));
        PlayerLevel = new PlayerLevel(CurrentLevel.Level, PlayerStartPoint.Respawn);
        UpdateSubscribers();
    }

    // VA 0xE6B138 (lambda <>c.<StartFinalScene>b__37_0 VA 0xE6BBE8: x => x.IsMain)
    public void StartFinalScene()
    {
        if (CurrentLevel == null)
        {
            SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
        }
        else
        {
            UnloadCurrentLevel();
        }
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(_finalScene.Scenes.First(x => x.IsMain).Name));
    }

    // VA 0xE6B350 (closure <>c__DisplayClass41_0, lambda b__0 VA 0xE6BD78: x => x.Name != scene.name)
    private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        if (CurrentLevel.Scenes.All(x => x.Name != scene.name))
        {
            return;
        }
        if (_mainScene.Name == scene.name)
        {
            SceneManager.SetActiveScene(scene);
        }
        _loadedSceneCount++;
        if (_loadedSceneCount == _sceneCount)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            GameManager.Instance.StartCoroutine(HideLoading());
        }
    }

    // VA 0xE6B580 (iterator <HideLoading>d__42, MoveNext VA 0xE6BDAC)
    private IEnumerator HideLoading()
    {
        float deltaTime = 0.5f;
        yield return new WaitForSecondsRealtime(SettingsManager.Instance.TimeShowLoading - deltaTime);
        UpdateSubscribers();
        if (!SettingsManager.Instance.PaidSettings.NoAds)
        {
            deltaTime += 2f;
            // UNCERTAIN: virtual call at AdsManager vtable offset 0x188, taken as slot 5 = ShowAd(string placement).
            GameManager.Instance.Ads.ShowAd("");
        }
        yield return new WaitForSeconds(deltaTime);
        EventManager.Instance.SendEvent(EventsNames.UI.LOADING, new LoadingEventParams(false));
        loaderFinish?.Invoke();
    }

    // VA 0xE6B608
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE6B614
    private void OnEnable()
    {
        Debug.Log("LevelManager подписка на события");
        EventManager.Instance.StartListening<PlayerLevel>(EventsNames.Game.NEXT_LEVEL, OnNextLevel);
        EventManager.Instance.StartListening(EventsNames.Game.CHANGE_LEVEL, OnLevelChange);
    }

    // VA 0xE6B844
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        Debug.Log("LevelManager отписка от событий");
        EventManager.Instance.StopListening<PlayerLevel>(EventsNames.Game.NEXT_LEVEL, OnNextLevel);
        EventManager.Instance.StopListening(EventsNames.Game.CHANGE_LEVEL, OnLevelChange);
    }

    // VA 0xE6BA90
    private void OnNextLevel(PlayerLevel nextLevel)
    {
        _playerNextLevel = nextLevel;
    }

    // VA 0xE6BA98
    private void OnLevelChange()
    {
        if (_playerNextLevel != null)
        {
            Resources.UnloadUnusedAssets();
            GameManager.Instance.Player.SetActive(false);
            LoadLevel(_playerNextLevel);
        }
    }
}
