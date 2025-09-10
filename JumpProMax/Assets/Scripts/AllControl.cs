using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AllControl : MonoBehaviour
{
    public class GameManager
    {
        private int _score = 0;
        private static GameManager _instance;
        private bool _isInitialized = false;

        public int Score => _score;

        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameManager();
                    _instance.Initialize();
                }
                return _instance;
            }
        }

        private void Initialize()
        {
            if (!_isInitialized)
            {
                SceneManager.sceneLoaded += OnSceneLoaded;
                _isInitialized = true;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // 请将"MainScene"替换为你的主场景实际名称
            if (scene.name == "MainScene")
            {
                Reset();
            }
        }

        public void AddScore(int amount)
        {
            _score += amount;
        }

        public void Reset()
        {
            _score = 0;
        }
    }
}