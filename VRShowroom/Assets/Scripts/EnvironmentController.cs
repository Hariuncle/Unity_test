using System;
using UnityEngine;

namespace VRShowroom
{
    [Serializable]
    public struct EnvironmentTheme
    {
        public string name;
        public Color ambientLight;
        public Color fogColor;
        public Color skyboxTint;
    }

    /// <summary>
    /// 쇼룸의 분위기(조명/안개/배경 색)를 테마 단위로 전환한다.
    /// UI 패널의 버튼이 NextTheme / ApplyTheme 를 호출해 런타임에 환경을 바꾼다.
    /// </summary>
    public class EnvironmentController : MonoBehaviour
    {
        [Tooltip("순환하며 적용할 테마 목록. 비어 있으면 기본 테마 3종을 자동 생성한다.")]
        public EnvironmentTheme[] themes;

        [Tooltip("테마 전환에 걸리는 시간 (초)")]
        public float transitionDuration = 0.6f;

        public int CurrentIndex { get; private set; }

        private float _transitionStart;
        private EnvironmentTheme _from;
        private EnvironmentTheme _to;
        private bool _transitioning;

        private void Awake()
        {
            if (themes == null || themes.Length == 0)
                themes = BuildDefaultThemes();
        }

        private void Start()
        {
            ApplyImmediate(themes[0]);
        }

        public void NextTheme()
        {
            int next = (CurrentIndex + 1) % themes.Length;
            ApplyTheme(next);
        }

        public void ApplyTheme(int index)
        {
            if (index < 0 || index >= themes.Length) return;

            _from = CaptureCurrent();
            _to = themes[index];
            CurrentIndex = index;
            _transitionStart = Time.time;
            _transitioning = true;
        }

        private void Update()
        {
            if (!_transitioning) return;

            float t = (Time.time - _transitionStart) / Mathf.Max(0.001f, transitionDuration);
            if (t >= 1f)
            {
                t = 1f;
                _transitioning = false;
            }

            RenderSettings.ambientLight = Color.Lerp(_from.ambientLight, _to.ambientLight, t);
            RenderSettings.fogColor = Color.Lerp(_from.fogColor, _to.fogColor, t);
        }

        private void ApplyImmediate(EnvironmentTheme theme)
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = theme.ambientLight;
            RenderSettings.fog = true;
            RenderSettings.fogColor = theme.fogColor;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 8f;
            RenderSettings.fogEndDistance = 30f;
        }

        private EnvironmentTheme CaptureCurrent()
        {
            return new EnvironmentTheme
            {
                ambientLight = RenderSettings.ambientLight,
                fogColor = RenderSettings.fogColor
            };
        }

        private static EnvironmentTheme[] BuildDefaultThemes()
        {
            return new[]
            {
                new EnvironmentTheme
                {
                    name = "Studio",
                    ambientLight = new Color(0.35f, 0.36f, 0.4f),
                    fogColor = new Color(0.85f, 0.86f, 0.9f),
                    skyboxTint = Color.white
                },
                new EnvironmentTheme
                {
                    name = "Sunset",
                    ambientLight = new Color(0.45f, 0.3f, 0.25f),
                    fogColor = new Color(0.9f, 0.55f, 0.35f),
                    skyboxTint = new Color(1f, 0.7f, 0.5f)
                },
                new EnvironmentTheme
                {
                    name = "Night",
                    ambientLight = new Color(0.08f, 0.1f, 0.18f),
                    fogColor = new Color(0.05f, 0.06f, 0.12f),
                    skyboxTint = new Color(0.3f, 0.35f, 0.6f)
                }
            };
        }
    }
}
