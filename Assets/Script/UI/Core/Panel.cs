using System.Collections.Generic;

/// <summary>
/// Base class for all UI Panels
/// </summary>
public class Panel : ViewBase
{
    public Intent intent;
}

/// <summary>
/// parameter container for Panel
/// </summary>
public class Intent
{
    // Intent对象池
    private static readonly Stack<Intent> pool = new Stack<Intent>(8);

    public static Intent GetFromPool<T>() where T : Panel, new()
    {
        Intent intent = pool.Count > 0 ? pool.Pop() : new Intent();
        intent.Clear();
        return intent.SetPrefabName(typeof(T).Name);
    }

    public static void Release(Intent intent)
    {
        if (intent == null) return;
        intent.Clear();
        pool.Push(intent);
    }

    private void Clear()
    {
        PrefabName = null;
        boolParams?.Clear();
        intParams?.Clear();
        floatParams?.Clear();
        stringParams?.Clear();
        objectParams?.Clear();
    }
    public static Intent Get<T>() where T : Panel, new()
    {
        // 兼容老接口，直接用池
        return GetFromPool<T>();
    }

    // Prefab name to load the panel
    public string PrefabName { get; private set; }

    private Dictionary<string, bool> boolParams;
    private Dictionary<string, int> intParams;
    private Dictionary<string, float> floatParams;
    private Dictionary<string, string> stringParams;
    private Dictionary<string, object> objectParams;

    public Intent SetPrefabName(string prefabName)
    {
        this.PrefabName = prefabName;
        return this;
    }

    public void AddBool(string key, bool value)
    {
        boolParams ??= new Dictionary<string, bool>();
        boolParams[key] = value;
    }

    public void AddInt(string key, int value)
    {
        intParams ??= new Dictionary<string, int>();
        intParams[key] = value;
    }

    public void AddFloat(string key, float value)
    {
        floatParams ??= new Dictionary<string, float>();
        floatParams[key] = value;
    }

    public void AddString(string key, string value)
    {
        stringParams ??= new Dictionary<string, string>();
        stringParams[key] = value;
    }

    public void AddObject(string key, object value)
    {
        objectParams ??= new Dictionary<string, object>();
        objectParams[key] = value;
    }

    public bool TryGetBool(string key, out bool result)
    {
        if (boolParams == null)
        {
            result = default;
            return false;
        }

        return boolParams.TryGetValue(key, out result);
    }

    public bool TryGetInt(string key, out int result)
    {
        if (intParams == null)
        {
            result = default;
            return false;
        }

        return intParams.TryGetValue(key, out result);
    }

    public bool TryGetFloat(string key, out float result)
    {
        if (floatParams == null)
        {
            result = default;
            return false;
        }

        return floatParams.TryGetValue(key, out result);
    }

    public bool TryGetString(string key, out string result)
    {
        if (stringParams == null)
        {
            result = default;
            return false;
        }

        return stringParams.TryGetValue(key, out result);
    }

    public bool TryGetObject<T>(string key, out T result)
    {
        if (objectParams == null)
        {
            result = default;
            return false;
        }

        if (objectParams.TryGetValue(key, out object value) && value is T tValue)
        {
            result = tValue;
            return true;
        }

        result = default;
        return false;
    }
}