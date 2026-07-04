using UnityEngine;
using UnityEditor;

public static class AudioManagerAutoCreator
{
    [MenuItem("Tools/Auto Attach/Audio Manager")]
    public static void CreateAudioManagerGO()
    {
        // Anti-Clone mechanism
        GameObject oldGo = GameObject.Find("AudioManager");
        if (oldGo != null)
        {
            Object.DestroyImmediate(oldGo);
        }

        GameObject go = new GameObject("AudioManager");
        
        AudioManager audioManager = go.AddComponent<AudioManager>();
        
        AudioSource musicSource = go.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = true;
        musicSource.volume = 0.5f;

        AudioSource sfxSource = go.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        
        audioManager.musicSource = musicSource;
        audioManager.sfxSource = sfxSource;

        Selection.activeGameObject = go;
    }
}
