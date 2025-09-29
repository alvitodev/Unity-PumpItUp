// RhythmLane/Assets/Scripts/Game/Process/NoteAnimator.cs

using UnityEngine;
using UnityEngine.UI;

public class NoteAnimator : MonoBehaviour
{
    public Sprite[] spritesDL, spritesUL, spritesC, spritesUR, spritesDR;
    public float frameRate = 12f;

    private Image image;
    private Sprite[] currentSprites;
    private int currentFrame = 0;
    private float timer = 0f;
    private Game.Process.NoteObject noteObject;

    void Awake()
    {
        image = GetComponent<Image>();
        noteObject = GetComponent<Game.Process.NoteObject>();
    }

    public void InitializeAppearance()
    {
        int block = noteObject.Block();

        // KEMBALIKAN LOGIKA PEMILIHAN SPRITE KE VERSI ASLI
        switch (block)
        {
            case 0: currentSprites = spritesDR; break;
            case 1: currentSprites = spritesUR; break;
            case 2: currentSprites = spritesC; break;
            case 3: currentSprites = spritesUL; break;
            case 4: currentSprites = spritesDL; break;
        }

        if (noteObject.Type() == 1) // Note Biasa
        {
            if (currentSprites != null && currentSprites.Length > 0)
            {
                image.sprite = currentSprites[0];
            }
        }
        else // Note Akhir (HoldNoteObject)
        {
            // Atur sprite-nya ke frame pertama (tidak beranimasi)
            if (currentSprites != null && currentSprites.Length > 0)
            {
                image.sprite = currentSprites[0];
            }

            // Atasi warna tint pada ekornya
            Transform vfxChild = transform.Find("VFX");
            if (vfxChild != null)
            {
                Image vfxImage = vfxChild.GetComponent<Image>();
                if (vfxImage != null)
                {
                    vfxImage.color = Color.white;
                }
            }
        }
    }

    void LateUpdate()
    {
        // TAMBAHKAN PENGECEKAN INI UNTUK MENGHENTIKAN ERROR
        if (!noteObject.isInitialized) return;

        // Hanya animasikan note biasa (tipe 1)
        if (noteObject.Type() != 1) return;

        if (currentSprites != null && currentSprites.Length > 0)
        {
            timer += Time.deltaTime;
            if (timer >= 1f / frameRate)
            {
                timer = 0f;
                currentFrame = (currentFrame + 1) % currentSprites.Length;
                image.sprite = currentSprites[currentFrame];
            }
        }
    }
}