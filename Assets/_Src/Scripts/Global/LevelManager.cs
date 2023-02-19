using System;
using System.Collections;
using Brackeys9.Entity.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Brackeys9
{
    public class LevelManager : MonoBehaviour
    {
        [SerializeField]
        private Animator _anim;

        [SerializeField]
        private GameObject _soundManager;

        private void Awake()
        {
            if (!GameObject.FindGameObjectWithTag("SoundManager"))
            {
                Instantiate(_soundManager);
            }
        }

        public void Reload()
        {
            StartCoroutine(LoadCurrentLevel());
        }

        private IEnumerator LoadCurrentLevel()
        {
            if (GameObject.FindGameObjectWithTag("Player"))
            {
                GameObject
                    .FindGameObjectWithTag("Player")
                    .GetComponent<PlayerController>()
                    .canMove = false;
            }

            _anim.Play("Out");
            yield return new WaitForSeconds(1.5f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void FinishLevel()
        {
            StartCoroutine(LoadNextLevel());
        }

        private IEnumerator LoadNextLevel()
        {
            if (GameObject.FindGameObjectWithTag("Player"))
            {
                GameObject
                    .FindGameObjectWithTag("Player")
                    .GetComponent<PlayerController>()
                    .canMove = false;
            }

            yield return new WaitForSeconds(1f);
            _anim.Play("Out");
            yield return new WaitForSeconds(1.5f);
            if (
                SceneManager.GetActiveScene().buildIndex + 1
                >= SceneManager.sceneCountInBuildSettings
            )
            {
                SceneManager.LoadScene(0);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
        }
    }
}
