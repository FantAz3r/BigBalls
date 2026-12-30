using System.Collections.Generic;
using UnityEngine;

public static class Tools
{
    public static void ClearCollection<T> (List<T> collection) where T : MonoBehaviour
    {
        if (collection.Count == 0)
            return;

        foreach (var item in collection)
        {
            if(item!=null)
                GameObject.Destroy(item.gameObject);
        }

        collection.Clear();
    }
}
