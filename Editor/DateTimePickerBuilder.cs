using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

namespace Kirito_Solutions
{
    public class DateTimePickerSceneBuilder
    {
        [MenuItem("GameObject/UI/DateTimePickerUI")]
        public static void CreateDateTimePickerScene()
        {
            // === Canvas ===
            GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;

            CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            // === Root Panel ===
            GameObject panel = new GameObject("DateTimePicker", typeof(RectTransform), typeof(Image), typeof(DateTimePicker));
            panel.transform.SetParent(canvasGO.transform, false);
            RectTransform panelRT = panel.GetComponent<RectTransform>();
            panelRT.anchorMin = new Vector2(0.5f, 0.5f);
            panelRT.anchorMax = new Vector2(0.5f, 0.5f);
            panelRT.pivot = new Vector2(0.5f, 0.5f);
            panelRT.sizeDelta = new Vector2(800, 600);
            panelRT.anchoredPosition = Vector2.zero;

            Image panelBG = panel.GetComponent<Image>();
            panelBG.color = new Color(0.7372549f, 0.7372549f, 0.7372549f, 0.3607843f);

            DateTimePicker picker = panel.GetComponent<DateTimePicker>();

            // ======BG Overlay ========
            GameObject bgOverlay = new GameObject("BG Overlay", typeof(RectTransform), typeof(Image));
            bgOverlay.transform.SetParent(canvasGO.transform);
            bgOverlay.transform.localPosition = Vector3.zero;
            bgOverlay.transform.localScale = Vector3.one;
            bgOverlay.GetComponent<Image>().color = panelBG.color;
            RectTransform bgOverlayRT = bgOverlay.GetComponent<RectTransform>();
            bgOverlayRT.anchorMin = new Vector2(0f, 0f);
            bgOverlayRT.anchorMax = new Vector2(1f, 1f);
            bgOverlayRT.pivot = new Vector2(0.5f, 0.5f);
            bgOverlayRT.anchoredPosition = new Vector2(0, 0);
            bgOverlayRT.sizeDelta = new Vector2(1920, 1080);

            // === Month Header ===
            GameObject header = CreateText("MonthYearLabel", "January 2025", panel.transform, 28, TextAlignmentOptions.Center, Color.white);
            RectTransform headerRT = header.GetComponent<RectTransform>();
            headerRT.anchorMin = new Vector2(0.5f, 1f);
            headerRT.anchorMax = new Vector2(0.5f, 1f);
            headerRT.pivot = new Vector2(0.5f, 1f);
            headerRT.anchoredPosition = new Vector2(0, -40);
            picker.monthYearLabel = header.GetComponent<TextMeshProUGUI>();

            // Prev / Next buttons
            Button prevBtn = CreateButton("PrevMonthButton", "<", panel.transform, new Vector2(-300, 230));
            Button nextBtn = CreateButton("NextMonthButton", ">", panel.transform, new Vector2(300, 230));
            picker.prevMonthButton = prevBtn;
            picker.nextMonthButton = nextBtn;

            // === Calendar Grid ===
            GameObject gridGO = new GameObject("DaysGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGO.transform.SetParent(panel.transform, false);
            RectTransform gridRT = gridGO.GetComponent<RectTransform>();
            gridRT.anchorMin = new Vector2(0.5f, 0.5f);
            gridRT.anchorMax = new Vector2(0.5f, 0.5f);
            gridRT.pivot = new Vector2(0.5f, 0.5f);
            gridRT.sizeDelta = new Vector2(600, 300);
            gridRT.anchoredPosition = new Vector2(0, 0);

            GridLayoutGroup glg = gridGO.GetComponent<GridLayoutGroup>();
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 7;
            glg.cellSize = new Vector2(80, 50);
            glg.spacing = new Vector2(5, 5);

            picker.daysGridContainer = gridRT;

            // === Day Button Prefab ===
            GameObject dayPrefab = CreateButton("DayButton", "1", null, Vector2.zero).gameObject;
            dayPrefab.AddComponent<DateButton>(); // your DateButton script must exist
            picker.dayButtonPrefab = dayPrefab;

            // === Time Controls ===
            GameObject timeRow = new GameObject("TimeControls", typeof(RectTransform));
            timeRow.transform.SetParent(panel.transform, false);
            RectTransform timeRT = timeRow.GetComponent<RectTransform>();
            timeRT.anchorMin = new Vector2(0.5f, 0f);
            timeRT.anchorMax = new Vector2(0.5f, 0f);
            timeRT.pivot = new Vector2(0.5f, 0f);
            timeRT.sizeDelta = new Vector2(600, 100);
            timeRT.anchoredPosition = new Vector2(0, 80);

            TMP_Dropdown hour = CreateTMPDropdown("HourDropdown", timeRow.transform, new Vector2(-200, 0));
            TMP_Dropdown minute = CreateTMPDropdown("MinuteDropdown", timeRow.transform, new Vector2(0, 0));
            TMP_Dropdown ampm = CreateTMPDropdown("AmPmDropdown", timeRow.transform, new Vector2(200, 0));
            ampm.ClearOptions();
            ampm.AddOptions(new System.Collections.Generic.List<string> { "AM", "PM" });

            Toggle toggle24 = CreateToggle("Use24HourToggle", "24h", timeRow.transform, new Vector2(300, 0));

            picker.hourDropdown = hour;
            picker.minuteDropdown = minute;
            picker.amPmDropdown = ampm;
            picker.use24HourToggle = toggle24;

            // === Confirm / Cancel Buttons ===
            Button confirm = CreateButton("ConfirmButton", "Confirm", panel.transform, new Vector2(-100, -250), new Color(0.2f, 0.6f, 1f));
            Button cancel = CreateButton("CancelButton", "Cancel", panel.transform, new Vector2(100, -250), new Color(0.8f, 0.2f, 0.2f));

            picker.confirmButton = confirm;
            picker.cancelButton = cancel;

            Selection.activeGameObject = panel;
        }

        // ---- Helpers ----
        private static GameObject CreateText(string name, string text, Transform parent, int fontSize, TextAlignmentOptions align, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.color = color;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(400, 60);
            return go;
        }

        private static Button CreateButton(string name, string label, Transform parent, Vector2 anchoredPos, Color? color = null)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            if (parent != null) go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(140, 50);
            rt.anchoredPosition = anchoredPos;

            Image img = go.GetComponent<Image>();
            img.color = color ?? new Color(0.7372549f, 0.7372549f, 0.7372549f, 0.3607843f);

            GameObject txtGO = CreateText("Label", label, go.transform, 20, TextAlignmentOptions.Center, Color.white);
            RectTransform txtRT = txtGO.GetComponent<RectTransform>();
            txtRT.anchorMin = Vector2.zero;
            txtRT.anchorMax = Vector2.one;
            txtRT.offsetMin = Vector2.zero;
            txtRT.offsetMax = Vector2.zero;

            return go.GetComponent<Button>();
        }

        // Requires: using TMPro; using UnityEngine.UI;
        private static TMP_Dropdown CreateTMPDropdown(string name, Transform parent, Vector2 anchoredPos)
        {
            // Root dropdown object
            GameObject root = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(TMP_Dropdown));
            root.transform.SetParent(parent, false);
            var rootRT = root.GetComponent<RectTransform>();
            rootRT.sizeDelta = new Vector2(120, 36);
            rootRT.anchoredPosition = anchoredPos;

            Image rootImage = root.GetComponent<Image>();
            rootImage.color = Color.white;

            TMP_Dropdown dd = root.GetComponent<TMP_Dropdown>();
            dd.ClearOptions();

            // Caption label (visible selected value)
            GameObject captionGO = new GameObject("Caption", typeof(RectTransform), typeof(TextMeshProUGUI));
            captionGO.transform.SetParent(root.transform, false);
            var captionRT = captionGO.GetComponent<RectTransform>();
            captionRT.anchorMin = Vector2.zero;
            captionRT.anchorMax = Vector2.one;
            captionRT.offsetMin = Vector2.zero;
            captionRT.offsetMax = Vector2.zero;
            var captionTMP = captionGO.GetComponent<TextMeshProUGUI>();
            captionTMP.text = "";
            captionTMP.fontSize = 18;
            captionTMP.color = Color.black;
            captionTMP.alignment = TextAlignmentOptions.Center;
            dd.captionText = captionTMP;

            // Placeholder
            GameObject placeholderGO = new GameObject("Placeholder", typeof(RectTransform), typeof(TextMeshProUGUI));
            placeholderGO.transform.SetParent(root.transform, false);
            var phRT = placeholderGO.GetComponent<RectTransform>();
            phRT.anchorMin = Vector2.zero;
            phRT.anchorMax = Vector2.one;
            phRT.offsetMin = Vector2.zero;
            phRT.offsetMax = Vector2.zero;
            var phTMP = placeholderGO.GetComponent<TextMeshProUGUI>();
            phTMP.text = "Select";
            phTMP.fontSize = 18;
            phTMP.color = Color.gray;
            phTMP.alignment = TextAlignmentOptions.Center;
            dd.placeholder = phTMP;

            // ===== build template (must be inactive) =====
            GameObject templateGO = new GameObject("Template", typeof(RectTransform), typeof(Image));
            templateGO.transform.SetParent(root.transform, false);
            var templateRT = templateGO.GetComponent<RectTransform>();
            templateRT.pivot = new Vector2(0.5f, 1f);
            templateRT.anchorMin = new Vector2(0f, 0f);
            templateRT.anchorMax = new Vector2(1f, 0f);
            templateRT.sizeDelta = new Vector2(0, 200);
            // default hide
            templateGO.SetActive(false);

            Image templateImage = templateGO.GetComponent<Image>();
            templateImage.color = new Color(0.7372549f, 0.7372549f, 0.7372549f, 0.3607843f);

            // Viewport (used by ScrollRect/Mask)
            GameObject viewportGO = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask)); // Mask or RectMask2D
            viewportGO.transform.SetParent(templateGO.transform, false);
            var viewportRT = viewportGO.GetComponent<RectTransform>();
            viewportRT.anchorMin = new Vector2(0f, 0f);
            viewportRT.anchorMax = new Vector2(1f, 1f);
            viewportRT.offsetMin = new Vector2(8, 8);
            viewportRT.offsetMax = new Vector2(-8, -8);
            Image viewportImg = viewportGO.GetComponent<Image>();
            viewportImg.color = new Color(1, 1, 1, 0.001f); // nearly transparent, mask needs graphic
            Mask viewportMask = viewportGO.GetComponent<Mask>();
            viewportMask.showMaskGraphic = false;

            // Content (vertical list)
            GameObject contentGO = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGO.transform.SetParent(viewportGO.transform, false);
            var contentRT = contentGO.GetComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0f, 1f);
            contentRT.anchorMax = new Vector2(1f, 1f);
            contentRT.pivot = new Vector2(0.5f, 1f);
            contentRT.anchoredPosition = Vector2.zero;
            contentRT.sizeDelta = new Vector2(0, 0);

            var vlg = contentGO.GetComponent<VerticalLayoutGroup>();
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.spacing = 2f;
            var csf = contentGO.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Single item prefab (Toggle + Label) — TMP expects a Toggle inside template content
            GameObject itemGO = new GameObject("Item", typeof(RectTransform), typeof(Toggle), typeof(Image));
            itemGO.transform.SetParent(contentGO.transform, false);
            var itemRT = itemGO.GetComponent<RectTransform>();
            itemRT.sizeDelta = new Vector2(0, 30);

            // background for toggle (targetGraphic)
            Image itemBG = itemGO.GetComponent<Image>();
            itemBG.color = new Color(0.7372549f, 0.7372549f, 0.7372549f, 0.3607843f);

            Toggle itemToggle = itemGO.GetComponent<Toggle>();
            itemToggle.targetGraphic = itemBG;
            // create checkmark (optional, kept hidden)
            GameObject check = new GameObject("Item Checkmark", typeof(RectTransform), typeof(Image));
            check.transform.SetParent(itemGO.transform, false);
            RectTransform checkRT = check.GetComponent<RectTransform>();
            checkRT.anchorMin = new Vector2(1f, 0.5f);
            checkRT.anchorMax = new Vector2(1f, 0.5f);
            checkRT.sizeDelta = new Vector2(20, 20);
            checkRT.anchoredPosition = new Vector2(-16, 0);
            Image checkImg = check.GetComponent<Image>();
            checkImg.color = new Color(0.7372549f, 0.7372549f, 0.7372549f, 0.3607843f);
            itemToggle.graphic = checkImg;

            // item label (TMP)
            GameObject itemLabelGO = new GameObject("Item Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            itemLabelGO.transform.SetParent(itemGO.transform, false);
            RectTransform itemLabelRT = itemLabelGO.GetComponent<RectTransform>();
            itemLabelRT.anchorMin = new Vector2(0f, 0f);
            itemLabelRT.anchorMax = new Vector2(1f, 1f);
            itemLabelRT.offsetMin = new Vector2(8, 0);
            itemLabelRT.offsetMax = new Vector2(-32, 0);
            var itemLabelTMP = itemLabelGO.GetComponent<TextMeshProUGUI>();
            itemLabelTMP.text = "Option";
            itemLabelTMP.fontSize = 16;
            itemLabelTMP.color = Color.black;
            itemLabelTMP.alignment = TextAlignmentOptions.MidlineLeft;

            // remove item from the scene content but keep as a template child - (we keep it under Content)
            // important: template must contain at least one Toggle item for TMP to locate it.
            // mark template inactive already above

            // ScrollRect on template
            var scroll = templateGO.AddComponent<ScrollRect>();
            scroll.content = contentRT;
            scroll.viewport = viewportRT;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 10f;

            // assign references on dd
            dd.template = templateRT;
            dd.itemText = itemLabelTMP;
            dd.captionText = captionTMP;
            dd.placeholder = phTMP;

            // make the template invisible by default (TMP expects it inactive)
            templateGO.SetActive(false);

            // NOTE: dd.itemImage / captionImage not used here; options will use itemText
            return dd;
        }


        private static Toggle CreateToggle(string name, string label, Transform parent, Vector2 anchoredPos)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100, 40);
            rt.anchoredPosition = anchoredPos;

            // background
            GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            RectTransform bgRT = bg.GetComponent<RectTransform>();
            bgRT.sizeDelta = new Vector2(20, 20);
            Image bgImg = bg.GetComponent<Image>();
            bgImg.color = Color.white;

            // checkmark
            GameObject ck = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
            ck.transform.SetParent(bg.transform, false);
            Image ckImg = ck.GetComponent<Image>();
            ckImg.color = Color.green;
            rt = ck.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(20, 20);

            // label
            GameObject txt = CreateText("Label", label, go.transform, 18, TextAlignmentOptions.Left, Color.white);
            RectTransform txtRT = txt.GetComponent<RectTransform>();
            txtRT.anchoredPosition = new Vector2(30, 0);

            Toggle toggle = go.GetComponent<Toggle>();
            toggle.targetGraphic = bgImg;
            toggle.graphic = ckImg;

            return toggle;
        }
    }
}
