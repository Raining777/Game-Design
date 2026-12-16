using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PassingLight
{
    /// <summary>
    /// A's code-built storybook UI. Build() creates the whole hierarchy and is
    /// called by the editor tool to bake the prefabs; at runtime the prefab is
    /// ready to use. 1280x720 reference, Scale With Screen Size, paper / ink /
    /// gold palette, English text, unscaled-time animations.
    /// </summary>
    public sealed partial class PassingLightUI : MonoBehaviour
    {
        public Canvas canvas;
        public CanvasGroup fade;
        public Text seedText, lightText, contextVerb, contextObject, toastText, storyText, storyNumber, confirmTitle, confirmBody;
        public Text objectiveText, seedLabel;
        public Image[] seedMarks;
        public GameObject menu, controls, prologue, title, hud, pause, confirm, complete, demoEnd, loading;
        public GameObject context, toast;
        public Button startButton, howButton, quitButton, controlsBack, storyNext, storySkip, titleEnter, pauseOpen;
        public Button resumeButton, checkpointButton, restartButton, menuButton, cancelButton, acceptButton;
        public Button completeNext, completeReplay, completeMenu, demoReplay, demoMenu;
        public Text loadingText;

        // Polish fields
        public Image menuBackdrop;
        public Image[] menuOrbs;
        public CanvasGroup titleLayout, menuColumn, pauseCard, completeCard, confirmCard;
        public Text titleChapter, titleName, titleSubtitle;
        public Image titleDiamond, pauseDiamond, completeDiamond;
        public Image[] titleRules;
        public Image pauseRule, completeRule;
        public Image[] completeSeedSlots;
        public Text completeSeedCaption;

        Font font;
        static readonly Color Ink = new Color32(32, 59, 55, 255);
        static readonly Color Paper = new Color32(247, 244, 232, 255);
        static readonly Color Gold = new Color32(240, 203, 114, 255);
        static readonly Color InkSoft = new Color32(32, 59, 55, 205);

        int lastSeedCount = -1;
        string lastOwner = "";
        Coroutine hidingPrompt;

        static Sprite Art(string n) { return Resources.Load<Sprite>("PassingLight/" + n); }
        static Sprite WorldArt(string n) { return Resources.Load<Sprite>("WorldArt/" + n); }

        // ------------------------------------------------------------------
        // Build (editor-time, called by PassingLightUITools)
        // ------------------------------------------------------------------

        public void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var c = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            c.transform.SetParent(transform, false);
            canvas = c.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = c.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = .5f;

            BuildMenu();
            BuildControls();
            BuildPrologue();
            BuildTitle();
            BuildHud();
            BuildPause();
            BuildConfirm();
            BuildComplete();
            BuildDemoEnd();
            BuildLoadingAndToast();
            HideAll();
        }

        static void SetCopy(GameObject panel, string label, string value)
        {
            foreach(var text in panel.GetComponentsInChildren<Text>(true))
                if(text.name==label) { text.text=value; return; }
            Debug.LogWarning("Missing chapter label: "+label, panel);
        }

        public void ConfigureChapter(int chapter)
        {
            SetCopy(controls,"Goal","Share your light with one creature at a time.\nFind three seeds in each chapter.");
            if(chapter==1) return;
            bool sea=chapter==2;
            titleChapter.text=sea ? "CHAPTER TWO" : "CHAPTER THREE";
            titleName.text=sea ? "The Sleeping Sea" : "Night in the Ancient Tree";
            titleSubtitle.text=sea ? "Ride the currents. Wake the reef." : "Borrow their strength. Return the light.";
            SetCopy(title,"Watermark",chapter.ToString());
            SetButtonLabel(titleEnter,sea ? "Enter the Sea" : "Climb the Tree");
            SetCopy(pause,"Chapter header",titleChapter.text+"   ·   "+titleName.text.ToUpperInvariant());
            SetCopy(pause,"Pause line",sea ? "The tide can wait." : "The branches hold you safe.");
            if(!sea) return;
            SetCopy(complete,"Complete title","The sea stirs again");
            SetCopy(complete,"Complete line","Follow the roots up into the ancient tree.");
            SetCopy(complete,"Next chapter hint","Chapter Three · The Ancient Tree");
            SetButtonLabel(completeNext,"Follow the Roots");
            SetButtonLabel(completeReplay,"Replay the Sea");
        }

        public void ShowJourneyResult(int seeds)
        {
            SetCopy(demoEnd,"Heading","JOURNEY COMPLETE    ·    "+seeds+" / 9 SEEDS");
            SetCopy(demoEnd,"Title","The light lives on");
            SetCopy(demoEnd,"Description","Light runs from the roots to the sea.\nHigh in the branches, a new bud glows.");
            SetButtonLabel(demoReplay,"Begin Again");
            var card=demoReplay.transform.parent;
            for(int i=0;i<9;i++)
            {
                var mark=Img(card,"Journey seed "+i,new Vector2(188+i*32,247),
                    new Vector2(18,24),i<seeds ? Gold : InkSoft,Art("seed"));
                mark.raycastTarget=false;
                if(i<seeds) StartCoroutine(Tween.Scale(mark.rectTransform,1f,.32f,.07f*i,0f));
            }
        }

        void BuildMenu()
        {
            menu = Root("Main Menu");
            var backdrop = Img(menu.transform, "Menu illustration", Vector2.zero, Vector2.one, Color.white, Art("dawn"));
            Stretch(backdrop.rectTransform);
            menuBackdrop = backdrop;
            var vignette = Img(menu.transform, "Menu vignette", Vector2.zero, Vector2.one, Color.white, WorldArt("Vignette"));
            Stretch(vignette.rectTransform);
            var shade = Img(menu.transform, "Paper fade", new Vector2(0, 0), new Vector2(730, 720), Color.white, Art("menu_fade"));
            shade.type = Image.Type.Simple;

            var column = new GameObject("Menu column", typeof(RectTransform));
            column.transform.SetParent(menu.transform, false);
            Stretch((RectTransform)column.transform);
            menuColumn = column.AddComponent<CanvasGroup>();

            Label(column.transform, "Genre", "A NATURE PUZZLE PLATFORMER", 90, 78, 480, 26, 18, Ink);
            var ruleL = Img(column.transform, "Genre rule L", new Vector2(90, 88), new Vector2(60, 3), Gold);
            var ruleR = Img(column.transform, "Genre rule R", new Vector2(330, 88), new Vector2(60, 3), Gold);
            Label(column.transform, "Game title", "PASSING\nLIGHT", 86, 112, 560, 190, 88, Ink, TextAnchor.UpperLeft);
            Img(column.transform, "Title rule", new Vector2(90, 300), new Vector2(480, 3), Gold);
            Label(column.transform, "Tagline", "Carry the last light.\nWake the way to the ancient tree.", 90, 322, 520, 76, 25, Ink);

            // Menu fireflies drifting around the lockup
            menuOrbs = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                menuOrbs[i] = Img(column.transform, "Firefly " + i, new Vector2(470 + i * 60, 150 + i * 90), new Vector2(26, 26), new Color(Gold.r, Gold.g, Gold.b, 0.4f), Art("orb"));
            }

            startButton = Btn(column.transform, "Begin Journey", 90, 428, 300, 58, true);
            howButton = Btn(column.transform, "How to Play", 90, 500, 300, 58, false);
            quitButton = Btn(column.transform, "Quit", 90, 572, 300, 58, false);
            Label(menu.transform, "Menu nav hint", "UP / DOWN to choose   ·   ENTER to confirm", 90, 672, 480, 22, 16, InkSoft);

            AddButtonJuice(startButton); AddButtonJuice(howButton); AddButtonJuice(quitButton);
        }

        void BuildControls()
        {
            controls = Root("How to Play"); Dim(controls);
            var cp = Card(controls, "Instructions card", 650, 586);
            Label(cp, "Heading", "HOW TO PLAY", 36, 30, 578, 58, 34, Ink, TextAnchor.MiddleCenter);
            Img(cp, "Heading rule", new Vector2(85, 92), new Vector2(480, 3), Gold);

            string[] keys = { "A / D  or  Arrow keys", "SPACE", "E", "R", "ESC" };
            string[] acts = { "Move left and right", "Jump", "Give or take back the light", "Return to your checkpoint", "Pause or resume" };
            for (int i = 0; i < 5; i++)
            {
                Keycap(cp, "Keycap " + i, keys[i], new Vector2(44, 128 + i * 56), new Vector2(200, 40));
                Label(cp, "Action " + i, acts[i], 270, 130 + i * 56, 310, 36, 21, Ink);
            }
            Label(cp, "Goal", "One light wakes one plant at a time.\nFind three seeds to open the flower gate.", 40, 422, 570, 68, 21, Ink, TextAnchor.MiddleCenter);
            controlsBack = Btn(cp, "Back", 175, 509, 300, 55, true);
            AddButtonJuice(controlsBack);
        }

        void BuildPrologue()
        {
            prologue = Root("Prologue"); Dim(prologue, .48f);
            var storyCard = Middle(prologue.transform, "Story caption", 0, 86, 1040, 124);
            PaperPanel(storyCard, Ink);
            storyText = Label(storyCard, "Caption", "", 38, 18, 964, 92, 30, Paper, TextAnchor.MiddleCenter);
            storyNumber = Label(prologue.transform, "Page number", "1 / 4", 48, 648, 120, 34, 20, Paper);
            storySkip = Btn(prologue.transform, "Skip Story", 485, 632, 300, 56, false);
            storyNext = Btn(prologue.transform, "Next", 930, 632, 300, 56, true);
            AddButtonJuice(storySkip); AddButtonJuice(storyNext);
        }

        void BuildTitle()
        {
            title = Root("Level Title");
            var wash = Img(title.transform, "Dawn veil", Vector2.zero, Vector2.one, new Color(Paper.r, Paper.g, Paper.b, .88f));
            Stretch(wash.rectTransform);

            var tp = Middle(title.transform, "Title layout", 0, 0, 1040, 350);
            titleLayout = tp.gameObject.AddComponent<CanvasGroup>();

            Label(tp, "Watermark", "1", 0, 84, 1040, 300, 96, new Color(Ink.r, Ink.g, Ink.b, .08f), TextAnchor.MiddleCenter);

            var chapterRow = Rect(tp, "Chapter row", 0, 5, 1040, 44);
            Img(chapterRow, "Chapter rule L", new Vector2(262, 20), new Vector2(120, 3), Gold);
            Img(chapterRow, "Chapter rule R", new Vector2(658, 20), new Vector2(120, 3), Gold);
            titleChapter = Label(chapterRow, "Chapter", "CHAPTER ONE", 0, 0, 1040, 44, 20, Ink, TextAnchor.MiddleCenter);
            titleDiamond = Img(chapterRow, "Chapter diamond", new Vector2(512, 14), new Vector2(16, 16), Gold, WorldArt("Diamond"));

            titleName = Label(tp, "Level name", "Vinebridge Valley", 0, 66, 1040, 90, 60, Ink, TextAnchor.MiddleCenter);
            titleSubtitle = Label(tp, "Subtitle", "—  Light can wake sleeping things.  —", 0, 182, 1040, 48, 26, new Color32(214, 168, 78, 255), TextAnchor.MiddleCenter);
            titleEnter = Btn(tp, "Enter the Valley", 370, 271, 300, 58, true);
            // Center pivot so the breathing animation grows around the middle
            var enterRect = titleEnter.GetComponent<RectTransform>();
            enterRect.pivot = new Vector2(0.5f, 0.5f);
            enterRect.anchoredPosition = new Vector2(520, -300);
            AddButtonJuice(titleEnter);
            Label(tp, "Enter hint", "ENTER / SPACE to begin", 0, 338, 1040, 20, 15, InkSoft, TextAnchor.MiddleCenter);
        }

        void BuildHud()
        {
            hud = Root("In-game HUD");

            // World vignette + dawn top wash live with the HUD
            var vignette = Img(hud.transform, "World vignette", Vector2.zero, Vector2.one, new Color(1f, 1f, 1f, 0.6f), WorldArt("Vignette"));
            Stretch(vignette.rectTransform);
            var topWash = Img(hud.transform, "Dawn top wash", new Vector2(0, 0), new Vector2(1280, 190), new Color(245 / 255f, 200 / 255f, 140 / 255f, 0.07f), WorldArt("MistBand"));
            topWash.rectTransform.anchorMin = new Vector2(0, 1);
            topWash.rectTransform.anchorMax = new Vector2(1, 1);
            topWash.rectTransform.pivot = new Vector2(0.5f, 1f);
            topWash.rectTransform.sizeDelta = new Vector2(0, 190);

            // Seeds lockup: two lines + three gold marks
            var seeds = Rect(hud.transform, "Seeds", 48, 40, 300, 64); PaperPanel(seeds, Ink);
            Img(seeds, "Seed icon", new Vector2(18, 16), new Vector2(29, 37), Color.white, Art("seed"));
            seedLabel = Label(seeds, "Seed label", "SEEDS", 62, 8, 160, 20, 14, Gold);
            seedText = Label(seeds, "Seed count", "0 / 3", 60, 26, 160, 34, 28, Paper);
            seedMarks = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                seedMarks[i] = Img(seeds, "Seed mark " + i, new Vector2(224 + i * 23, 20), new Vector2(15, 22), new Color(Gold.r, Gold.g, Gold.b, .3f), Art("seed"));
                var outline = seedMarks[i].gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(Ink.r, Ink.g, Ink.b, .9f);
                outline.effectDistance = new Vector2(1, -1);
            }

            // Light owner
            var light = Rect(hud.transform, "Light status", 48, 116, 345, 52); PaperPanel(light, Paper);
            Img(light, "Light icon", new Vector2(12, 12), new Vector2(26, 26), Color.white, Art("orb"));
            lightText = Label(light, "Light location", "Light: with you", 49, 8, 283, 36, 21, Ink);

            // Objective line under the light panel (no panel, world-inked)
            objectiveText = Label(hud.transform, "Objective", "Follow the stream. Find three seeds.", 50, 176, 520, 26, 18, new Color(Ink.r, Ink.g, Ink.b, .8f));

            // Pause chip + control reminder chip
            pauseOpen = Btn(hud.transform, "ESC Pause", 1130, 40, 110, 38, false);
            Image pauseChip = pauseOpen.GetComponent<Image>();
            pauseChip.color = new Color(Paper.r, Paper.g, Paper.b, .85f);
            Text pauseLabel = pauseOpen.GetComponentInChildren<Text>();
            pauseLabel.text = "ESC Pause";
            pauseLabel.fontSize = 15;
            pauseLabel.color = Ink;
            pauseOpen.GetComponent<RectTransform>().sizeDelta = new Vector2(110, 38);
            AddButtonJuice(pauseOpen);

            var hintChip = Rect(hud.transform, "Control reminder", 950, 652, 280, 34); PaperPanel(hintChip, new Color(Paper.r, Paper.g, Paper.b, .8f));
            Label(hintChip, "Hint", "ESC Pause   ·   R Checkpoint", 14, 0, 252, 34, 14, Ink, TextAnchor.MiddleCenter);

            // Context prompt: E keycap + two-line lockup on an ink bar
            context = new GameObject("Context prompt", typeof(RectTransform));
            context.transform.SetParent(hud.transform, false);
            var cr = (RectTransform)context.transform;
            cr.anchorMin = cr.anchorMax = new Vector2(.5f, 0);
            cr.pivot = new Vector2(.5f, 0);
            cr.anchoredPosition = new Vector2(0, 40);
            cr.sizeDelta = new Vector2(720, 66);
            PaperPanel(cr, Ink);
            var keycap = Img(cr, "E keycap", new Vector2(14, 11), new Vector2(44, 44), Paper, Art("button"));
            Label(keycap.transform, "Key", "E", 0, 0, 44, 44, 22, Ink, TextAnchor.MiddleCenter);
            contextVerb = Label(cr, "Verb", "", 72, 6, 634, 30, 22, Paper);
            contextObject = Label(cr, "Object", "", 72, 34, 634, 26, 18, Gold);
            context.SetActive(false);
        }

        void BuildPause()
        {
            pause = Root("Pause"); Dim(pause);
            var pp = Card(pause, "Pause card", 560, 620);
            pauseCard = pp.gameObject.AddComponent<CanvasGroup>();

            Label(pp, "Chapter header", "CHAPTER ONE   ·   VINEBRIDGE VALLEY", 20, 26, 520, 24, 14, Gold, TextAnchor.MiddleCenter);
            pauseRule = Img(pp, "Pause rule", new Vector2(160, 58), new Vector2(240, 3), Gold);
            pauseDiamond = Img(pp, "Pause diamond", new Vector2(272, 51), new Vector2(16, 16), Gold, WorldArt("Diamond"));
            Label(pp, "Pause title", "Take a breath", 20, 72, 520, 65, 44, Ink, TextAnchor.MiddleCenter);
            Label(pp, "Pause line", "The valley will wait for you.", 20, 142, 520, 40, 22, InkSoft, TextAnchor.MiddleCenter);

            resumeButton = Btn(pp, "Continue Journey", 130, 200, 300, 56, true);
            checkpointButton = Btn(pp, "Return to Checkpoint", 130, 268, 300, 56, false);
            Label(pp, "Checkpoint note", "Seeds are kept. Plants fall asleep.", 130, 328, 300, 20, 15, InkSoft, TextAnchor.MiddleCenter);
            restartButton = Btn(pp, "Restart This Level", 130, 356, 300, 56, false);
            Label(pp, "Restart note", "Seeds will reset.", 130, 416, 300, 20, 15, InkSoft, TextAnchor.MiddleCenter);
            menuButton = Btn(pp, "Main Menu", 130, 444, 300, 56, false);

            var footer = Rect(pp, "Pause footer", 20, 540, 520, 40);
            Keycap(footer, "Key esc", "ESC", new Vector2(0, 2), new Vector2(66, 28));
            Label(footer, "Key esc act", "Continue", 74, 4, 96, 24, 15, Ink);
            Keycap(footer, "Key r", "R", new Vector2(184, 2), new Vector2(66, 28));
            Label(footer, "Key r act", "Checkpoint", 258, 4, 110, 24, 15, Ink);
            Keycap(footer, "Key enter", "ENTER", new Vector2(390, 2), new Vector2(90, 28));
            Label(footer, "Key enter act", "Confirm", 488, 4, 90, 24, 15, Ink);

            AddButtonJuice(resumeButton); AddButtonJuice(checkpointButton);
            AddButtonJuice(restartButton); AddButtonJuice(menuButton);
        }

        void BuildConfirm()
        {
            confirm = Root("Confirm"); Dim(confirm);
            var fp = Card(confirm, "Confirmation card", 600, 430);
            confirmCard = fp.gameObject.AddComponent<CanvasGroup>();
            confirmTitle = Label(fp, "Confirm title", "", 25, 31, 550, 70, 33, Ink, TextAnchor.MiddleCenter);
            confirmBody = Label(fp, "Confirm body", "", 45, 111, 510, 115, 23, Ink, TextAnchor.MiddleCenter);
            cancelButton = Btn(fp, "Cancel", 150, 257, 300, 57, true);
            acceptButton = Btn(fp, "Confirm", 150, 330, 300, 57, false);
            AddButtonJuice(cancelButton); AddButtonJuice(acceptButton);
        }

        void BuildComplete()
        {
            complete = Root("Level Complete"); Dim(complete, .55f);
            var ep = Card(complete, "Complete card", 640, 560);
            completeCard = ep.gameObject.AddComponent<CanvasGroup>();

            completeRule = Img(ep, "Complete rule", new Vector2(170, 36), new Vector2(300, 3), Gold);
            completeDiamond = Img(ep, "Complete diamond", new Vector2(312, 29), new Vector2(16, 16), Gold, WorldArt("Diamond"));

            completeSeedSlots = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                completeSeedSlots[i] = Img(ep, "Collected seed " + i, new Vector2(236 + i * 66, 74), new Vector2(40, 52), new Color(Gold.r, Gold.g, Gold.b, 0f), Art("seed"));
                var outline = completeSeedSlots[i].gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(Ink.r, Ink.g, Ink.b, .85f);
                outline.effectDistance = new Vector2(1, -1);
            }
            completeSeedCaption = Label(ep, "Seed caption", "Seeds 3 / 3", 20, 138, 600, 24, 16, InkSoft, TextAnchor.MiddleCenter);

            Label(ep, "Complete title", "The valley is awake", 20, 180, 600, 65, 40, Ink, TextAnchor.MiddleCenter);
            Label(ep, "Complete line", "Across the sea, the ancient tree is waiting.", 34, 252, 572, 56, 23, Ink, TextAnchor.MiddleCenter);
            completeNext = Btn(ep, "Toward the Sea", 170, 336, 300, 58, true);
            Label(ep, "Next chapter hint", "Chapter Two: The Sleeping Sea", 170, 398, 300, 20, 14, InkSoft, TextAnchor.MiddleCenter);
            completeReplay = Btn(ep, "Replay the Valley", 170, 428, 300, 58, false);
            completeMenu = Btn(ep, "Main Menu", 170, 500, 300, 58, false);
            AddButtonJuice(completeNext); AddButtonJuice(completeReplay); AddButtonJuice(completeMenu);
        }

        void BuildDemoEnd()
        {
            demoEnd = Root("Chapter End"); Dim(demoEnd, .55f);
            var dp = Card(demoEnd, "Chapter end card", 650, 470);
            Img(dp, "End rule", new Vector2(175, 40), new Vector2(300, 3), Gold);
            Img(dp, "End diamond", new Vector2(317, 33), new Vector2(16, 16), Gold, WorldArt("Diamond"));
            Label(dp, "Heading", "CHAPTER ONE COMPLETE", 28, 56, 594, 34, 18, Gold, TextAnchor.MiddleCenter);
            Label(dp, "Title", "The first journey is complete", 28, 96, 594, 60, 34, Ink, TextAnchor.MiddleCenter);
            Label(dp, "Description", "You found all three valley seeds.\nNext chapter: The Sleeping Sea.", 35, 170, 580, 78, 25, Ink, TextAnchor.MiddleCenter);
            demoReplay = Btn(dp, "Replay the Valley", 175, 284, 300, 58, true);
            demoMenu = Btn(dp, "Main Menu", 175, 356, 300, 58, false);
            AddButtonJuice(demoReplay); AddButtonJuice(demoMenu);
        }

        void BuildLoadingAndToast()
        {
            loading = Root("Loading");
            var bg = Img(loading.transform, "Background", Vector2.zero, Vector2.one, Ink);
            Stretch(bg.rectTransform);
            loadingText = Label(loading.transform, "Loading text", "Following the stream...", 0, 0, 1000, 90, 30, Paper, TextAnchor.MiddleCenter);
            Center(loadingText.rectTransform, Vector2.zero, new Vector2(1000, 90));

            toast = Root("Notice");
            var toastPanel = Middle(toast.transform, "Notice card", 0, -145, 880, 54);
            PaperPanel(toastPanel, Paper);
            toastText = Label(toastPanel, "Notice text", "", 14, 5, 852, 44, 23, Ink, TextAnchor.MiddleCenter);
            toast.SetActive(false);

            var fgo = Root("Transition Fade");
            var fimg = Img(fgo.transform, "Fade", Vector2.zero, Vector2.one, Ink);
            Stretch(fimg.rectTransform);
            fade = fgo.AddComponent<CanvasGroup>();
            fade.alpha = 0; fade.blocksRaycasts = false; fade.interactable = false;
            HideAll();
        }

        // ------------------------------------------------------------------
        // Views
        // ------------------------------------------------------------------

        public void HideAll()
        {
            foreach (var g in new[] { menu, controls, prologue, title, hud, pause, confirm, complete, demoEnd, loading, toast }) if (g) g.SetActive(false);
            if (context) context.SetActive(false);
        }

        public void ShowOnly(GameObject root, bool showHud = false)
        {
            bool wasMenu = menu != null && menu.activeSelf;
            bool wasTitle = title != null && title.activeSelf;

            HideAll();
            if (root) root.SetActive(true);
            FadeInPanel(root);
            if (showHud) hud.SetActive(true);

            if (root == menu && !wasMenu) StartCoroutine(PlayMenuEntrance());
            if (root == title && !wasTitle) StartCoroutine(PlayTitleEntrance());
        }

        public void PlayPauseEntrance()
        {
            if (pauseCard != null)
            {
                RectTransform rect = pauseCard.GetComponent<RectTransform>();
                StartCoroutine(Tween.Scale(rect, 1f, 0.28f, 0f, 0.96f));
                StartCoroutine(Tween.Fade(pauseCard, 1f, 0.25f, 0f));
            }
        }

        public void PlayConfirmEntrance()
        {
            if (confirmCard != null)
            {
                RectTransform rect = confirmCard.GetComponent<RectTransform>();
                StartCoroutine(Tween.Scale(rect, 1f, 0.22f, 0f, 0.94f));
                StartCoroutine(Tween.Fade(confirmCard, 1f, 0.2f, 0f));
            }
        }

        public void PlayCompleteEntrance(int collected)
        {
            if (completeSeedSlots == null) return;
            for (int i = 0; i < completeSeedSlots.Length; i++)
            {
                Image slot = completeSeedSlots[i];
                bool collected2 = i < collected;
                StartCoroutine(RevealSeed(slot, collected2, 0.25f * i));
            }
            if (completeCard != null)
            {
                StartCoroutine(Tween.Fade(completeCard, 1f, 0.3f, 0.1f));
            }
        }

        IEnumerator RevealSeed(Image slot, bool collected, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            if (slot == null) yield break;
            slot.color = new Color(Gold.r, Gold.g, Gold.b, collected ? 1f : 0.18f);
            StartCoroutine(Tween.Scale(slot.rectTransform, 1f, 0.35f, 0f, 0f));
        }

        IEnumerator PlayMenuEntrance()
        {
            if (menuColumn != null)
            {
                menuColumn.alpha = 0f;
                StartCoroutine(Tween.Fade(menuColumn, 1f, 0.45f));
            }
            yield return null;
        }

        IEnumerator PlayTitleEntrance()
        {
            if (titleLayout != null)
            {
                titleLayout.alpha = 0f;
                RectTransform rect = titleLayout.GetComponent<RectTransform>();
                Vector2 basePos = rect.anchoredPosition;
                rect.anchoredPosition = basePos + new Vector2(0f, 14f);
                StartCoroutine(Tween.Fade(titleLayout, 1f, 0.5f, 0.1f));
                StartCoroutine(Tween.MoveY(rect, basePos.y, 0.5f, 0.1f));
            }
            yield return null;
        }

        // ------------------------------------------------------------------
        // Snapshot application
        // ------------------------------------------------------------------

        public void Apply(LevelSnapshot snapshot)
        {
            seedText.text = Mathf.Clamp(snapshot.seedCount, 0, 3) + " / 3";

            for (int i = 0; i < seedMarks.Length; i++)
            {
                bool filled = i < snapshot.seedCount;
                seedMarks[i].color = new Color(Gold.r, Gold.g, Gold.b, filled ? 1f : .3f);
            }

            // Seed collection pulse
            if (snapshot.seedCount != lastSeedCount)
            {
                if (snapshot.seedCount > lastSeedCount && lastSeedCount >= 0)
                {
                    StartCoroutine(SeedCollectedPulse(snapshot.seedCount));
                }
                lastSeedCount = snapshot.seedCount;
            }

            // Light owner line
            string owner = OwnerLine(snapshot.lightOwner);
            if (owner != lastOwner)
            {
                lightText.text = owner;
                lastOwner = owner;
            }

            // Objective line (crossfade by re-tweening the colour)
            if (!string.IsNullOrEmpty(snapshot.objective))
            {
                if (objectiveText.text != snapshot.objective)
                {
                    objectiveText.text = snapshot.objective;
                    StartCoroutine(Tween.FadeColor(new GraphicTarget(objectiveText), new Color(Ink.r, Ink.g, Ink.b, .8f), 0.3f));
                    if (snapshot.canExit)
                    {
                        StartCoroutine(Tween.FadeColor(new GraphicTarget(objectiveText), new Color(214 / 255f, 168 / 255f, 78 / 255f, 1f), 0.4f));
                    }
                }
            }

            // Context prompt: split "verb. object detail" into two lines
            string prompt = snapshot.interaction ?? "";
            bool show = !string.IsNullOrEmpty(prompt);
            if (show)
            {
                int split = prompt.IndexOf(". ");
                if (split > 0 && split < prompt.Length - 2)
                {
                    contextVerb.text = prompt.Substring(0, split + 1);
                    contextObject.text = prompt.Substring(split + 2);
                }
                else
                {
                    contextVerb.text = prompt;
                    contextObject.text = "";
                }
            }
            if (show && hidingPrompt != null)
            {
                StopCoroutine(hidingPrompt);
                hidingPrompt=null;
                context.SetActive(false);
            }
            if (show && !context.activeSelf)
            {
                context.SetActive(true);
                CanvasGroup cg = context.GetComponent<CanvasGroup>();
                if (cg == null) cg = context.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
                StartCoroutine(Tween.Fade(cg, 1f, 0.18f));
            }
            else if (!show && context.activeSelf && hidingPrompt==null)
            {
                hidingPrompt=StartCoroutine(HideContextSoon());
            }
        }

        IEnumerator HideContextSoon()
        {
            CanvasGroup cg = context.GetComponent<CanvasGroup>();
            if (cg == null) cg = context.AddComponent<CanvasGroup>();
            yield return Tween.Fade(cg, 0f, 0.15f);
            hidingPrompt=null;
            context.SetActive(false);
        }

        // Called by PassingLightGame when a notice appears / expires.
        public void ToastShow()
        {
            toast.SetActive(true);
            CanvasGroup cg = toast.GetComponent<CanvasGroup>();
            if (cg == null) cg = toast.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            StartCoroutine(Tween.Fade(cg, 1f, 0.2f));
            RectTransform rect = toast.GetComponent<RectTransform>();
            StartCoroutine(Tween.Scale(rect, 1f, 0.2f, 0f, 0.96f));
        }

        public void ToastHide()
        {
            if (toast == null || !toast.activeSelf) return;
            CanvasGroup cg = toast.GetComponent<CanvasGroup>();
            if (cg == null) cg = toast.AddComponent<CanvasGroup>();
            StartCoroutine(HideToastSoon(cg));
        }

        IEnumerator HideToastSoon(CanvasGroup cg)
        {
            yield return Tween.Fade(cg, 0f, 0.3f);
            toast.SetActive(false);
        }

        IEnumerator SeedCollectedPulse(int newCount)
        {
            // Panel pop + count flash + the new mark blooming in
            RectTransform panel = seedText.transform.parent.GetComponent<RectTransform>();
            if (panel != null)
            {
                StartCoroutine(Tween.Scale(panel, 1.06f, 0.15f));
                yield return new WaitForSecondsRealtime(0.15f);
                StartCoroutine(Tween.Scale(panel, 1f, 0.15f));
            }
            StartCoroutine(Tween.FadeColor(new GraphicTarget(seedText), Gold, 0.25f));
            yield return new WaitForSecondsRealtime(0.25f);
            StartCoroutine(Tween.FadeColor(new GraphicTarget(seedText), Paper, 0.25f));

            int index = newCount - 1;
            if (index >= 0 && index < seedMarks.Length)
            {
                seedMarks[index].color = new Color(Gold.r, Gold.g, Gold.b, 1f);
                StartCoroutine(Tween.Scale(seedMarks[index].rectTransform, 1.15f, 0.35f, 0f, 0.6f));
                yield return new WaitForSecondsRealtime(0.35f);
                StartCoroutine(Tween.Scale(seedMarks[index].rectTransform, 1f, 0.15f));
            }
        }

        string OwnerLine(string owner)
        {
            if (owner == "Player") return "Light: with you";
            if (owner == "flying") return "Light: flying...";
            if (string.IsNullOrEmpty(owner)) return "Light: with you";
            return "Light: at " + owner;
        }

        // ------------------------------------------------------------------
        // Per-frame micro-motion
        // ------------------------------------------------------------------

        void Update()
        {
            float t = Time.unscaledTime;

            // Ken Burns on the menu backdrop
            if (menuBackdrop != null && menu.activeSelf)
            {
                float s = Mathf.Lerp(1f, 1.04f, 0.5f + 0.5f * Mathf.Sin(t * 0.24f));
                menuBackdrop.rectTransform.localScale = new Vector3(s, s, 1f);
            }

            // Menu fireflies
            if (menuOrbs != null && menu.activeSelf)
            {
                for (int i = 0; i < menuOrbs.Length; i++)
                {
                    if (menuOrbs[i] == null) continue;
                    float phase = i * 2.1f;
                    float speed = 0.55f + i * 0.18f;
                    var rt = menuOrbs[i].rectTransform;
                    Vector2 p = rt.anchoredPosition;
                    rt.anchoredPosition = new Vector2(
                        535f + i * 53f + Mathf.Sin(t * speed + phase) * 34f,
                        -305f - (i * 79f % 300f) + Mathf.Cos(t * speed * 1.3f + phase) * 26f);
                    var c = menuOrbs[i].color;
                    c.a = 0.25f + 0.2f * Mathf.Sin(t * (1.1f + i * 0.3f) + phase);
                    menuOrbs[i].color = c;
                }
            }

            // Title ornament shimmer + Enter button breathing
            if (title.activeSelf)
            {
                if (titleDiamond != null)
                {
                    var c = titleDiamond.color;
                    c.a = 0.55f + 0.45f * Mathf.Sin(t * 2.1f);
                    titleDiamond.color = c;
                }
                if (titleEnter != null)
                {
                    float s = 1f + 0.04f * Mathf.Sin(t * 2.4f);
                    titleEnter.transform.localScale = new Vector3(s, s, 1f);
                }
            }

            // Toast presentation handled by the game flow; nothing here.
        }

        // ------------------------------------------------------------------
        // Focus + helpers
        // ------------------------------------------------------------------

        public void Focus(Button button)
        {
            if (EventSystem.current && button && button.gameObject.activeInHierarchy)
                EventSystem.current.SetSelectedGameObject(button.gameObject);
        }

        public static void SetButtonLabel(Button b, string value)
        {
            Text label = b.GetComponentInChildren<Text>();
            if (label != null) label.text = value;
        }

        void AddButtonJuice(Button button)
        {
            ButtonJuice juice = button.gameObject.AddComponent<ButtonJuice>();
            juice.Wire(button);
        }

        GameObject Root(string name)
        {
            var g = new GameObject(name, typeof(RectTransform));
            g.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)g.transform);
            return g;
        }

        static RectTransform Rect(Transform p, string n, float x, float y, float w, float h)
        {
            var g = new GameObject(n, typeof(RectTransform));
            g.transform.SetParent(p, false);
            var r = (RectTransform)g.transform;
            r.anchorMin = r.anchorMax = new Vector2(0, 1);
            r.pivot = new Vector2(0, 1);
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
            return r;
        }

        static RectTransform Middle(Transform p, string n, float x, float y, float w, float h)
        {
            var r = Rect(p, n, 0, 0, w, h);
            Center(r, new Vector2(x, -y), new Vector2(w, h));
            return r;
        }

        static void Center(RectTransform r, Vector2 pos, Vector2 size)
        {
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f);
            r.anchoredPosition = pos;
            r.sizeDelta = size;
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.pivot = new Vector2(.5f, .5f);
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        static Image Img(Transform p, string n, Vector2 pos, Vector2 size, Color color, Sprite sprite = null)
        {
            var r = Rect(p, n, pos.x, pos.y, size.x, size.y);
            var i = r.gameObject.AddComponent<Image>();
            i.color = color;
            i.sprite = sprite;
            i.raycastTarget = false;
            return i;
        }

        static void PaperPanel(RectTransform r, Color color)
        {
            var i = r.gameObject.AddComponent<Image>();
            i.sprite = Art("panel");
            i.type = Image.Type.Sliced;
            i.color = color;
            i.raycastTarget = true;
        }

        static void Dim(GameObject root, float alpha = .48f)
        {
            var i = Img(root.transform, "World dim", Vector2.zero, Vector2.one, new Color(.065f, .14f, .12f, alpha));
            Stretch(i.rectTransform);
            i.raycastTarget = true;
        }

        static RectTransform Card(GameObject root, string n, float w, float h)
        {
            var r = Middle(root.transform, n, 0, 0, w, h);
            PaperPanel(r, Paper);
            return r;
        }

        void Keycap(Transform p, string n, string text, Vector2 pos, Vector2 size)
        {
            var r = Rect(p, n, pos.x, pos.y, size.x, size.y);
            var i = r.gameObject.AddComponent<Image>();
            i.sprite = Art("button");
            i.type = Image.Type.Sliced;
            i.color = Paper;
            i.raycastTarget = false;
            Label(r, "Label", text, 0, 0, size.x, size.y, 15, Ink, TextAnchor.MiddleCenter);
        }

        Text Label(Transform p, string n, string text, float x, float y, float w, float h, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var r = Rect(p, n, x, y, w, h);
            var t = r.gameObject.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return t;
        }

        Button Btn(Transform p, string text, float x, float y, float w, float h, bool primary)
        {
            var r = Rect(p, text, x, y, w, h);
            var i = r.gameObject.AddComponent<Image>();
            i.sprite = Art("button");
            i.type = Image.Type.Sliced;
            i.color = primary ? Ink : Paper;
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = i;
            var cs = b.colors;
            cs.normalColor = Color.white;
            cs.highlightedColor = new Color(1, .94f, .76f, 1);
            cs.selectedColor = cs.highlightedColor;
            cs.pressedColor = new Color(.76f, .85f, .76f, 1);
            cs.fadeDuration = .12f;
            b.colors = cs;
            Label(r, "Label", text, 12, 0, w - 24, h, 24, primary ? Paper : Ink, TextAnchor.MiddleCenter);
            return b;
        }
    }
}
