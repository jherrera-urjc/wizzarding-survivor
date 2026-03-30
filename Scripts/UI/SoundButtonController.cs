using UnityEngine;
using UnityEngine.UI;

public class SoundButtonController : MonoBehaviour
{
    public Sprite activateMusicSprite;
    public Sprite deactivateMusicSprite;
    public Sprite activateSFXSprite;
    public Sprite deactivateSFXSprite;
    public SoundTypeButton soundTypeButton;

    public enum SoundTypeButton { Music, SFX}

    private void Start()
    {
        Image buttonImg = GetComponent<Image>();
        if (buttonImg == null)
        {
            Debug.LogError("Null img component");
            return;
        }
        if (soundTypeButton == SoundTypeButton.Music)
        {
            if (AudioManager.Instance.GetIsMusicActive())
            {
                buttonImg.sprite = deactivateMusicSprite;
            }
            else
            {
                buttonImg.sprite = activateMusicSprite;
            }
        }

        if (soundTypeButton == SoundTypeButton.SFX)
        {
            if (AudioManager.Instance.GetIsSFXActive())
            {
                buttonImg.sprite = deactivateSFXSprite;
            }
            else
            {
                buttonImg.sprite = activateSFXSprite;
            }
        }
    }

    public void OnChangeStatus() 
    {
        Image buttonImg = GetComponent<Image>();
        if (buttonImg == null)
        {
            Debug.LogError("Null img component");
            return;
        }
        switch (soundTypeButton)
        {
            case SoundTypeButton.Music:
                AudioManager.Instance.SetIsMusicAtive(!AudioManager.Instance.GetIsMusicActive());
                if (AudioManager.Instance.GetIsMusicActive())
                {
                    AudioManager.Instance.UnPauseMusic();
                    buttonImg.sprite = deactivateMusicSprite;
                } else
                {
                    AudioManager.Instance.PauseMusic();
                    buttonImg.sprite = activateMusicSprite;
                }
                break;
            case SoundTypeButton.SFX:
                if (!AudioManager.Instance.GetIsSFXActive())
                {
                    buttonImg.sprite = deactivateSFXSprite;
                }
                else
                {
                    buttonImg.sprite = activateSFXSprite;
                }
                AudioManager.Instance.SetIsSFXAtive(!AudioManager.Instance.GetIsSFXActive());
                break;
            default:
                Debug.LogError("Invalid audio type");
                break;
        }    
    }

}
