using System.Collections.Generic;
using UnityEngine;

public class UpdateManager
{
    private static UpdateManager instance;
    public static UpdateManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new UpdateManager();
            }
            return instance;
        }
    }

    private readonly HashSet<IUpdate> updateSet = new HashSet<IUpdate>();

    public void Register(IUpdate updatable)
    {
        if (!updateSet.Contains(updatable))
        {
            updateSet.Add(updatable);
        }
    }

    public void Unregister(IUpdate updatable)
    {
        updateSet.Remove(updatable);
    }

    public void Update()
    {
        foreach (var updatable in updateSet)
        {
            updatable.OnUpdate(Time.deltaTime);
        }
    }
}