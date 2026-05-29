using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace VRShowroom
{
    /// <summary>
    /// 월드 공간에 떠 있는 인터랙티브 안내 패널을 런타임에 생성한다.
    /// "테마 변경" 버튼은 EnvironmentController.NextTheme 에 연결되며,
    /// 현재 테마 이름을 라벨에 표시한다. XR Ray Interactor 의 UI 포인터로 누를 수 있다.
    /// </summary>
    public class ShowroomUIPanel : MonoBehaviour
    {
        [Tooltip("버튼이 제어할 환경 컨트롤러")]
        public EnvironmentController environment;

        [Tooltip("패널이 배치될 위치 (쇼룸 원점 기준)")]
        public Vector3 panelPosition = new Vector3(0f, 1.6f, 4f);

        private TextMeshProUGUI _statusLabel;

        private void Start()
        {
            if (environment == null)
                environment = FindObjectOfType<EnvironmentController>();

            BuildPanel();
            UpdateStatusLabel();
        }

        private void BuildPanel()
        {
            var canvasGo = new GameObject("ShowroomPanel", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            var rect = canvas.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(600f, 400f);
            rect.position = panelPosition;
            // 월드 공간 1유닛 = 1m 가 되도록 캔버스 픽셀을 0.001 스케일로 축소
            rect.localScale = Vector3.one * 0.001f;
            rect.rotation = Quaternion.Euler(0f, 180f, 0f);

            CreateBackground(rect);
            CreateTitle(rect);
            _statusLabel = CreateStatusLabel(rect);
            CreateThemeButton(rect);
        }

        private void CreateBackground(RectTransform parent)
        {
            var bgGo = new GameObject("Background", typeof(Image));
            var bg = bgGo.GetComponent<Image>();
            bg.color = new Color(0.1f, 0.11f, 0.14f, 0.92f);
            StretchToParent(bgGo.GetComponent<RectTransform>(), parent);
        }

        private void CreateTitle(RectTransform parent)
        {
            var title = CreateText("Title", parent, "VR SHOWROOM", 48, FontStyles.Bold);
            title.alignment = TextAlignmentOptions.Center;
            var r = title.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0f, 0.7f);
            r.anchorMax = new Vector2(1f, 0.95f);
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }

        private TextMeshProUGUI CreateStatusLabel(RectTransform parent)
        {
            var label = CreateText("Status", parent, "", 36, FontStyles.Normal);
            label.alignment = TextAlignmentOptions.Center;
            var r = label.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0f, 0.45f);
            r.anchorMax = new Vector2(1f, 0.65f);
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
            return label;
        }

        private void CreateThemeButton(RectTransform parent)
        {
            var btnGo = new GameObject("ThemeButton", typeof(Image), typeof(Button));
            var img = btnGo.GetComponent<Image>();
            img.color = new Color(0.2f, 0.5f, 0.9f);

            var r = btnGo.GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchorMin = new Vector2(0.25f, 0.1f);
            r.anchorMax = new Vector2(0.75f, 0.32f);
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;

            var btnLabel = CreateText("Label", r, "테마 변경", 32, FontStyles.Bold);
            btnLabel.alignment = TextAlignmentOptions.Center;
            StretchToParent(btnLabel.GetComponent<RectTransform>(), r);

            var button = btnGo.GetComponent<Button>();
            button.onClick.AddListener(OnThemeButtonClicked);
        }

        private void OnThemeButtonClicked()
        {
            if (environment == null) return;
            environment.NextTheme();
            UpdateStatusLabel();
        }

        private void UpdateStatusLabel()
        {
            if (_statusLabel == null || environment == null) return;
            var themes = environment.themes;
            if (themes != null && themes.Length > 0)
            {
                var current = themes[environment.CurrentIndex];
                _statusLabel.text = $"Theme: {current.name}";
            }
        }

        private static TextMeshProUGUI CreateText(string objName, RectTransform parent,
            string content, float fontSize, FontStyles style)
        {
            var go = new GameObject(objName, typeof(TextMeshProUGUI));
            var text = go.GetComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = Color.white;
            go.GetComponent<RectTransform>().SetParent(parent, false);
            return text;
        }

        private static void StretchToParent(RectTransform child, RectTransform parent)
        {
            child.SetParent(parent, false);
            child.anchorMin = Vector2.zero;
            child.anchorMax = Vector2.one;
            child.offsetMin = Vector2.zero;
            child.offsetMax = Vector2.zero;
        }
    }
}
