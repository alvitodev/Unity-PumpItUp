// RhythmLane/Assets/Scripts/Game/Process/NoteObject.cs

using System.Collections;
using System.Collections.Generic;
using NoteEditor.DTO;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Process
{
    public class NoteObject : MonoBehaviour
    {
        private MusicDTO.Note note;
        public float time;
        private Image image;
        public bool clicked = false;
        public bool inQueue = false;

        [SerializeField]
        private List<NoteObject> chainedNotes;
        [SerializeField]
        private List<HoldingBar> bars;

        // Tambahkan variabel ini untuk menyimpan warna note
        public Color noteColor;
        public bool isInitialized = false;

        void Awake()
        {
            image = GetComponent<Image>();
        }

        public Vector2 GetPosition()
        {
            return GetComponent<RectTransform>().anchoredPosition;
        }

        public void SetPosition(Vector2 pos)
        {
            GetComponent<RectTransform>().anchoredPosition = pos;
        }

        public void Init(MusicDTO.Note n)
        {
            note = n;
            // Panggil fungsi untuk set warna berdasarkan block/lane
            SetColorByBlock(n.block);
            GetComponent<NoteAnimator>().InitializeAppearance();
            isInitialized = true;
        }

        // Ini fungsi baru untuk menentukan warna
        // RhythmLane/Assets/Scripts/Game/Process/NoteObject.cs

        public void SetColorByBlock(int block)
        {
            switch (block)
            {
                case 0: // Down-Left (Biru)
                    noteColor = new Color(0.2f, 0.6f, 1f);
                    break;
                case 1: // Up-Left (Merah)
                    noteColor = new Color(1f, 0.3f, 0.3f);
                    break;
                case 2: // Center (Kuning)
                    noteColor = new Color(1f, 0.9f, 0.3f);
                    break;
                case 3: // Up-Right (Merah)
                    noteColor = new Color(1f, 0.3f, 0.3f);
                    break;
                case 4: // Down-Right (Biru)
                    noteColor = new Color(0.2f, 0.6f, 1f);
                    break;
                default:
                    noteColor = Color.white;
                    break;
            }

            if (Type() == 2 && bars != null && bars.Count > 0)
            {
                foreach (var bar in bars)
                {
                    bar.SetColor(noteColor);
                }
            }
        }

        public int Type() { return note.type; }
        public int Block() { return note.block; }
        public int LPB() { return note.LPB; }
        public int Num() { return note.num; }

        public void AddChainedNote(NoteObject n)
        {
            if (chainedNotes == null)
            {
                chainedNotes = new List<NoteObject>();
            }
            chainedNotes.Add(n);
        }

        public NoteObject GetChainedNote()
        {
            return (chainedNotes == null || chainedNotes.Count == 0) ? null : chainedNotes[0];
        }

        public void AddHoldingBar(HoldingBar b)
        {
            if (bars == null)
            {
                bars = new List<HoldingBar>();
            }
            bars.Add(b);
        }

        public HoldingBar GetHoldingBar()
        {
            return (bars == null || bars.Count == 0) ? null : bars[0];
        }

        public void SetColor(Color c)
        {
            image.color = c;
        }

        public void Click()
        {
            // Gunakan warna yang sudah kita tentukan saat di-klik
            SetColor(noteColor * 1.5f + Color.gray);
            clicked = true;
        }

        private IEnumerator HoldingEffect()
        {
            var note = GetChainedNote();
            var bar = GetHoldingBar();
            yield return (note && bar);

            var parentRect = transform.parent.GetComponent<RectTransform>();
            var startY = parentRect.anchoredPosition.y;
            var startHeight = bar.GetHeight();

            while (!note.clicked)
            {
                var y = startHeight - (startY - parentRect.anchoredPosition.y);
                bar.SetHeight(y);
                yield return new WaitForEndOfFrame();
            }
        }

        public void Miss()
        {
            SetColor(Color.gray);
            clicked = true;

            if (Type() == 2)
            {
                if (GetChainedNote())
                {
                    GetChainedNote().Miss();
                }

                if (GetHoldingBar())
                {
                    GetHoldingBar().SetColor(Color.gray);
                }
            }
        }
    }
}