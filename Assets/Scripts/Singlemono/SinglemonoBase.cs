using UnityEditor;
using UnityEngine;

public class SinglemonoBase<T> : MonoBehaviour where T : SinglemonoBase<T>
{
    private static T _instance;
    private static bool _isDestroyed = false;
    [SerializeField] private bool dontDestroyOnLoad = true;
    public static T Instance
    {
        get
        {
            if(_isDestroyed)
            {
                return null;
            }

            if(_instance == null)
            {
                _instance = FindAnyObjectByType<T>();
                if (_instance == null)
                {
                    GameObject singletonObject = new GameObject(typeof(T).Name);
                    _instance = singletonObject.AddComponent<T>();
                }
            }

            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if(_instance == null)
        {
            _instance = this as T;
            _isDestroyed = false;

            if (dontDestroyOnLoad) DontDestroyOnLoad(gameObject);
        }
        else if(_instance != this)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

#if UNITY_EDITOR

    protected virtual void OnEnable()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    protected virtual void OnDisable()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
    }

    private void OnPlayModeStateChanged(UnityEditor.PlayModeStateChange state)
    {
        if (state == UnityEditor.PlayModeStateChange.ExitingPlayMode || state == PlayModeStateChange.ExitingEditMode)
        {
            _isDestroyed = true;

            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
#endif
}
