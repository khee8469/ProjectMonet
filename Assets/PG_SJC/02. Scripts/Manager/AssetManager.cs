using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jc
{
    // Addressable Asset Manager
    public class AssetManager : Singleton<AssetManager>
    {
        protected Dictionary<int, AudioClip> audioMap = new Dictionary<int, AudioClip>();
        public Dictionary<int, AudioClip> AudioMap { get { return audioMap; } }

        public void InitSetting()
        {

        }
    }
}
