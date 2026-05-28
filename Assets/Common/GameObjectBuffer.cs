using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Common
{
    public sealed class GameObjectBuffer
    {
        public static GameObjectBuffer Buffer { get { return Lazy.Value; } }
        static readonly Lazy<GameObjectBuffer> Lazy = new(() => new GameObjectBuffer());
        static readonly ConcurrentDictionary<string, ConcurrentBag<GameObject>> BufferDict;
        static GameObjectBuffer() => BufferDict = new();
        public static void ResetBuffer() => BufferDict.Clear();
        public static GameObject GetObject(GameObject gameObjectToGetOrAdd, Vector3 pos, Quaternion rot)
        {
            var name = gameObjectToGetOrAdd.name.IndexOf(' ') < 1 ? gameObjectToGetOrAdd.name : gameObjectToGetOrAdd.name.Substring(0, gameObjectToGetOrAdd.name.IndexOf(' ')).Trim();

            if (BufferDict.TryGetValue(name, out _) && BufferDict[name].TryTake(out var bufferedGameObject))
            {
                bufferedGameObject.transform.SetPositionAndRotation(pos, rot);
                bufferedGameObject.SetActive(true);
                return bufferedGameObject;
            }

            return UnityEngine.Object.Instantiate(gameObjectToGetOrAdd, pos, rot);
        }
        public static void PushObject(GameObject gameObject)
        {
            gameObject.SetActive(false);
            var name = gameObject.name.Replace("(Clone)", "").Trim();

            if (!BufferDict.ContainsKey(name)) BufferDict.TryAdd(name, new ConcurrentBag<GameObject>());

            BufferDict[name].Add(gameObject);
        }
    }
}