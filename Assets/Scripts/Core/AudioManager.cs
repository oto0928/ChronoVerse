using UnityEngine;
using System.Collections.Generic;

namespace ChronoVerse.Core
{
    /// <summary>
    /// オーディオ管理システム
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager _instance;
        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<AudioManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("AudioManager");
                        _instance = go.AddComponent<AudioManager>();
                    }
                }
                return _instance;
            }
        }

        [Header("Audio Sources")]
        private AudioSource bgmSource;
        private AudioSource ambientSource;
        private List<AudioSource> sfxSources = new List<AudioSource>();

        [Header("設定")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float bgmVolume = 0.7f;
        [Range(0f, 1f)] public float sfxVolume = 0.8f;
        [Range(0f, 1f)] public float ambientVolume = 0.5f;

        private const int SFX_POOL_SIZE = 10;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeAudioSources();
        }

        /// <summary>
        /// オーディオソースの初期化
        /// </summary>
        private void InitializeAudioSources()
        {
            // BGM用のAudioSource
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.volume = bgmVolume * masterVolume;

            // アンビエント用のAudioSource
            ambientSource = gameObject.AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.playOnAwake = false;
            ambientSource.volume = ambientVolume * masterVolume;

            // SFX用のAudioSourceプール
            for (int i = 0; i < SFX_POOL_SIZE; i++)
            {
                AudioSource sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
                sfxSource.volume = sfxVolume * masterVolume;
                sfxSources.Add(sfxSource);
            }

            Debug.Log("AudioManager: 初期化完了");
        }

        /// <summary>
        /// BGMを再生
        /// </summary>
        public void PlayBGM(AudioClip clip, bool fadeIn = false, float fadeTime = 1f)
        {
            if (clip == null)
            {
                Debug.LogWarning("AudioManager: BGMクリップがnullです");
                return;
            }

            if (bgmSource.clip == clip && bgmSource.isPlaying)
            {
                return; // 既に同じBGMが再生中
            }

            if (fadeIn && bgmSource.isPlaying)
            {
                StartCoroutine(FadeOutAndPlayBGM(clip, fadeTime));
            }
            else
            {
                bgmSource.clip = clip;
                bgmSource.Play();
            }
        }

        /// <summary>
        /// BGMを停止
        /// </summary>
        public void StopBGM(bool fadeOut = false, float fadeTime = 1f)
        {
            if (fadeOut)
            {
                StartCoroutine(FadeOutBGM(fadeTime));
            }
            else
            {
                bgmSource.Stop();
            }
        }

        /// <summary>
        /// アンビエントサウンドを再生
        /// </summary>
        public void PlayAmbient(AudioClip clip)
        {
            if (clip == null) return;

            ambientSource.clip = clip;
            ambientSource.Play();
        }

        /// <summary>
        /// アンビエントサウンドを停止
        /// </summary>
        public void StopAmbient()
        {
            ambientSource.Stop();
        }

        /// <summary>
        /// SEを再生
        /// </summary>
        public void PlaySFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null)
            {
                Debug.LogWarning("AudioManager: SFXクリップがnullです");
                return;
            }

            // 空いているAudioSourceを探す
            AudioSource availableSource = GetAvailableSFXSource();
            if (availableSource != null)
            {
                availableSource.volume = sfxVolume * masterVolume * volumeScale;
                availableSource.PlayOneShot(clip);
            }
        }

        /// <summary>
        /// 3D空間でSEを再生
        /// </summary>
        public void PlaySFX3D(AudioClip clip, Vector3 position, float volumeScale = 1f)
        {
            if (clip == null) return;

            AudioSource.PlayClipAtPoint(clip, position, sfxVolume * masterVolume * volumeScale);
        }

        /// <summary>
        /// 使用可能なSFX AudioSourceを取得
        /// </summary>
        private AudioSource GetAvailableSFXSource()
        {
            foreach (var source in sfxSources)
            {
                if (!source.isPlaying)
                {
                    return source;
                }
            }

            // 全て使用中の場合は最初のものを返す
            return sfxSources[0];
        }

        /// <summary>
        /// マスターボリュームを設定
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            UpdateAllVolumes();
        }

        /// <summary>
        /// BGMボリュームを設定
        /// </summary>
        public void SetBGMVolume(float volume)
        {
            bgmVolume = Mathf.Clamp01(volume);
            bgmSource.volume = bgmVolume * masterVolume;
        }

        /// <summary>
        /// SFXボリュームを設定
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            UpdateSFXVolumes();
        }

        /// <summary>
        /// アンビエントボリュームを設定
        /// </summary>
        public void SetAmbientVolume(float volume)
        {
            ambientVolume = Mathf.Clamp01(volume);
            ambientSource.volume = ambientVolume * masterVolume;
        }

        /// <summary>
        /// 全てのボリュームを更新
        /// </summary>
        private void UpdateAllVolumes()
        {
            bgmSource.volume = bgmVolume * masterVolume;
            ambientSource.volume = ambientVolume * masterVolume;
            UpdateSFXVolumes();
        }

        /// <summary>
        /// SFXボリュームを更新
        /// </summary>
        private void UpdateSFXVolumes()
        {
            foreach (var source in sfxSources)
            {
                source.volume = sfxVolume * masterVolume;
            }
        }

        /// <summary>
        /// BGMをフェードアウトして新しいBGMを再生
        /// </summary>
        private System.Collections.IEnumerator FadeOutAndPlayBGM(AudioClip newClip, float fadeTime)
        {
            float startVolume = bgmSource.volume;

            for (float t = 0; t < fadeTime; t += Time.deltaTime)
            {
                bgmSource.volume = Mathf.Lerp(startVolume, 0, t / fadeTime);
                yield return null;
            }

            bgmSource.Stop();
            bgmSource.clip = newClip;
            bgmSource.Play();

            for (float t = 0; t < fadeTime; t += Time.deltaTime)
            {
                bgmSource.volume = Mathf.Lerp(0, bgmVolume * masterVolume, t / fadeTime);
                yield return null;
            }

            bgmSource.volume = bgmVolume * masterVolume;
        }

        /// <summary>
        /// BGMをフェードアウト
        /// </summary>
        private System.Collections.IEnumerator FadeOutBGM(float fadeTime)
        {
            float startVolume = bgmSource.volume;

            for (float t = 0; t < fadeTime; t += Time.deltaTime)
            {
                bgmSource.volume = Mathf.Lerp(startVolume, 0, t / fadeTime);
                yield return null;
            }

            bgmSource.Stop();
            bgmSource.volume = bgmVolume * masterVolume;
        }
    }
}

